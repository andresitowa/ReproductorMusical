using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AudioVision.Vista
{
    public enum IconoRetro
    {
        Ninguno = 0,
        Abrir = 1,
        Reproducir = 2,
        Pausar = 3,
        Detener = 4,
        Silencio = 5,
        SinSonido = 6
    }

    /// <summary>
    /// Botón redondo o píldora con acabado retro tipo cromo/vidrio e icono vectorial propio.
    /// </summary>
    public class BotonRetro : Button
    {
        private Color _clrBase = Color.FromArgb(30, 88, 175);
        private Color _clrBrillo = Color.FromArgb(120, 210, 255);
        private Color _clrBorde = Color.FromArgb(65, 195, 255);
        private IconoRetro _objIcono = IconoRetro.Ninguno;
        private bool _blnEncima;
        private bool _blnPresionado;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrBase
        {
            get => _clrBase;
            set { _clrBase = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrBrillo
        {
            get => _clrBrillo;
            set { _clrBrillo = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrBorde
        {
            get => _clrBorde;
            set { _clrBorde = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IconoRetro ObjIcono
        {
            get => _objIcono;
            set { _objIcono = value; Invalidate(); }
        }

        public BotonRetro()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.SupportsTransparentBackColor
                | ControlStyles.ResizeRedraw,
                true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 1;
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs objArgumentos)
        {
            base.OnMouseEnter(objArgumentos);
            _blnEncima = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs objArgumentos)
        {
            base.OnMouseLeave(objArgumentos);
            _blnEncima = false;
            _blnPresionado = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs objArgumentos)
        {
            base.OnMouseDown(objArgumentos);
            if (objArgumentos.Button == MouseButtons.Left)
            {
                _blnPresionado = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs objArgumentos)
        {
            base.OnMouseUp(objArgumentos);
            _blnPresionado = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs objArgumentos)
        {
            base.OnEnabledChanged(objArgumentos);
            if (!Enabled)
            {
                _blnEncima = false;
                _blnPresionado = false;
            }
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs objArgumentos)
        {
            base.OnGotFocus(objArgumentos);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs objArgumentos)
        {
            base.OnLostFocus(objArgumentos);
            Invalidate();
        }

        // Dibuja el cuerpo cromado, brillo superior, borde de foco e icono/texto
        protected override void OnPaint(PaintEventArgs objArgumentos)
        {
            Graphics grpLienzo = objArgumentos.Graphics;
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;

            Color clrFondoPadre = Parent?.BackColor ?? Color.FromArgb(14, 18, 28);
            grpLienzo.Clear(clrFondoPadre);

            RectangleF rectExterior = new RectangleF(2f, 2f, Math.Max(8f, Width - 5f), Math.Max(8f, Height - 5f));
            RectangleF rectInterior = RectangleF.Inflate(rectExterior, -2f, -2f);

            Color clrBaseActual = Enabled ? _clrBase : DesaturarColor(_clrBase);
            Color clrBrilloActual = Enabled ? _clrBrillo : DesaturarColor(_clrBrillo);
            Color clrBordeActual = FlatAppearance.BorderColor.IsEmpty
                ? _clrBorde
                : FlatAppearance.BorderColor;
            if (!Enabled)
            {
                clrBordeActual = DesaturarColor(clrBordeActual);
            }

            if (_blnEncima && Enabled && !_blnPresionado)
            {
                clrBaseActual = AclararColor(clrBaseActual, 26);
                clrBrilloActual = AclararColor(clrBrilloActual, 22);
            }

            using GraphicsPath objRutaExterior = CrearRutaCapsula(rectExterior);
            using GraphicsPath objRutaInterior = CrearRutaCapsula(rectInterior);

            // Aro exterior oscuro metálico
            using (SolidBrush objBrochaAro = new SolidBrush(Color.FromArgb(16, 20, 30)))
            {
                grpLienzo.FillPath(objBrochaAro, objRutaExterior);
            }

            // Relleno principal con degradado vertical (invertido si está presionado)
            Color clrSuperior = _blnPresionado ? OscurecerColor(clrBaseActual, 35) : clrBrilloActual;
            Color clrInferior = _blnPresionado ? clrBrilloActual : OscurecerColor(clrBaseActual, 45);
            using (LinearGradientBrush objBrochaFondo = new LinearGradientBrush(
                rectInterior,
                clrSuperior,
                clrInferior,
                LinearGradientMode.Vertical))
            {
                grpLienzo.FillPath(objBrochaFondo, objRutaInterior);
            }

            // Brillo semitransparente tipo vidrio en la mitad superior
            if (Enabled)
            {
                RectangleF rectReflejo = new RectangleF(
                    rectInterior.X + 2f,
                    rectInterior.Y + 1.5f,
                    Math.Max(4f, rectInterior.Width - 4f),
                    Math.Max(4f, rectInterior.Height * 0.48f));
                using GraphicsPath objRutaReflejo = CrearRutaCapsula(rectReflejo);
                int intAlfaSuperior = _blnEncima ? 160 : 125;
                using LinearGradientBrush objBrochaReflejo = new LinearGradientBrush(
                    rectReflejo,
                    Color.FromArgb(intAlfaSuperior, Color.White),
                    Color.FromArgb(12, Color.White),
                    LinearGradientMode.Vertical);
                grpLienzo.FillPath(objBrochaReflejo, objRutaReflejo);
            }

            // Borde principal y realce de foco
            float fltGrosorBorde = Math.Max(1.5f, FlatAppearance.BorderSize);
            if (Focused && Enabled)
            {
                fltGrosorBorde = Math.Max(fltGrosorBorde, 2.5f);
            }

            using (Pen objLapizBorde = new Pen(clrBordeActual, fltGrosorBorde))
            {
                grpLienzo.DrawPath(objLapizBorde, objRutaExterior);
            }

            Color clrContenido = Enabled ? ForeColor : Color.FromArgb(145, 152, 165);
            float fltDesplazamiento = _blnPresionado ? 1f : 0f;
            DibujarContenido(grpLienzo, rectInterior, clrContenido, fltDesplazamiento);
        }

        private void DibujarContenido(Graphics grpLienzo, RectangleF rectArea, Color clrContenido, float fltDesplazamiento)
        {
            bool blnTieneTexto = !string.IsNullOrWhiteSpace(Text);
            bool blnTieneIcono = _objIcono != IconoRetro.Ninguno;

            if (blnTieneIcono && !blnTieneTexto)
            {
                float fltTamano = Math.Min(rectArea.Width, rectArea.Height) * 0.44f;
                RectangleF rectIcono = new RectangleF(
                    rectArea.X + ((rectArea.Width - fltTamano) * 0.5f),
                    rectArea.Y + ((rectArea.Height - fltTamano) * 0.5f) + fltDesplazamiento,
                    fltTamano,
                    fltTamano);
                DibujarIcono(grpLienzo, rectIcono, clrContenido);
                return;
            }

            if (blnTieneIcono && blnTieneTexto)
            {
                bool blnHorizontal = rectArea.Width > rectArea.Height * 1.25f;
                if (blnHorizontal)
                {
                    float fltTamano = rectArea.Height * 0.42f;
                    RectangleF rectIcono = new RectangleF(
                        rectArea.X + 10f,
                        rectArea.Y + ((rectArea.Height - fltTamano) * 0.5f) + fltDesplazamiento,
                        fltTamano,
                        fltTamano);
                    DibujarIcono(grpLienzo, rectIcono, clrContenido);

                    RectangleF rectTexto = new RectangleF(
                        rectIcono.Right + 5f,
                        rectArea.Y + fltDesplazamiento,
                        Math.Max(10f, rectArea.Right - rectIcono.Right - 10f),
                        rectArea.Height);
                    DibujarTextoCentrado(grpLienzo, rectTexto, clrContenido);
                }
                else
                {
                    float fltTamano = Math.Min(rectArea.Width, rectArea.Height) * 0.34f;
                    RectangleF rectIcono = new RectangleF(
                        rectArea.X + ((rectArea.Width - fltTamano) * 0.5f),
                        rectArea.Y + (rectArea.Height * 0.16f) + fltDesplazamiento,
                        fltTamano,
                        fltTamano);
                    DibujarIcono(grpLienzo, rectIcono, clrContenido);

                    RectangleF rectTexto = new RectangleF(
                        rectArea.X + 4f,
                        rectIcono.Bottom + 1f,
                        rectArea.Width - 8f,
                        Math.Max(10f, rectArea.Bottom - rectIcono.Bottom - 2f));
                    DibujarTextoCentrado(grpLienzo, rectTexto, clrContenido);
                }

                return;
            }

            if (blnTieneTexto)
            {
                RectangleF rectTexto = new RectangleF(
                    rectArea.X + 4f,
                    rectArea.Y + fltDesplazamiento,
                    rectArea.Width - 8f,
                    rectArea.Height);
                DibujarTextoCentrado(grpLienzo, rectTexto, clrContenido);
            }
        }

        private void DibujarTextoCentrado(Graphics grpLienzo, RectangleF rectTexto, Color clrContenido)
        {
            using SolidBrush objBrochaTexto = new SolidBrush(clrContenido);
            using StringFormat objFormato = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };
            grpLienzo.DrawString(Text, Font, objBrochaTexto, rectTexto, objFormato);
        }

        private void DibujarIcono(Graphics grpLienzo, RectangleF rectIcono, Color clrColor)
        {
            using SolidBrush objBrocha = new SolidBrush(clrColor);
            using Pen objLapiz = new Pen(clrColor, Math.Max(1.8f, rectIcono.Width * 0.11f))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            switch (_objIcono)
            {
                case IconoRetro.Reproducir:
                {
                    float fltDespX = rectIcono.Width * 0.10f;
                    PointF[] arrTriangulo =
                    {
                        new PointF(rectIcono.Left + fltDespX, rectIcono.Top),
                        new PointF(rectIcono.Right + (fltDespX * 0.3f), rectIcono.Top + (rectIcono.Height * 0.5f)),
                        new PointF(rectIcono.Left + fltDespX, rectIcono.Bottom)
                    };
                    grpLienzo.FillPolygon(objBrocha, arrTriangulo);
                    break;
                }
                case IconoRetro.Pausar:
                {
                    float fltAnchoBarra = rectIcono.Width * 0.30f;
                    grpLienzo.FillRectangle(objBrocha, rectIcono.Left + (rectIcono.Width * 0.10f), rectIcono.Top, fltAnchoBarra, rectIcono.Height);
                    grpLienzo.FillRectangle(objBrocha, rectIcono.Right - (rectIcono.Width * 0.10f) - fltAnchoBarra, rectIcono.Top, fltAnchoBarra, rectIcono.Height);
                    break;
                }
                case IconoRetro.Detener:
                {
                    float fltMargen = rectIcono.Width * 0.12f;
                    grpLienzo.FillRectangle(
                        objBrocha,
                        rectIcono.Left + fltMargen,
                        rectIcono.Top + fltMargen,
                        rectIcono.Width - (fltMargen * 2f),
                        rectIcono.Height - (fltMargen * 2f));
                    break;
                }
                case IconoRetro.Abrir:
                {
                    PointF[] arrCarpeta =
                    {
                        new PointF(rectIcono.Left, rectIcono.Top + (rectIcono.Height * 0.18f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.38f), rectIcono.Top + (rectIcono.Height * 0.18f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.50f), rectIcono.Top + (rectIcono.Height * 0.32f)),
                        new PointF(rectIcono.Right, rectIcono.Top + (rectIcono.Height * 0.32f)),
                        new PointF(rectIcono.Right, rectIcono.Bottom - (rectIcono.Height * 0.10f)),
                        new PointF(rectIcono.Left, rectIcono.Bottom - (rectIcono.Height * 0.10f))
                    };
                    grpLienzo.FillPolygon(objBrocha, arrCarpeta);
                    break;
                }
                case IconoRetro.Silencio:
                case IconoRetro.SinSonido:
                {
                    PointF[] arrParlante =
                    {
                        new PointF(rectIcono.Left, rectIcono.Top + (rectIcono.Height * 0.34f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.26f), rectIcono.Top + (rectIcono.Height * 0.34f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.56f), rectIcono.Top + (rectIcono.Height * 0.10f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.56f), rectIcono.Bottom - (rectIcono.Height * 0.10f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.26f), rectIcono.Bottom - (rectIcono.Height * 0.34f)),
                        new PointF(rectIcono.Left, rectIcono.Bottom - (rectIcono.Height * 0.34f))
                    };
                    grpLienzo.FillPolygon(objBrocha, arrParlante);

                    if (_objIcono == IconoRetro.Silencio)
                    {
                        float fltArcoX = rectIcono.Left + (rectIcono.Width * 0.54f);
                        grpLienzo.DrawArc(objLapiz, fltArcoX, rectIcono.Top + (rectIcono.Height * 0.25f), rectIcono.Width * 0.28f, rectIcono.Height * 0.50f, -55f, 110f);
                        grpLienzo.DrawArc(objLapiz, fltArcoX + (rectIcono.Width * 0.12f), rectIcono.Top + (rectIcono.Height * 0.12f), rectIcono.Width * 0.34f, rectIcono.Height * 0.76f, -55f, 110f);
                    }
                    else
                    {
                        float fltX1 = rectIcono.Left + (rectIcono.Width * 0.68f);
                        float fltX2 = rectIcono.Right;
                        float fltY1 = rectIcono.Top + (rectIcono.Height * 0.28f);
                        float fltY2 = rectIcono.Bottom - (rectIcono.Height * 0.28f);
                        grpLienzo.DrawLine(objLapiz, fltX1, fltY1, fltX2, fltY2);
                        grpLienzo.DrawLine(objLapiz, fltX2, fltY1, fltX1, fltY2);
                    }

                    break;
                }
            }
        }

        private static GraphicsPath CrearRutaCapsula(RectangleF rectArea)
        {
            GraphicsPath objRuta = new GraphicsPath();
            float fltDiametro = Math.Min(rectArea.Width, rectArea.Height);
            if (Math.Abs(rectArea.Width - rectArea.Height) <= 2f)
            {
                objRuta.AddEllipse(rectArea);
                return objRuta;
            }

            objRuta.AddArc(rectArea.X, rectArea.Y, fltDiametro, fltDiametro, 90f, 180f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Y, fltDiametro, fltDiametro, 270f, 180f);
            objRuta.CloseFigure();
            return objRuta;
        }

        private static Color AclararColor(Color clrColor, int intDelta)
        {
            return Color.FromArgb(
                clrColor.A,
                Math.Min(255, clrColor.R + intDelta),
                Math.Min(255, clrColor.G + intDelta),
                Math.Min(255, clrColor.B + intDelta));
        }

        private static Color OscurecerColor(Color clrColor, int intDelta)
        {
            return Color.FromArgb(
                clrColor.A,
                Math.Max(0, clrColor.R - intDelta),
                Math.Max(0, clrColor.G - intDelta),
                Math.Max(0, clrColor.B - intDelta));
        }

        private static Color DesaturarColor(Color clrColor)
        {
            int intGris = (int)((clrColor.R * 0.3f) + (clrColor.G * 0.59f) + (clrColor.B * 0.11f));
            int intApagado = Math.Clamp((intGris + 55) / 2, 42, 110);
            return Color.FromArgb(255, intApagado, intApagado, intApagado + 6);
        }
    }
}
