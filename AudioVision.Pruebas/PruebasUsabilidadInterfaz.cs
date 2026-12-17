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

        [Fact]
        public void AtajosStudioHudInmersivo_YRenderizadoDeTodosLosModosYCola_DebenFuncionarSinErrores()
        {
            string strRuta1 = CrearWavPrueba();
            string strRuta2 = CrearWavPrueba();
            try
            {
                EjecutarEnHiloSta(() =>
                {
                    using ReproductorAudio objReproductor = new ReproductorAudio(
                        new ProcesadorAudio(),
                        () => new SalidaAudioSimuladaUx());
                    using FrmPrincipal objFormulario = new FrmPrincipal(objReproductor);

                    Assert.True(objFormulario.ProcesarArchivosArrastrados(new[] { strRuta1, strRuta2 }));
                    Assert.Equal(2, objFormulario.LstColaPistas.Count);

                    (Keys Tecla, ModoVisualizacion ModoEsperado)[] arrModos =
                    {
                        (Keys.D1, ModoVisualizacion.Espectro),
                        (Keys.D2, ModoVisualizacion.Onda),
                        (Keys.D3, ModoVisualizacion.Figuras),
                        (Keys.D4, ModoVisualizacion.CurvasBezier),
                        (Keys.D5, ModoVisualizacion.BSpline),
                        (Keys.D6, ModoVisualizacion.Wireframe3D),
                        (Keys.D7, ModoVisualizacion.Combinado)
                    };

                    using Bitmap objBmp = new Bitmap(640, 360);
                    using Graphics grp = Graphics.FromImage(objBmp);
                    foreach ((Keys objTecla, ModoVisualizacion objModoEsperado) in arrModos)
                    {
                        Assert.True(objFormulario.ProcesarAtajoTeclado(objTecla));
                        Assert.Equal(objModoEsperado, objFormulario.ObjControlador.ObjModoActual);

                        ParametrosRenderizado objParams = new ParametrosRenderizado
                        {
                            IntAncho = objBmp.Width,
                            IntAlto = objBmp.Height,
                            DblTiempoDelta = 0.016,
                            ClrColorFondo = objFormulario.ObjTemaActual.ClrFondoLienzo,
                            ClrColorPrimario = objFormulario.ObjTemaActual.ClrPrimario,
                            ClrColorSecundario = objFormulario.ObjTemaActual.ClrSecundario,
                            ClrColorAcento = objFormulario.ObjTemaActual.ClrAcento,
                            ObjModoVisualizacion = objModoEsperado,
                            BlnEstelaLuminosa = true,
                            ObjFigura3D = TipoFigura3D.Octaedro
                        };
                        objFormulario.ObjControlador.ActualizarFotograma(0.016);
                        objFormulario.ObjControlador.Renderizar(grp, objParams, objFormulario.ObjControlador.BlnEsModo3D);
                    }

                    Assert.False(objFormulario.BlnMostrarHudMatematico);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.I));
                    Assert.True(objFormulario.BlnMostrarHudMatematico);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.I));
                    Assert.False(objFormulario.BlnMostrarHudMatematico);

                    Assert.False(objFormulario.BlnPanelStudioAbierto);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.P));
                    Assert.True(objFormulario.BlnPanelStudioAbierto);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.P));
                    Assert.False(objFormulario.BlnPanelStudioAbierto);

                    Assert.False(objFormulario.BlnModoInmersivo);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.F11));
                    Assert.True(objFormulario.BlnModoInmersivo);
                    Assert.True(objFormulario.ProcesarAtajoTeclado(Keys.Escape));
                    Assert.False(objFormulario.BlnModoInmersivo);

                    // Verificar que al agrandar/reducir la ventana no se descuadran controles
                    objFormulario.ShowInTaskbar = false;
                    objFormulario.Opacity = 0;
                    objFormulario.StartPosition = FormStartPosition.Manual;
                    objFormulario.Location = new Point(-32000, -32000);
                    objFormulario.Show();
                    objFormulario.ClientSize = new Size(1280, 720);
                    Application.DoEvents();
                    Assert.True(objFormulario.VerificarControlesSinSuperposicion(out string strDet1280), strDet1280);

                    objFormulario.ClientSize = new Size(1920, 1080);
                    Application.DoEvents();
                    Assert.True(objFormulario.VerificarControlesSinSuperposicion(out string strDet1920), strDet1920);

                    objFormulario.ClientSize = new Size(1024, 768);
                    Application.DoEvents();
                    Assert.True(objFormulario.VerificarControlesSinSuperposicion(out string strDet1024), strDet1024);
                    objFormulario.Hide();
                });
            }
            finally
            {
                if (File.Exists(strRuta1)) File.Delete(strRuta1);
                if (File.Exists(strRuta2)) File.Delete(strRuta2);
            }
        }

        [Fact]
        public void GestorPreferencias_DebeGuardarYCargarPreferenciasCorrectamente()
        {
            string strRutaTemp = Path.Combine(Path.GetTempPath(), $"audiovision_pref_{Guid.NewGuid():N}.json");
            try
            {
                PreferenciasUsuario objOriginal = new PreferenciasUsuario
                {
                    StrNombreTema = PaletaEstilos.TemaCyberCian.StrNombre,
                    IntModoVisualizacion = (int)ModoVisualizacion.Figuras,
                    FltSensibilidad = 1.75f,
                    IntCantidadBarras = 48,
                    BlnAleatorioActivo = true,
                    LstFavoritos = new List<string> { @"C:\Musica\tema1.mp3" }
                };

                Assert.True(GestorPreferencias.Guardar(objOriginal, strRutaTemp));
                PreferenciasUsuario objCargado = GestorPreferencias.Cargar(strRutaTemp);

                Assert.Equal(objOriginal.StrNombreTema, objCargado.StrNombreTema);
                Assert.Equal(objOriginal.IntModoVisualizacion, objCargado.IntModoVisualizacion);
                Assert.Equal(objOriginal.FltSensibilidad, objCargado.FltSensibilidad, 2);
                Assert.Equal(objOriginal.IntCantidadBarras, objCargado.IntCantidadBarras);
                Assert.True(objCargado.BlnAleatorioActivo);
                Assert.Single(objCargado.LstFavoritos);
            }
            finally
            {
                if (File.Exists(strRutaTemp))
                {
                    File.Delete(strRutaTemp);
                }
            }
        }

        [Fact]
        public void Visualizadores2DY3D_YAtajosNuevos_DebenRenderizarTresBandasSinErrores()
        {
            const int intFs = 44100;
            const int intN = 1024;
            float[] arrMuestras = new float[intN];
            for (int intI = 0; intI < intN; intI++)
            {
                double dblT = (2.0 * Math.PI * intI) / intFs;
                arrMuestras[intI] = (float)(0.45 * Math.Sin(100.0 * dblT) + 0.30 * Math.Sin(1000.0 * dblT) + 0.25 * Math.Sin(6000.0 * dblT));
            }

            ProcesadorAudio objProc = new ProcesadorAudio(intN);
            objProc.ProcesarMuestras(arrMuestras, intN, intFs);
            DatosAudio objDatos = objProc.ObtenerUltimoAnalisis();

            Assert.True(objDatos.FltEnergiaGraves > 0f);
            Assert.True(objDatos.FltEnergiaMedios > 0f);
            Assert.True(objDatos.FltEnergiaAgudos > 0f);

            using AudioVision.Graficos2D.Visualizacion.VisualizadorGraficos2D objVis2D = new AudioVision.Graficos2D.Visualizacion.VisualizadorGraficos2D();
            using AudioVision.Modelo.Graficos3D.Visualizador3D objVis3D = new AudioVision.Modelo.Graficos3D.Visualizador3D();
            objVis2D.Inicializar(640, 360);
            objVis3D.Inicializar(640, 360);
            objVis2D.Actualizar(objDatos, 0.016);
            objVis3D.Actualizar(objDatos, 0.016);

            using Bitmap objBmp = new Bitmap(640, 360);
            using Graphics grp = Graphics.FromImage(objBmp);
            foreach (ModoVisualizacion objModo in Enum.GetValues<ModoVisualizacion>())
            {
                ParametrosRenderizado objParam = new ParametrosRenderizado
                {
                    IntAncho = 640,
                    IntAlto = 360,
                    DblTiempoDelta = 0.016,
                    ClrColorFondo = PaletaEstilos.TemaEditorialClaro.ClrFondoLienzo,
                    ClrColorPrimario = PaletaEstilos.TemaEditorialClaro.ClrPrimario,
                    ClrColorSecundario = PaletaEstilos.TemaEditorialClaro.ClrSecundario,
                    ClrColorAcento = PaletaEstilos.TemaEditorialClaro.ClrAcento,
                    ObjModoVisualizacion = objModo,
                    IntCantidadBarras = 32,
                    ObjFigura3D = TipoFigura3D.DobleSolido
                };

                objVis2D.Dibujar(grp, objParam);
                objVis3D.Renderizar(grp, objParam);
            }

            EjecutarEnHiloSta(() =>
            {
                using ReproductorAudio objRep = new ReproductorAudio(new ProcesadorAudio(), () => new SalidaAudioSimuladaUx());
                using FrmPrincipal objForm = new FrmPrincipal(objRep);
                Assert.True(objForm.ProcesarAtajoTeclado(Keys.S));
                Assert.True(objForm.ProcesarAtajoTeclado(Keys.F));
            });
        }

        [Fact]
        public void LectorMetadatosId3_YRenderizadorVinilo_DebenExtraerYRenderizarCaratulaEmbebida()
        {
            using Bitmap objPortadaOriginal = new Bitmap(64, 64);
            using (Graphics grpPortada = Graphics.FromImage(objPortadaOriginal))
            {
                grpPortada.Clear(Color.FromArgb(30, 64, 175));
            }

            byte[] arrPng;
            using (MemoryStream msImg = new MemoryStream())
            {
                objPortadaOriginal.Save(msImg, System.Drawing.Imaging.ImageFormat.Png);
                arrPng = msImg.ToArray();
            }

            static byte[] CrearFrameTextoV23(string strId, string strTexto)
            {
                byte[] arrTexto = System.Text.Encoding.UTF8.GetBytes(strTexto);
                int intTamDatos = 1 + arrTexto.Length;
                byte[] arrFrame = new byte[10 + intTamDatos];
                System.Text.Encoding.ASCII.GetBytes(strId, 0, 4, arrFrame, 0);
                arrFrame[4] = (byte)((intTamDatos >> 24) & 0xFF);
                arrFrame[5] = (byte)((intTamDatos >> 16) & 0xFF);
                arrFrame[6] = (byte)((intTamDatos >> 8) & 0xFF);
                arrFrame[7] = (byte)(intTamDatos & 0xFF);
                arrFrame[10] = 3; // UTF-8
                Buffer.BlockCopy(arrTexto, 0, arrFrame, 11, arrTexto.Length);
                return arrFrame;
            }

            byte[] arrMime = System.Text.Encoding.ASCII.GetBytes("image/png\0");
            int intTamApic = 1 + arrMime.Length + 1 + 1 + arrPng.Length;
            byte[] arrApic = new byte[10 + intTamApic];
            System.Text.Encoding.ASCII.GetBytes("APIC", 0, 4, arrApic, 0);
            arrApic[4] = (byte)((intTamApic >> 24) & 0xFF);
            arrApic[5] = (byte)((intTamApic >> 16) & 0xFF);
            arrApic[6] = (byte)((intTamApic >> 8) & 0xFF);
            arrApic[7] = (byte)(intTamApic & 0xFF);
            int intOffset = 10;
            arrApic[intOffset++] = 0; // Latin1
            Buffer.BlockCopy(arrMime, 0, arrApic, intOffset, arrMime.Length);
            intOffset += arrMime.Length;
            arrApic[intOffset++] = 0x03; // Front Cover
            arrApic[intOffset++] = 0x00; // Descripción vacía terminada en nulo
            Buffer.BlockCopy(arrPng, 0, arrApic, intOffset, arrPng.Length);

            byte[] arrTit2 = CrearFrameTextoV23("TIT2", "Waiting for the End");
            byte[] arrTpe1 = CrearFrameTextoV23("TPE1", "Linkin Park");
            byte[] arrTalb = CrearFrameTextoV23("TALB", "A Thousand Suns");

            int intTamCuerpo = arrTit2.Length + arrTpe1.Length + arrTalb.Length + arrApic.Length;
            using MemoryStream msMp3 = new MemoryStream();
            msMp3.Write(new byte[]
            {
                (byte)'I', (byte)'D', (byte)'3',
                3, 0, 0,
                (byte)((intTamCuerpo >> 21) & 0x7F),
                (byte)((intTamCuerpo >> 14) & 0x7F),
                (byte)((intTamCuerpo >> 7) & 0x7F),
                (byte)(intTamCuerpo & 0x7F)
            });
            msMp3.Write(arrTit2);
            msMp3.Write(arrTpe1);
            msMp3.Write(arrTalb);
            msMp3.Write(arrApic);

            MetadatosAudio objMeta = LectorMetadatosId3.LeerDesdeFlujo(msMp3);
            Assert.Equal("Waiting for the End", objMeta.StrTitulo);
            Assert.Equal("Linkin Park", objMeta.StrArtista);
            Assert.Equal("A Thousand Suns", objMeta.StrAlbum);
            Assert.NotNull(objMeta.ArrBytesCaratula);
            Assert.Equal(arrPng.Length, objMeta.ArrBytesCaratula!.Length);

            using RenderizadorVinilo objVinilo = new RenderizadorVinilo();
            objVinilo.EstablecerCaratula(objMeta.ArrBytesCaratula, objMeta.StrTitulo);
            Assert.True(objVinilo.BlnTieneCaratulaReal);
            Bitmap? objRender = objVinilo.Renderizar(
                74,
                52,
                0.016,
                true,
                true,
                PaletaEstilos.TemaEditorialClaro.ClrFondoPanel,
                PaletaEstilos.TemaEditorialClaro.ClrTextoPrincipal,
                PaletaEstilos.TemaEditorialClaro.ClrBorde,
                PaletaEstilos.TemaEditorialClaro.ClrPrimario,
                PaletaEstilos.TemaEditorialClaro.ClrFondoControl);
            Assert.NotNull(objRender);
            Assert.Equal(74, objRender!.Width);
            Assert.Equal(52, objRender.Height);
        }
    }
}
