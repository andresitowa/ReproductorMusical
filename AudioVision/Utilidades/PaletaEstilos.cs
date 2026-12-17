namespace AudioVision.Utilidades
{
    /// <summary>
    /// Define una paleta de colores coherente para la interfaz y los visualizadores de AudioVision.
    /// Todos los pares texto/fondo cumplen contraste WCAG >= 4.5:1 para texto normal.
    /// </summary>
    public sealed class TemaVisual
    {
        public string StrNombre { get; init; } = string.Empty;
        public Color ClrFondoPrincipal { get; init; }
        public Color ClrFondoPanel { get; init; }
        public Color ClrFondoLienzo { get; init; }
        public Color ClrFondoControl { get; init; }
        public Color ClrTextoPrincipal { get; init; }
        public Color ClrTextoSecundario { get; init; }
        public Color ClrPrimario { get; init; }
        public Color ClrSecundario { get; init; }
        public Color ClrAcento { get; init; }
        public Color ClrBorde { get; init; }
        public Color ClrError { get; init; }
        public Color ClrExito { get; init; }

        public override string ToString() => StrNombre;
    }

    /// <summary>
    /// Catálogo centralizado de temas oscuros y utilidades de contraste WCAG 2.1.
    /// </summary>
    public static class PaletaEstilos
    {
        public static readonly TemaVisual TemaEditorialClaro = new TemaVisual
        {
            StrNombre = "Editorial Claro",
            ClrFondoPrincipal = Color.FromArgb(242, 242, 240),
            ClrFondoPanel = Color.FromArgb(255, 255, 255),
            ClrFondoLienzo = Color.FromArgb(243, 244, 246),
            ClrFondoControl = Color.FromArgb(234, 236, 239),
            ClrTextoPrincipal = Color.FromArgb(20, 22, 26),
            ClrTextoSecundario = Color.FromArgb(89, 96, 107),
            ClrPrimario = Color.FromArgb(24, 26, 31),
            ClrSecundario = Color.FromArgb(94, 101, 114),
            ClrAcento = Color.FromArgb(59, 65, 77),
            ClrBorde = Color.FromArgb(220, 223, 228),
            ClrError = Color.FromArgb(185, 28, 28),
            ClrExito = Color.FromArgb(21, 128, 61)
        };

        public static readonly TemaVisual TemaCyberCian = new TemaVisual
        {
            StrNombre = "Midnight Mint",
            ClrFondoPrincipal = Color.FromArgb(11, 15, 32),
            ClrFondoPanel = Color.FromArgb(21, 30, 48),
            ClrFondoLienzo = Color.FromArgb(8, 11, 24),
            ClrFondoControl = Color.FromArgb(31, 43, 68),
            ClrTextoPrincipal = Color.FromArgb(244, 247, 252),
            ClrTextoSecundario = Color.FromArgb(156, 174, 202),
            ClrPrimario = Color.FromArgb(94, 234, 212),
            ClrSecundario = Color.FromArgb(244, 114, 182),
            ClrAcento = Color.FromArgb(167, 139, 250),
            ClrBorde = Color.FromArgb(42, 56, 84),
            ClrError = Color.FromArgb(255, 122, 134),
            ClrExito = Color.FromArgb(94, 234, 212)
        };

        public static readonly TemaVisual TemaNeonCian = new TemaVisual
        {
            StrNombre = "Neón Violeta",
            ClrFondoPrincipal = Color.FromArgb(11, 11, 19),
            ClrFondoPanel = Color.FromArgb(17, 18, 30),
            ClrFondoLienzo = Color.FromArgb(7, 8, 15),
            ClrFondoControl = Color.FromArgb(28, 30, 48),
            ClrTextoPrincipal = Color.FromArgb(244, 245, 252),
            ClrTextoSecundario = Color.FromArgb(168, 176, 204),
            ClrPrimario = Color.FromArgb(167, 139, 250),
            ClrSecundario = Color.FromArgb(56, 224, 255),
            ClrAcento = Color.FromArgb(244, 114, 182),
            ClrBorde = Color.FromArgb(46, 50, 78),
            ClrError = Color.FromArgb(255, 128, 136),
            ClrExito = Color.FromArgb(94, 234, 178)
        };

        public static readonly TemaVisual TemaAmbarEstudio = new TemaVisual
        {
            StrNombre = "Solar Ámbar",
            ClrFondoPrincipal = Color.FromArgb(14, 13, 12),
            ClrFondoPanel = Color.FromArgb(21, 19, 17),
            ClrFondoLienzo = Color.FromArgb(10, 9, 8),
            ClrFondoControl = Color.FromArgb(35, 32, 28),
            ClrTextoPrincipal = Color.FromArgb(248, 244, 238),
            ClrTextoSecundario = Color.FromArgb(192, 182, 168),
            ClrPrimario = Color.FromArgb(244, 196, 86),
            ClrSecundario = Color.FromArgb(242, 132, 98),
            ClrAcento = Color.FromArgb(128, 208, 255),
            ClrBorde = Color.FromArgb(56, 50, 44),
            ClrError = Color.FromArgb(255, 134, 126),
            ClrExito = Color.FromArgb(128, 232, 164)
        };

        public static readonly TemaVisual TemaEsmeraldaPulso = new TemaVisual
        {
            StrNombre = "Esmeralda Matrix",
            ClrFondoPrincipal = Color.FromArgb(9, 16, 14),
            ClrFondoPanel = Color.FromArgb(14, 24, 21),
            ClrFondoLienzo = Color.FromArgb(6, 12, 10),
            ClrFondoControl = Color.FromArgb(24, 40, 35),
            ClrTextoPrincipal = Color.FromArgb(240, 252, 248),
            ClrTextoSecundario = Color.FromArgb(164, 200, 188),
            ClrPrimario = Color.FromArgb(72, 238, 176),
            ClrSecundario = Color.FromArgb(104, 206, 255),
            ClrAcento = Color.FromArgb(248, 200, 102),
            ClrBorde = Color.FromArgb(38, 64, 56),
            ClrError = Color.FromArgb(255, 132, 136),
            ClrExito = Color.FromArgb(108, 242, 178)
        };

        public static readonly TemaVisual TemaRetroCromo = new TemaVisual
        {
            StrNombre = "Cobalto Futurista",
            ClrFondoPrincipal = Color.FromArgb(9, 13, 24),
            ClrFondoPanel = Color.FromArgb(15, 21, 36),
            ClrFondoLienzo = Color.FromArgb(7, 10, 19),
            ClrFondoControl = Color.FromArgb(24, 34, 56),
            ClrTextoPrincipal = Color.FromArgb(242, 247, 255),
            ClrTextoSecundario = Color.FromArgb(168, 186, 216),
            ClrPrimario = Color.FromArgb(64, 168, 255),
            ClrSecundario = Color.FromArgb(248, 96, 172),
            ClrAcento = Color.FromArgb(167, 130, 255),
            ClrBorde = Color.FromArgb(40, 56, 84),
            ClrError = Color.FromArgb(255, 122, 134),
            ClrExito = Color.FromArgb(86, 232, 176)
        };

        public static readonly TemaVisual TemaAltoContraste = new TemaVisual
        {
            StrNombre = "Alto Contraste",
            ClrFondoPrincipal = Color.FromArgb(0, 0, 0),
            ClrFondoPanel = Color.FromArgb(12, 12, 12),
            ClrFondoLienzo = Color.FromArgb(0, 0, 0),
            ClrFondoControl = Color.FromArgb(24, 24, 24),
            ClrTextoPrincipal = Color.FromArgb(255, 255, 255),
            ClrTextoSecundario = Color.FromArgb(230, 230, 230),
            ClrPrimario = Color.FromArgb(255, 235, 59),
            ClrSecundario = Color.FromArgb(0, 255, 255),
            ClrAcento = Color.FromArgb(255, 145, 0),
            ClrBorde = Color.FromArgb(255, 255, 255),
            ClrError = Color.FromArgb(255, 110, 110),
            ClrExito = Color.FromArgb(118, 255, 122)
        };

        public static IReadOnlyList<TemaVisual> ObtenerTemasDisponibles()
        {
            return new[]
            {
                TemaEditorialClaro,
                TemaCyberCian,
                TemaNeonCian,
                TemaAmbarEstudio,
                TemaEsmeraldaPulso,
                TemaRetroCromo,
                TemaAltoContraste
            };
        }

        /// <summary>
        /// Calcula la luminancia relativa según WCAG 2.1.
        /// </summary>
        public static double CalcularLuminanciaRelativa(Color clrColor)
        {
            static double ConvertirCanal(byte bytCanal)
            {
                double dblNormalizado = bytCanal / 255.0;
                return dblNormalizado <= 0.03928
                    ? dblNormalizado / 12.92
                    : Math.Pow((dblNormalizado + 0.055) / 1.055, 2.4);
            }

            double dblR = ConvertirCanal(clrColor.R);
            double dblG = ConvertirCanal(clrColor.G);
            double dblB = ConvertirCanal(clrColor.B);
            return (0.2126 * dblR) + (0.7152 * dblG) + (0.0722 * dblB);
        }

        /// <summary>
        /// Calcula la razón de contraste WCAG entre primer plano y fondo (1.0 a 21.0).
        /// </summary>
        public static double CalcularRazonContraste(Color clrPrimerPlano, Color clrFondo)
        {
            double dblLum1 = CalcularLuminanciaRelativa(clrPrimerPlano);
            double dblLum2 = CalcularLuminanciaRelativa(clrFondo);
            double dblMayor = Math.Max(dblLum1, dblLum2);
            double dblMenor = Math.Min(dblLum1, dblLum2);
            return (dblMayor + 0.05) / (dblMenor + 0.05);
        }
    }
}
