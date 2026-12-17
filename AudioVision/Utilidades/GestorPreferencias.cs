using System.Text.Json;

namespace AudioVision.Utilidades
{
    /// <summary>
    /// Estado persistente de preferencias visuales y de reproducción del usuario.
    /// </summary>
    public sealed class PreferenciasUsuario
    {
        public string StrNombreTema { get; set; } = PaletaEstilos.TemaEditorialClaro.StrNombre;
        public int IntModoVisualizacion { get; set; }
        public float FltVolumen { get; set; } = 0.75f;
        public float FltSensibilidad { get; set; } = 1.25f;
        public float FltEscalaVisual { get; set; } = 1.0f;
        public float FltVelocidadAnimacion { get; set; } = 1.0f;
        public float FltFactorPerspectiva { get; set; } = 1.2f;
        public float FltSuavizado { get; set; } = 0.55f;
        public int IntCantidadBarras { get; set; } = 32;
        public int IntFigura3D { get; set; }
        public bool BlnEspectroEspejo { get; set; } = true;
        public bool BlnMostrarCuadricula { get; set; } = true;
        public bool BlnMostrarPoligonoControl { get; set; } = true;
        public bool BlnEstelaLuminosa { get; set; }
        public bool BlnMovimientoReducido { get; set; }
        public bool BlnRepetirActivo { get; set; }
        public bool BlnAleatorioActivo { get; set; }
        public List<string> LstFavoritos { get; set; } = new List<string>();
    }

    /// <summary>
    /// Administra la carga y guardado seguro de preferencias del usuario en formato JSON.
    /// </summary>
    public static class GestorPreferencias
    {
        private static readonly JsonSerializerOptions ObjOpcionesJson = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static string ObtenerRutaPorDefecto()
        {
            string strDirectorio = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AudioVision");
            return Path.Combine(strDirectorio, "preferencias.json");
        }

        public static PreferenciasUsuario Cargar(string? strRutaArchivo = null)
        {
            string strRuta = string.IsNullOrWhiteSpace(strRutaArchivo)
                ? ObtenerRutaPorDefecto()
                : strRutaArchivo;

            try
            {
                if (!File.Exists(strRuta))
                {
                    return new PreferenciasUsuario();
                }

                string strJson = File.ReadAllText(strRuta);
                PreferenciasUsuario? objCargado = JsonSerializer.Deserialize<PreferenciasUsuario>(strJson, ObjOpcionesJson);
                return objCargado ?? new PreferenciasUsuario();
            }
            catch
            {
                return new PreferenciasUsuario();
            }
        }

        public static bool Guardar(PreferenciasUsuario objPreferencias, string? strRutaArchivo = null)
        {
            ArgumentNullException.ThrowIfNull(objPreferencias);

            string strRuta = string.IsNullOrWhiteSpace(strRutaArchivo)
                ? ObtenerRutaPorDefecto()
                : strRutaArchivo;

            try
            {
                string? strDirectorio = Path.GetDirectoryName(strRuta);
                if (!string.IsNullOrWhiteSpace(strDirectorio))
                {
                    Directory.CreateDirectory(strDirectorio);
                }

                string strJson = JsonSerializer.Serialize(objPreferencias, ObjOpcionesJson);
                File.WriteAllText(strRuta, strJson);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
