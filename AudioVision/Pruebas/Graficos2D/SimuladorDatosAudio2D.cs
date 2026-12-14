using AudioVision.Modelo;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Genera objetos DatosAudio simulados para probar el módulo 2D sin depender de NAudio ni FFT.
    /// </summary>
    public static class SimuladorDatosAudio2D
    {
        public static DatosAudio CrearSilencio()
        {
            return new DatosAudio
            {
                ArrMuestrasOnda = new float[256],
                ArrEspectroFrecuencia = new float[128],
                FltNivelRms = 0f,
                FltEnergiaGraves = 0f,
                FltEnergiaMedios = 0f,
                FltEnergiaAgudos = 0f,
                ObjEstado = EstadoReproduccion.Detenido
            };
        }

        public static DatosAudio CrearPulsoGraves(float fltIntensidad = 1.0f)
        {
            float[] arrMuestras = new float[256];
            float[] arrEspectro = new float[128];

            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                float fltAngulo = (2f * MathF.PI * 2f * intIndice) / arrMuestras.Length;
                arrMuestras[intIndice] = MathF.Sin(fltAngulo) * Math.Clamp(fltIntensidad, 0f, 1f);
            }

            for (int intBin = 0; intBin < 24; intBin++)
            {
                arrEspectro[intBin] = Math.Clamp(fltIntensidad, 0f, 1f);
            }

            return new DatosAudio
            {
                ArrMuestrasOnda = arrMuestras,
                ArrEspectroFrecuencia = arrEspectro,
                FltNivelRms = fltIntensidad * 0.7f,
                FltEnergiaGraves = fltIntensidad,
                FltEnergiaMedios = 0.05f,
                FltEnergiaAgudos = 0.02f,
                ObjEstado = EstadoReproduccion.Reproduciendo
            };
        }

        public static DatosAudio CrearPulsoMediosAgudos(float fltMedios = 0.9f, float fltAgudos = 1.0f)
        {
            float[] arrMuestras = new float[256];
            float[] arrEspectro = new float[128];

            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                float fltAngulo = (2f * MathF.PI * 16f * intIndice) / arrMuestras.Length;
                arrMuestras[intIndice] = MathF.Sin(fltAngulo) * 0.8f;
            }

            for (int intBin = 40; intBin < arrEspectro.Length; intBin++)
            {
                arrEspectro[intBin] = intBin < 84 ? fltMedios : fltAgudos;
            }

            return new DatosAudio
            {
                ArrMuestrasOnda = arrMuestras,
                ArrEspectroFrecuencia = arrEspectro,
                FltNivelRms = 0.65f,
                FltEnergiaGraves = 0.05f,
                FltEnergiaMedios = fltMedios,
                FltEnergiaAgudos = fltAgudos,
                ObjEstado = EstadoReproduccion.Reproduciendo
            };
        }

        public static DatosAudio CrearCuadroMusicalCompleto(double dblTiempoSegundos)
        {
            float[] arrMuestras = new float[256];
            float[] arrEspectro = new float[128];

            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                float fltT = (float)intIndice / arrMuestras.Length;
                arrMuestras[intIndice] =
                    (0.55f * MathF.Sin((2f * MathF.PI * 3f * fltT) + (float)dblTiempoSegundos))
                    + (0.30f * MathF.Sin((2f * MathF.PI * 11f * fltT) - (float)(dblTiempoSegundos * 2.0)));
            }

            for (int intBin = 0; intBin < arrEspectro.Length; intBin++)
            {
                float fltBase = 0.35f + (0.45f * MathF.Abs(MathF.Sin((intBin * 0.2f) + (float)dblTiempoSegundos)));
                arrEspectro[intBin] = Math.Clamp(fltBase, 0f, 1f);
            }

            return new DatosAudio
            {
                ArrMuestrasOnda = arrMuestras,
                ArrEspectroFrecuencia = arrEspectro,
                FltNivelRms = 0.68f,
                FltEnergiaGraves = 0.78f,
                FltEnergiaMedios = 0.64f,
                FltEnergiaAgudos = 0.72f,
                DblPosicionSegundos = dblTiempoSegundos,
                DblDuracionSegundos = 180.0,
                ObjEstado = EstadoReproduccion.Reproduciendo
            };
        }

        public static DatosAudio CrearDatosSobrecargadosExtremos()
        {
            float[] arrMuestras = new float[256];
            float[] arrEspectro = new float[128];

            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                arrMuestras[intIndice] = (intIndice % 2 == 0) ? 3.5f : -3.5f;
            }

            Array.Fill(arrEspectro, 4.0f);

            return new DatosAudio
            {
                ArrMuestrasOnda = arrMuestras,
                ArrEspectroFrecuencia = arrEspectro,
                FltNivelRms = 2.5f,
                FltEnergiaGraves = 2.5f,
                FltEnergiaMedios = 2.5f,
                FltEnergiaAgudos = 2.5f,
                ObjEstado = EstadoReproduccion.Reproduciendo
            };
        }
    }
}
