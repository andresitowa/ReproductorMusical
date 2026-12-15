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
        public static readonly TemaVisual TemaRetroCromo = new TemaVisual
        {
            StrNombre = "Retro Cromo",
            ClrFondoPrincipal = Color.FromArgb(10, 14, 26),
            ClrFondoPanel = Color.FromArgb(16, 24, 42),
            ClrFondoLienzo = Color.FromArgb(8, 12, 22),
            ClrFondoControl = Color.FromArgb(28, 44, 74),
            ClrTextoPrincipal = Color.FromArgb(242, 247, 255),
            ClrTextoSecundario = Color.FromArgb(176, 196, 226),
            ClrPrimario = Color.FromArgb(40, 150, 255),
            ClrSecundario = Color.FromArgb(255, 80, 170),
            ClrAcento = Color.FromArgb(170, 110, 255),
            ClrBorde = Color.FromArgb(64, 96, 148),
            ClrError = Color.FromArgb(255, 116, 128),
            ClrExito = Color.FromArgb(96, 240, 180)
        };

        public static readonly TemaVisual TemaNeonCian = new TemaVisual
        {
            StrNombre = "Neón Cian",
            ClrFondoPrincipal = Color.FromArgb(14, 16, 24),
            ClrFondoPanel = Color.FromArgb(22, 24, 34),
            ClrFondoLienzo = Color.FromArgb(16, 18, 26),
            ClrFondoControl = Color.FromArgb(34, 40, 56),
            ClrTextoPrincipal = Color.FromArgb(242, 246, 255),
            ClrTextoSecundario = Color.FromArgb(186, 198, 218),
            ClrPrimario = Color.FromArgb(56, 224, 255),
            ClrSecundario = Color.FromArgb(255, 118, 168),
            ClrAcento = Color.FromArgb(162, 132, 255),
            ClrBorde = Color.FromArgb(72, 86, 114),
            ClrError = Color.FromArgb(255, 128, 128),
            ClrExito = Color.FromArgb(105, 240, 174)
        };

        public static readonly TemaVisual TemaAmbarEstudio = new TemaVisual
        {
            StrNombre = "Ámbar Estudio",
            ClrFondoPrincipal = Color.FromArgb(18, 16, 14),
            ClrFondoPanel = Color.FromArgb(28, 25, 22),
            ClrFondoLienzo = Color.FromArgb(20, 18, 16),
            ClrFondoControl = Color.FromArgb(48, 42, 36),
            ClrTextoPrincipal = Color.FromArgb(248, 244, 238),
            ClrTextoSecundario = Color.FromArgb(208, 196, 182),
            ClrPrimario = Color.FromArgb(255, 196, 77),
            ClrSecundario = Color.FromArgb(255, 134, 94),
            ClrAcento = Color.FromArgb(148, 214, 255),
            ClrBorde = Color.FromArgb(98, 86, 72),
            ClrError = Color.FromArgb(255, 138, 128),
            ClrExito = Color.FromArgb(144, 238, 144)
        };

        public static readonly TemaVisual TemaEsmeraldaPulso = new TemaVisual
        {
            StrNombre = "Esmeralda Pulso",
            ClrFondoPrincipal = Color.FromArgb(12, 20, 18),
            ClrFondoPanel = Color.FromArgb(18, 30, 27),
            ClrFondoLienzo = Color.FromArgb(14, 22, 20),
            ClrFondoControl = Color.FromArgb(28, 48, 42),
            ClrTextoPrincipal = Color.FromArgb(240, 252, 248),
            ClrTextoSecundario = Color.FromArgb(182, 214, 204),
            ClrPrimario = Color.FromArgb(72, 242, 176),
            ClrSecundario = Color.FromArgb(118, 208, 255),
            ClrAcento = Color.FromArgb(255, 204, 102),
            ClrBorde = Color.FromArgb(60, 96, 86),
            ClrError = Color.FromArgb(255, 138, 138),
            ClrExito = Color.FromArgb(120, 245, 180)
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
                TemaRetroCromo,
                TemaNeonCian,
                TemaAmbarEstudio,
                TemaEsmeraldaPulso,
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
