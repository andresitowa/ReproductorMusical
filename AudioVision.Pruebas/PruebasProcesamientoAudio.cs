using AudioVision.Modelo;
using AudioVision.Modelo.Audio;
using NAudio.Wave;

namespace AudioVision.Pruebas
{
    /// <summary>
    /// Pruebas unitarias del módulo de audio: silencio, senoidal conocida,
    /// pico/RMS, ventana Hann, FFT, bandas de frecuencia y reproductor WAV/MP3.
    /// </summary>
    public class PruebasProcesamientoAudio
    {
        private sealed class SalidaAudioSimulada : IWavePlayer
        {
            private IWaveProvider? _objProveedor;
            public float Volume { get; set; } = 1f;
            public PlaybackState PlaybackState { get; private set; } = PlaybackState.Stopped;
            public WaveFormat OutputWaveFormat => _objProveedor?.WaveFormat ?? WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);
            public event EventHandler<StoppedEventArgs>? PlaybackStopped;

            public void Init(IWaveProvider waveProvider)
            {
                _objProveedor = waveProvider;
            }

            public void Play()
            {
                PlaybackState = PlaybackState.Playing;
            }

            public void Pause()
            {
                PlaybackState = PlaybackState.Paused;
            }

            public void Stop()
            {
                PlaybackState = PlaybackState.Stopped;
                PlaybackStopped?.Invoke(this, new StoppedEventArgs());
            }

            public void Dispose()
            {
                PlaybackState = PlaybackState.Stopped;
            }
        }

        private static float[] GenerarSenoidal(double dblFrecuenciaHz, float fltAmplitud, int intFrecuenciaMuestreo, int intCantidad)
        {
            float[] arrMuestras = new float[intCantidad];
            for (int intN = 0; intN < intCantidad; intN++)
            {
                arrMuestras[intN] = fltAmplitud * (float)Math.Sin((2.0 * Math.PI * dblFrecuenciaHz * intN) / intFrecuenciaMuestreo);
            }

            return arrMuestras;
        }

        private static string CrearArchivoWavTemporal(double dblFrecuenciaHz, double dblDuracionSegundos, int intFrecuenciaMuestreo = 44100)
        {
            string strRuta = Path.Combine(Path.GetTempPath(), $"audiovision_test_{Guid.NewGuid():N}.wav");
            WaveFormat objFormato = WaveFormat.CreateIeeeFloatWaveFormat(intFrecuenciaMuestreo, 1);
            int intTotalMuestras = (int)(intFrecuenciaMuestreo * dblDuracionSegundos);
            float[] arrMuestras = GenerarSenoidal(dblFrecuenciaHz, 0.5f, intFrecuenciaMuestreo, intTotalMuestras);

            using WaveFileWriter objEscritor = new WaveFileWriter(strRuta, objFormato);
            objEscritor.WriteSamples(arrMuestras, 0, arrMuestras.Length);
            return strRuta;
        }

        [Fact]
        public void ProcesarSilencio_DebeRetornarCeroEnPicoRmsYBandas()
        {
            ProcesadorAudio objProcesador = new ProcesadorAudio(1024);
            float[] arrSilencio = new float[1024];

            objProcesador.ProcesarMuestras(arrSilencio, arrSilencio.Length, 44100);
            DatosAudio objResultado = objProcesador.ObtenerUltimoAnalisis();

            Assert.Equal(0f, objResultado.FltAmplitudPico);
            Assert.Equal(0f, objResultado.FltNivelRms);
            Assert.Equal(0f, objResultado.FltEnergiaGraves);
            Assert.Equal(0f, objResultado.FltEnergiaMedios);
            Assert.Equal(0f, objResultado.FltEnergiaAgudos);
            Assert.Equal(0f, objResultado.FltFrecuenciaDominanteHz);
        }

        [Fact]
        public void ProcesarSenoidalConocida_DebeCalcularPicoRmsYFrecuenciaFftExacta()
        {
            const int intFs = 44100;
            const int intN = 1024;
            const float fltAmplitud = 0.8f;
            // Frecuencia exactamente alineada a un bin FFT (bin 10 -> ~430.66 Hz)
            double dblFrecuenciaObjetivo = (10.0 * intFs) / intN;
            float[] arrSenoidal = GenerarSenoidal(dblFrecuenciaObjetivo, fltAmplitud, intFs, intN);

            ProcesadorAudio objProcesador = new ProcesadorAudio(intN);
            objProcesador.ProcesarMuestras(arrSenoidal, arrSenoidal.Length, intFs);
            DatosAudio objDatos = objProcesador.ObtenerUltimoAnalisis();

            float fltRmsEsperado = fltAmplitud / MathF.Sqrt(2f);
            Assert.InRange(objDatos.FltAmplitudPico, fltAmplitud - 0.02f, fltAmplitud + 0.02f);
            Assert.InRange(objDatos.FltNivelRms, fltRmsEsperado - 0.02f, fltRmsEsperado + 0.02f);
            Assert.InRange(objDatos.FltFrecuenciaDominanteHz, (float)dblFrecuenciaObjetivo - 45f, (float)dblFrecuenciaObjetivo + 45f);
        }

