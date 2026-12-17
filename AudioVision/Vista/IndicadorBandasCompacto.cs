using System.Drawing.Drawing2D;
using AudioVision.Modelo;

namespace AudioVision.Vista
{
    /// <summary>
    /// Renderizador minimalista de tres micro-barras (Graves, Medios, Agudos) para el encabezado.
    /// </summary>
    public sealed class IndicadorBandasCompacto : IDisposable
    {
        private Bitmap? _objBitmap;
        private float _fltGravesSuave;
        private float _fltMediosSuave;
        private float _fltAgudosSuave;

        public Bitmap? Renderizar(
            int intAncho,
            int intAlto,
            DatosAudio objDatos,
            double dblTiempoDelta,
            bool blnMovimientoReducido,
            Color clrFondo,
            Color clrGraves,
            Color clrMedios,
            Color clrAgudos,
            Color clrTexto)
        {
            if (intAncho <= 8 || intAlto <= 8)
            {
                return null;
            }

            if (_objBitmap is null || _objBitmap.Width != intAncho || _objBitmap.Height != intAlto)
            {
                _objBitmap?.Dispose();
                _objBitmap = new Bitmap(intAncho, intAlto, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            }

            float fltSuavizado = blnMovimientoReducido
                ? Math.Clamp((float)(dblTiempoDelta * 5.0), 0.08f, 0.25f)
                : Math.Clamp((float)(dblTiempoDelta * 14.0), 0.15f, 0.65f);

            float fltFactor = blnMovimientoReducido ? 0.65f : 1.0f;
            _fltGravesSuave += (Math.Clamp(objDatos.FltEnergiaGraves * fltFactor, 0f, 1f) - _fltGravesSuave) * fltSuavizado;
            _fltMediosSuave += (Math.Clamp(objDatos.FltEnergiaMedios * fltFactor, 0f, 1f) - _fltMediosSuave) * fltSuavizado;
            _fltAgudosSuave += (Math.Clamp(objDatos.FltEnergiaAgudos * fltFactor, 0f, 1f) - _fltAgudosSuave) * fltSuavizado;

            using Graphics grpLienzo = Graphics.FromImage(_objBitmap);
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            grpLienzo.Clear(clrFondo);

            (string StrEtiqueta, float FltNivel, Color ClrColor)[] arrBandas =
            {
                ("G", _fltGravesSuave, clrGraves),
                ("M", _fltMediosSuave, clrMedios),
                ("A", _fltAgudosSuave, clrAgudos)
            };

            int intColumnas = arrBandas.Length;
            float fltEspacio = 6f;
            float fltAnchoCol = (intAncho - (fltEspacio * (intColumnas - 1))) / (float)intColumnas;
            float fltAltoBarra = Math.Max(6f, intAlto - 13f);

            using Font fntMini = new Font("Segoe UI", 6.0f, FontStyle.Bold);
            using SolidBrush objBrochaTexto = new SolidBrush(Color.FromArgb(190, clrTexto));
            using SolidBrush objBrochaPista = new SolidBrush(Color.FromArgb(32, clrTexto));

            for (int intI = 0; intI < intColumnas; intI++)
            {
                float fltX = intI * (fltAnchoCol + fltEspacio);
                RectangleF rectPista = new RectangleF(fltX, 1f, fltAnchoCol, fltAltoBarra);
                grpLienzo.FillRectangle(objBrochaPista, rectPista);

                float fltRellenoAlto = Math.Max(2f, fltAltoBarra * arrBandas[intI].FltNivel);
                RectangleF rectRelleno = new RectangleF(
                    fltX,
                    rectPista.Bottom - fltRellenoAlto,
                    fltAnchoCol,
                    fltRellenoAlto);
                using SolidBrush objBrochaBarra = new SolidBrush(arrBandas[intI].ClrColor);
                grpLienzo.FillRectangle(objBrochaBarra, rectRelleno);

                RectangleF rectEtiqueta = new RectangleF(fltX, rectPista.Bottom, fltAnchoCol, 12f);
                using StringFormat objFmt = new StringFormat { Alignment = StringAlignment.Center };
                grpLienzo.DrawString(arrBandas[intI].StrEtiqueta, fntMini, objBrochaTexto, rectEtiqueta, objFmt);
            }

            return _objBitmap;
        }

        public void Dispose()
        {
            _objBitmap?.Dispose();
            _objBitmap = null;
        }
    }
}
