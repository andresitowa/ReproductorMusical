using AudioVision.Modelo;
using AudioVision.Modelo.Audio;
using AudioVision.Utilidades;
using AudioVision.Vista;
using NAudio.Wave;

namespace AudioVision.Pruebas
{
    /// <summary>
    /// Pruebas automatizadas de usabilidad (UX) sobre FrmPrincipal:
    /// carga, arrastrar y soltar, controles, atajos de teclado y cambio de efecto/tema sin interrumpir audio.
    /// </summary>
    public class PruebasUsabilidadInterfaz
    {
        private sealed class SalidaAudioSimuladaUx : IWavePlayer
        {
            private IWaveProvider? _objProveedor;
            public float Volume { get; set; } = 1f;
            public PlaybackState PlaybackState { get; private set; } = PlaybackState.Stopped;
            public WaveFormat OutputWaveFormat => _objProveedor?.WaveFormat ?? WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);
            public event EventHandler<StoppedEventArgs>? PlaybackStopped;

            public void Init(IWaveProvider waveProvider) => _objProveedor = waveProvider;
            public void Play() => PlaybackState = PlaybackState.Playing;
            public void Pause() => PlaybackState = PlaybackState.Paused;
            public void Stop()
            {
                PlaybackState = PlaybackState.Stopped;
                PlaybackStopped?.Invoke(this, new StoppedEventArgs());
            }

            public void Dispose() => PlaybackState = PlaybackState.Stopped;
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
                throw new AggregateException("Error ejecutando prueba WinForms en hilo STA.", objError);
            }
        }

        private static string CrearWavPrueba()
        {
            string strRuta = Path.Combine(Path.GetTempPath(), $"audiovision_ux_{Guid.NewGuid():N}.wav");
            WaveFormat objFormato = WaveFormat.CreateIeeeFloatWaveFormat(44100, 1);
            float[] arrMuestras = new float[44100];
            for (int intI = 0; intI < arrMuestras.Length; intI++)
            {
                arrMuestras[intI] = 0.4f * MathF.Sin((2f * MathF.PI * 440f * intI) / 44100f);
            }

            using WaveFileWriter objEscritor = new WaveFileWriter(strRuta, objFormato);
            objEscritor.WriteSamples(arrMuestras, 0, arrMuestras.Length);
            return strRuta;
        }

        [Fact]
        public void FlujoCompletoUsuario_CargarReproducirCambiarModoYTemaSinInterrumpirAudio()
        {
            string strRutaWav = CrearWavPrueba();
            try
            {
                EjecutarEnHiloSta(() =>
                {
                    using ReproductorAudio objReproductor = new ReproductorAudio(
                        new ProcesadorAudio(),
                        () => new SalidaAudioSimuladaUx());
                    using FrmPrincipal objFormulario = new FrmPrincipal(objReproductor);

                    Assert.Equal(EstadoReproduccion.SinArchivo, objFormulario.ObjControlador.ObjEstadoActual);
                    Assert.True(objFormulario.ProcesarArchivosArrastrados(new[] { strRutaWav }));
                    Assert.Equal(EstadoReproduccion.Cargado, objFormulario.ObjControlador.ObjEstadoActual);

                    objFormulario.ObjControlador.Reproducir();
                    Assert.Equal(EstadoReproduccion.Reproduciendo, objFormulario.ObjControlador.ObjEstadoActual);

                    // Cambiar modo visual y tema no debe interrumpir la reproducción
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.D1));
                    Assert.Equal(ModoVisualizacion.Espectro, objFormulario.ObjControlador.ObjModoActual);
                    Assert.Equal(EstadoReproduccion.Reproduciendo, objFormulario.ObjControlador.ObjEstadoActual);

                    objFormulario.AplicarTemaVisual(PaletaEstilos.TemaAmbarEstudio);
                    Assert.Equal(PaletaEstilos.TemaAmbarEstudio.StrNombre, objFormulario.ObjTemaActual.StrNombre);
                    Assert.Equal(EstadoReproduccion.Reproduciendo, objFormulario.ObjControlador.ObjEstadoActual);

                    // Silencio y restauración mediante tecla M
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.M));
                    Assert.True(objFormulario.ObjControlador.BlnSilenciado);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.M));
                    Assert.False(objFormulario.ObjControlador.BlnSilenciado);

                    // Detener mediante Ctrl+S
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.Control | Keys.S));
                    Assert.Equal(EstadoReproduccion.Detenido, objFormulario.ObjControlador.ObjEstadoActual);
                });
            }
            finally
            {
                if (File.Exists(strRutaWav))
                {
                    File.Delete(strRutaWav);
                }
            }
        }

        [Fact]
        public void ArrastrarYSoltar_DebeRechazarArchivosNoAdmitidos()
        {
            EjecutarEnHiloSta(() =>
            {
                using ReproductorAudio objReproductor = new ReproductorAudio(
                    new ProcesadorAudio(),
                    () => new SalidaAudioSimuladaUx());
                using FrmPrincipal objFormulario = new FrmPrincipal(objReproductor);

                Assert.False(objFormulario.ProcesarArchivosArrastrados(new[] { "archivo_invalido.pdf" }));
                Assert.False(objFormulario.ProcesarArchivosArrastrados(Array.Empty<string>()));
            });
        }
    }
}
