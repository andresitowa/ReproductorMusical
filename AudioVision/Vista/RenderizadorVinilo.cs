using System.Drawing.Drawing2D;

namespace AudioVision.Vista
{
    /// <summary>
    /// Renderizador editorial de carátula de álbum con disco de vinilo giratorio asomando lateralmente.
    /// Si el archivo incluye portada ID3 (APIC/PIC), dibuja la portada en alta calidad tanto en la funda
    /// redondeada como en la etiqueta central del vinilo; si no tiene portada, genera una funda tipográfica limpia.
    /// </summary>
    public sealed class RenderizadorVinilo : IDisposable
    {
        private Bitmap? _objBitmap;
        private Bitmap? _objCaratula;
        private string _strIniciales = "AV";
        private double _dblAnguloGrados;

        public Bitmap? ObjCaratulaActual => _objCaratula;
        public bool BlnTieneCaratulaReal => _objCaratula is not null;

        public void EstablecerCaratula(byte[]? arrBytesCaratula, string? strTituloPista)
        {
            _objCaratula?.Dispose();
            _objCaratula = null;
            _strIniciales = ExtraerIniciales(strTituloPista);

            if (arrBytesCaratula is null || arrBytesCaratula.Length < 16)
            {
                return;
            }

            try
            {
                using MemoryStream objFlujo = new MemoryStream(arrBytesCaratula, writable: false);
                using Image objImagen = Image.FromStream(objFlujo, useEmbeddedColorManagement: false, validateImageData: true);
                _objCaratula = new Bitmap(objImagen.Width, objImagen.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using Graphics grpCopia = Graphics.FromImage(_objCaratula);
                grpCopia.InterpolationMode = InterpolationMode.HighQualityBicubic;
                grpCopia.DrawImage(objImagen, new Rectangle(0, 0, _objCaratula.Width, _objCaratula.Height));
            }
            catch
            {
                _objCaratula?.Dispose();
                _objCaratula = null;
            }
        }

        public Bitmap? Renderizar(
            int intAncho,
            int intAlto,
            double dblDeltaSegundos,
            bool blnReproduciendo,
            bool blnTienePista,
            Color clrFondo,
            Color clrTexto,
            Color clrBorde,
            Color clrAcento,
            Color clrSuperficieControl)
        {
            if (intAncho <= 12 || intAlto <= 12)
            {
                return null;
            }

            if (_objBitmap is null || _objBitmap.Width != intAncho || _objBitmap.Height != intAlto)
            {
                _objBitmap?.Dispose();
                _objBitmap = new Bitmap(intAncho, intAlto, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            }

            if (blnReproduciendo)
            {
                _dblAnguloGrados = (_dblAnguloGrados + (dblDeltaSegundos * 95.0)) % 360.0;
            }

            using Graphics grp = Graphics.FromImage(_objBitmap);
            grp.SmoothingMode = SmoothingMode.AntiAlias;
            grp.InterpolationMode = InterpolationMode.HighQualityBicubic;
            grp.PixelOffsetMode = PixelOffsetMode.HighQuality;
            grp.Clear(clrFondo);

            if (!blnTienePista || intAncho <= intAlto + 6)
            {
                float fltTamSolo = Math.Min(intAncho, intAlto) - 4f;
                RectangleF rectSolo = new RectangleF(
                    (intAncho - fltTamSolo) * 0.5f,
                    (intAlto - fltTamSolo) * 0.5f,
                    fltTamSolo,
                    fltTamSolo);
                DibujarDiscoVinilo(grp, rectSolo, clrFondo, clrBorde, clrAcento);
                return _objBitmap;
            }

            // 1. Disco de vinilo giratorio asomando a la derecha de la funda
            float fltTamPortada = intAlto - 4f;
            float fltDiametroDisco = fltTamPortada - 4f;
            float fltDiscoX = Math.Min(intAncho - fltDiametroDisco - 1.5f, 2f + (fltTamPortada * 0.44f));
            float fltDiscoY = (intAlto - fltDiametroDisco) * 0.5f;
            RectangleF rectDisco = new RectangleF(fltDiscoX, fltDiscoY, fltDiametroDisco, fltDiametroDisco);
            DibujarDiscoVinilo(grp, rectDisco, clrFondo, clrBorde, clrAcento);

            // 2. Sombra suave proyectada por la funda sobre el vinilo
            RectangleF rectPortada = new RectangleF(1.5f, 2f, fltTamPortada, fltTamPortada);
            RectangleF rectSombra = new RectangleF(rectPortada.X + 2.2f, rectPortada.Y + 1.2f, rectPortada.Width, rectPortada.Height);
            using (GraphicsPath objRutaSombra = CrearRutaRedondeada(rectSombra, 8f))
            using (SolidBrush objBrochaSombra = new SolidBrush(Color.FromArgb(46, 0, 0, 0)))
            {
                grp.FillPath(objBrochaSombra, objRutaSombra);
            }

            // 3. Funda cuadrada redondeada con la carátula embebida (o diseño tipográfico editorial)
            using (GraphicsPath objRutaPortada = CrearRutaRedondeada(rectPortada, 8f))
            {
                Region objClipPrevio = grp.Clip;
                grp.SetClip(objRutaPortada);

                if (_objCaratula is not null)
                {
                    DibujarImagenRecorteCuadrado(grp, _objCaratula, rectPortada);
                }
                else
                {
                    DibujarFundaEditorialRespaldo(grp, rectPortada, clrSuperficieControl, clrTexto, clrAcento, clrBorde);
                }

                grp.Clip = objClipPrevio;

                using Pen objLapizMarco = new Pen(Color.FromArgb(165, clrBorde), 1f);
                grp.DrawPath(objLapizMarco, objRutaPortada);
            }

            return _objBitmap;
        }

        private void DibujarDiscoVinilo(
            Graphics grp,
            RectangleF rectDisco,
            Color clrFondo,
            Color clrBorde,
            Color clrAcento)
        {
            Color clrCuerpoVinilo = Color.FromArgb(24, 26, 31);
            using (SolidBrush objBrochaDisco = new SolidBrush(clrCuerpoVinilo))
            {
                grp.FillEllipse(objBrochaDisco, rectDisco);
            }

            using (Pen objLapizBordeExt = new Pen(Color.FromArgb(90, clrBorde), 0.9f))
            {
                grp.DrawEllipse(objLapizBordeExt, rectDisco);
            }

            // Surcos concéntricos finos
            using (Pen objLapizSurco = new Pen(Color.FromArgb(38, 255, 255, 255), 0.85f))
            {
                RectangleF rectSurco1 = RectangleF.Inflate(rectDisco, -rectDisco.Width * 0.12f, -rectDisco.Height * 0.12f);
                RectangleF rectSurco2 = RectangleF.Inflate(rectDisco, -rectDisco.Width * 0.22f, -rectDisco.Height * 0.22f);
                grp.DrawEllipse(objLapizSurco, rectSurco1);
                grp.DrawEllipse(objLapizSurco, rectSurco2);
            }

            // Reflejo especular giratorio
            using (Pen objLapizBrillo = new Pen(Color.FromArgb(115, 255, 255, 255), 1.4f))
            {
                RectangleF rectBrillo = RectangleF.Inflate(rectDisco, -rectDisco.Width * 0.17f, -rectDisco.Height * 0.17f);
                grp.DrawArc(objLapizBrillo, rectBrillo, (float)_dblAnguloGrados, 42f);
                grp.DrawArc(objLapizBrillo, rectBrillo, (float)(_dblAnguloGrados + 180.0), 42f);
            }

            // Etiqueta central (con miniatura giratoria de la carátula si existe)
            float fltCx = rectDisco.X + (rectDisco.Width * 0.5f);
            float fltCy = rectDisco.Y + (rectDisco.Height * 0.5f);
            float fltRadioEtiqueta = rectDisco.Width * 0.20f;
            RectangleF rectEtiqueta = new RectangleF(
                fltCx - fltRadioEtiqueta,
                fltCy - fltRadioEtiqueta,
                fltRadioEtiqueta * 2f,
                fltRadioEtiqueta * 2f);

            if (_objCaratula is not null)
            {
                using GraphicsPath objRutaEtiqueta = new GraphicsPath();
                objRutaEtiqueta.AddEllipse(rectEtiqueta);
                Region objClipPrevio = grp.Clip;
                GraphicsState objEstado = grp.Save();
                grp.SetClip(objRutaEtiqueta);
                grp.TranslateTransform(fltCx, fltCy);
                grp.RotateTransform((float)_dblAnguloGrados);
                grp.TranslateTransform(-fltCx, -fltCy);
                DibujarImagenRecorteCuadrado(grp, _objCaratula, rectEtiqueta);
                grp.Restore(objEstado);
                grp.Clip = objClipPrevio;
            }
            else
            {
                using SolidBrush objBrochaEtiqueta = new SolidBrush(clrAcento);
                grp.FillEllipse(objBrochaEtiqueta, rectEtiqueta);
            }

            float fltRadioEje = Math.Max(1.6f, rectDisco.Width * 0.045f);
            using (SolidBrush objBrochaEje = new SolidBrush(clrFondo))
            {
                grp.FillEllipse(
                    objBrochaEje,
                    fltCx - fltRadioEje,
                    fltCy - fltRadioEje,
                    fltRadioEje * 2f,
                    fltRadioEje * 2f);
            }
        }

        private void DibujarFundaEditorialRespaldo(
            Graphics grp,
            RectangleF rectPortada,
            Color clrSuperficie,
            Color clrTexto,
            Color clrAcento,
            Color clrBorde)
        {
            using (SolidBrush objBrochaFondo = new SolidBrush(clrSuperficie))
            {
                grp.FillRectangle(objBrochaFondo, rectPortada);
            }

            using (Pen objLapizAro = new Pen(Color.FromArgb(55, clrBorde), 1f))
            {
                RectangleF rectAro = RectangleF.Inflate(rectPortada, -5f, -5f);
                grp.DrawEllipse(objLapizAro, rectAro);
            }

            using Font fntMonograma = new Font("Segoe UI", Math.Max(8.5f, rectPortada.Height * 0.28f), FontStyle.Bold);
            using SolidBrush objBrochaTexto = new SolidBrush(clrTexto);
            using StringFormat objFmt = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            grp.DrawString(_strIniciales, fntMonograma, objBrochaTexto, rectPortada, objFmt);

            using SolidBrush objBrochaPunto = new SolidBrush(clrAcento);
            grp.FillEllipse(objBrochaPunto, rectPortada.Right - 9f, rectPortada.Top + 5f, 4f, 4f);
        }

        public static void DibujarImagenRecorteCuadrado(Graphics grp, Bitmap objImagen, RectangleF rectDestino)
        {
            int intLado = Math.Min(objImagen.Width, objImagen.Height);
            int intSrcX = (objImagen.Width - intLado) / 2;
            int intSrcY = (objImagen.Height - intLado) / 2;
            Rectangle rectOrigen = new Rectangle(intSrcX, intSrcY, intLado, intLado);
            grp.DrawImage(objImagen, rectDestino, rectOrigen, GraphicsUnit.Pixel);
        }

        private static string ExtraerIniciales(string? strTitulo)
        {
            if (string.IsNullOrWhiteSpace(strTitulo))
            {
                return "AV";
            }

            string[] arrPartes = strTitulo
                .Split(new[] { ' ', '-', '_', '.' }, StringSplitOptions.RemoveEmptyEntries);

            if (arrPartes.Length >= 2)
            {
                char ch1 = char.ToUpperInvariant(arrPartes[0][0]);
                char ch2 = char.ToUpperInvariant(arrPartes[1][0]);
                if (char.IsLetterOrDigit(ch1) && char.IsLetterOrDigit(ch2))
                {
                    return $"{ch1}{ch2}";
                }
            }

            string strLimpio = new string(strTitulo.Where(char.IsLetterOrDigit).Take(2).ToArray()).ToUpperInvariant();
            return string.IsNullOrEmpty(strLimpio) ? "AV" : strLimpio;
        }

        private static GraphicsPath CrearRutaRedondeada(RectangleF rectArea, float fltRadio)
        {
            GraphicsPath objRuta = new GraphicsPath();
            float fltDiametro = Math.Min(fltRadio * 2f, Math.Min(rectArea.Width, rectArea.Height));
            if (fltDiametro <= 0.5f)
            {
                objRuta.AddRectangle(rectArea);
                return objRuta;
            }

            objRuta.AddArc(rectArea.X, rectArea.Y, fltDiametro, fltDiametro, 180f, 90f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Y, fltDiametro, fltDiametro, 270f, 90f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Bottom - fltDiametro, fltDiametro, fltDiametro, 0f, 90f);
            objRuta.AddArc(rectArea.X, rectArea.Bottom - fltDiametro, fltDiametro, fltDiametro, 90f, 90f);
            objRuta.CloseFigure();
            return objRuta;
        }

        public void Dispose()
        {
            _objCaratula?.Dispose();
            _objCaratula = null;
            _objBitmap?.Dispose();
            _objBitmap = null;
        }
    }
}