        [Fact]
        public void VentanaHann_DebeAnularExtremosYMaximizarsiEnElCentro()
        {
            float[] arrHann = ProcesadorAudio.GenerarCoeficientesHann(1024);
            Assert.Equal(0f, arrHann[0], 4);
            Assert.Equal(0f, arrHann[^1], 4);
            Assert.InRange(arrHann[512], 0.99f, 1.0f);
        }

        [Fact]
        public void ClasificacionBandas_DebeSepararGravesMediosYAgudosCorrectamente()
        {
            const int intFs = 44100;
            const int intN = 1024;
            ProcesadorAudio objProcesador = new ProcesadorAudio(intN);

            // 100 Hz -> Graves
            objProcesador.ProcesarMuestras(GenerarSenoidal(100, 0.9f, intFs, intN), intN, intFs);
            DatosAudio objGraves = objProcesador.ObtenerUltimoAnalisis();
            Assert.True(objGraves.FltEnergiaGraves > objGraves.FltEnergiaMedios);
            Assert.True(objGraves.FltEnergiaGraves > objGraves.FltEnergiaAgudos);

            // 1000 Hz -> Medios
            objProcesador.ProcesarMuestras(GenerarSenoidal(1000, 0.9f, intFs, intN), intN, intFs);
            DatosAudio objMedios = objProcesador.ObtenerUltimoAnalisis();
            Assert.True(objMedios.FltEnergiaMedios > objMedios.FltEnergiaGraves);
            Assert.True(objMedios.FltEnergiaMedios > objMedios.FltEnergiaAgudos);

            // 6000 Hz -> Agudos
            objProcesador.ProcesarMuestras(GenerarSenoidal(6000, 0.9f, intFs, intN), intN, intFs);
            DatosAudio objAgudos = objProcesador.ObtenerUltimoAnalisis();
            Assert.True(objAgudos.FltEnergiaAgudos > objAgudos.FltEnergiaGraves);
            Assert.True(objAgudos.FltEnergiaAgudos > objAgudos.FltEnergiaMedios);
        }

        [Fact]
        public void ReproductorAudio_DebeCargarWavControlarEstadosVolumenSilencioYBusqueda()
        {
            string strRutaWav = CrearArchivoWavTemporal(440.0, 2.0);
            try
            {
                using ReproductorAudio objReproductor = new ReproductorAudio(
                    new ProcesadorAudio(),
                    () => new SalidaAudioSimulada());

                Assert.Equal(EstadoReproduccion.SinArchivo, objReproductor.ObjEstadoActual);

                objReproductor.CargarArchivo(strRutaWav);
                Assert.Equal(EstadoReproduccion.Cargado, objReproductor.ObjEstadoActual);
                Assert.NotNull(objReproductor.ObjPistaActual);
                Assert.InRange(objReproductor.DblDuracionSegundos, 1.9, 2.1);

                objReproductor.Reproducir();
                Assert.Equal(EstadoReproduccion.Reproduciendo, objReproductor.ObjEstadoActual);

                objReproductor.BuscarPosicion(1.0);
                Assert.InRange(objReproductor.DblPosicionSegundos, 0.95, 1.05);

                objReproductor.FltVolumen = 0.6f;
                Assert.Equal(0.6f, objReproductor.FltVolumen, 2);

                Assert.True(objReproductor.AlternarSilencio());
                Assert.Equal(0f, objReproductor.FltVolumen, 2);
                Assert.False(objReproductor.AlternarSilencio());
                Assert.Equal(0.6f, objReproductor.FltVolumen, 2);

                objReproductor.Pausar();
                Assert.Equal(EstadoReproduccion.Pausado, objReproductor.ObjEstadoActual);

                objReproductor.Detener();
                Assert.Equal(EstadoReproduccion.Detenido, objReproductor.ObjEstadoActual);
                Assert.Equal(0.0, objReproductor.DblPosicionSegundos, 2);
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
        public void ReproductorAudio_DebeRechazarExtensionesNoSoportadasYArchivosInexistentes()
        {
            using ReproductorAudio objReproductor = new ReproductorAudio(
                new ProcesadorAudio(),
                () => new SalidaAudioSimulada());

            Assert.True(ReproductorAudio.EsExtensionSoportada("cancion.mp3"));
            Assert.True(ReproductorAudio.EsExtensionSoportada("pista.WAV"));
            Assert.False(ReproductorAudio.EsExtensionSoportada("documento.txt"));

            Assert.Throws<FileNotFoundException>(() => objReproductor.CargarArchivo("C:\\no_existe_audiovision.mp3"));
            Assert.Equal(EstadoReproduccion.Error, objReproductor.ObjEstadoActual);
        }
    }
}
