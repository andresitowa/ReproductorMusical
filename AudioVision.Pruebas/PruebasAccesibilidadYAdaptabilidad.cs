using AudioVision.Modelo.Audio;
using AudioVision.Utilidades;
using AudioVision.Vista;
using NAudio.Wave;

namespace AudioVision.Pruebas
{
    /// <summary>
    /// Pruebas automatizadas de accesibilidad (contraste WCAG, AccessibleName, DPI)
    /// y adaptabilidad a resoluciones 1024x768, 1280x720 y 1920x1080.
    /// </summary>
    public class PruebasAccesibilidadYAdaptabilidad
    {
        private sealed class SalidaAudioNula : IWavePlayer
        {
            public float Volume { get; set; } = 1f;
            public PlaybackState PlaybackState => PlaybackState.Stopped;
            public WaveFormat OutputWaveFormat => WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);
            public event EventHandler<StoppedEventArgs>? PlaybackStopped;
            public void Init(IWaveProvider waveProvider) { }
            public void Play() { }
            public void Pause() { }
            public void Stop() => PlaybackStopped?.Invoke(this, new StoppedEventArgs());
            public void Dispose() { }
        }

        private static void EjecutarEnHiloSta(Action objAccion)
        {
            Exception? objError = null;
            Thread objHilo = new Thread(() =>
            {
                try
                {
                    objAccion();
                }
                catch (Exception objEx)
                {
                    objError = objEx;
                }
            });

            objHilo.SetApartmentState(ApartmentState.STA);
            objHilo.Start();
            objHilo.Join();

            if (objError is not null)
            {
                throw new AggregateException("Error ejecutando prueba UI en hilo STA.", objError);
            }
        }

        [Fact]
        public void TodosLosTemas_DebenCumplirContrasteWcagTextoNormalYGrande()
        {
            foreach (TemaVisual objTema in PaletaEstilos.ObtenerTemasDisponibles())
            {
                double dblContrasteTextoPanel = PaletaEstilos.CalcularRazonContraste(objTema.ClrTextoPrincipal, objTema.ClrFondoPanel);
                double dblContrasteSecundarioPanel = PaletaEstilos.CalcularRazonContraste(objTema.ClrTextoSecundario, objTema.ClrFondoPanel);
                double dblContrasteTextoControl = PaletaEstilos.CalcularRazonContraste(objTema.ClrTextoPrincipal, objTema.ClrFondoControl);
                double dblContrastePrimarioPanel = PaletaEstilos.CalcularRazonContraste(objTema.ClrPrimario, objTema.ClrFondoPanel);
                double dblContrasteErrorPanel = PaletaEstilos.CalcularRazonContraste(objTema.ClrError, objTema.ClrFondoPanel);

                Assert.True(dblContrasteTextoPanel >= 4.5, $"{objTema.StrNombre}: texto principal sobre panel ({dblContrasteTextoPanel:F2}) < 4.5");
                Assert.True(dblContrasteSecundarioPanel >= 4.5, $"{objTema.StrNombre}: texto secundario sobre panel ({dblContrasteSecundarioPanel:F2}) < 4.5");
                Assert.True(dblContrasteTextoControl >= 4.5, $"{objTema.StrNombre}: texto principal sobre control ({dblContrasteTextoControl:F2}) < 4.5");
                Assert.True(dblContrastePrimarioPanel >= 3.0, $"{objTema.StrNombre}: color primario sobre panel ({dblContrastePrimarioPanel:F2}) < 3.0");
                Assert.True(dblContrasteErrorPanel >= 4.5, $"{objTema.StrNombre}: color error sobre panel ({dblContrasteErrorPanel:F2}) < 4.5");
            }
        }

        [Theory]
        [InlineData(1024, 768)]
        [InlineData(1280, 720)]
        [InlineData(1920, 1080)]
        public void FormularioPrincipal_DebeAdaptarseSinSuperposicionEnResolucionesObjetivo(int intAncho, int intAlto)
        {
            EjecutarEnHiloSta(() =>
            {
                using ReproductorAudio objReproductor = new ReproductorAudio(
                    new ProcesadorAudio(),
                    () => new SalidaAudioNula());
                using FrmPrincipal objFormulario = new FrmPrincipal(objReproductor);

                objFormulario.ShowInTaskbar = false;
                objFormulario.Opacity = 0;
                objFormulario.StartPosition = FormStartPosition.Manual;
                objFormulario.Location = new Point(-32000, -32000);
                objFormulario.Show();
                objFormulario.ClientSize = new Size(intAncho, intAlto);
                Application.DoEvents();

                Assert.Equal(AutoScaleMode.Dpi, objFormulario.AutoScaleMode);
                bool blnValido = objFormulario.VerificarControlesSinSuperposicion(out string strDetalle);
                Assert.True(
                    blnValido,
                    $"Se detectó problema de diseño en {intAncho}x{intAlto}: {strDetalle}");
                objFormulario.Hide();
            });
        }

        [Fact]
        public void ControlesInteractivos_DebenTenerAccessibleNameConfigurado()
        {
            EjecutarEnHiloSta(() =>
            {
                using ReproductorAudio objReproductor = new ReproductorAudio(
                    new ProcesadorAudio(),
                    () => new SalidaAudioNula());
                using FrmPrincipal objFormulario = new FrmPrincipal(objReproductor);

                List<Control> lstInteractivos = new List<Control>();
                void Recolectar(Control objRaiz)
                {
                    foreach (Control objHijo in objRaiz.Controls)
                    {
                        if (objHijo is Button || objHijo is TrackBar || objHijo is ComboBox || objHijo is CheckBox)
                        {
                            lstInteractivos.Add(objHijo);
                        }

                        Recolectar(objHijo);
                    }
                }

                Recolectar(objFormulario);
                Assert.NotEmpty(lstInteractivos);

                foreach (Control objControl in lstInteractivos)
                {
                    Assert.False(
                        string.IsNullOrWhiteSpace(objControl.AccessibleName),
                        $"El control '{objControl.Name}' no tiene AccessibleName configurado.");
                }
            });
        }
    }
}
