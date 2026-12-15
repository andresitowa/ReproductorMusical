using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AudioVision.Vista
{
    /// <summary>
    /// Deslizador retro con canal hundido, barra recorrida neón y perilla cromada.
    /// Conserva intacta la interacción nativa de TrackBar.
    /// </summary>
    public class DeslizadorRetro : TrackBar
    {
        private Color _clrCanal = Color.FromArgb(24, 30, 44);
        private Color _clrRelleno = Color.FromArgb(40, 150, 255);
        private Color _clrPerilla = Color.FromArgb(190, 225, 255);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrCanal
        {
            get => _clrCanal;
            set { _clrCanal = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrRelleno
        {
            get => _clrRelleno;
            set { _clrRelleno = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrPerilla
        {
            get => _clrPerilla;
            set { _clrPerilla = value; Invalidate(); }
        }

        public DeslizadorRetro()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);
            AutoSize = false;
            TickStyle = TickStyle.None;
            Cursor = Cursors.Hand;
        }

        protected override void OnValueChanged(EventArgs objArgumentos)
        {
            base.OnValueChanged(objArgumentos);
            Invalidate();
        }

        protected override void OnScroll(EventArgs objArgumentos)
        {
            base.OnScroll(objArgumentos);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs objArgumentos)
        {
            base.OnEnabledChanged(objArgumentos);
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

        // Dibuja el canal hundido, el progreso recorrido y la perilla cromada
        protected override void OnPaint(PaintEventArgs objArgumentos)
        {
            Graphics grpLienzo = objArgumentos.Graphics;
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;

            Color clrFondo = BackColor == Color.Transparent
                ? (Parent?.BackColor ?? Color.FromArgb(14, 18, 28))
                : BackColor;
            grpLienzo.Clear(clrFondo);

            float fltRadioPerilla = Math.Clamp((Height - 8f) * 0.44f, 5f, 8.5f);
            float fltMargenX = fltRadioPerilla + 3f;
            float fltAnchoCanal = Math.Max(10f, Width - (fltMargenX * 2f));
            float fltAltoCanal = 6f;
            float fltCentroY = Height * 0.5f;

            RectangleF rectCanal = new RectangleF(
                fltMargenX,
                fltCentroY - (fltAltoCanal * 0.5f),
                fltAnchoCanal,
                fltAltoCanal);

            Color clrCanalActual = Enabled ? _clrCanal : Color.FromArgb(46, 50, 58);
            Color clrRellenoActual = Enabled ? _clrRelleno : Color.FromArgb(95, 102, 114);
            Color clrPerillaActual = Enabled ? _clrPerilla : Color.FromArgb(128, 134, 144);

            // Canal hundido
            using (GraphicsPath objRutaCanal = CrearRutaRedondeada(rectCanal, fltAltoCanal * 0.5f))
            using (SolidBrush objBrochaCanal = new SolidBrush(clrCanalActual))
            using (Pen objLapizBordeCanal = new Pen(Color.FromArgb(70, 90, 120), 1f))
            {
                grpLienzo.FillPath(objBrochaCanal, objRutaCanal);
                grpLienzo.DrawPath(objLapizBordeCanal, objRutaCanal);
            }

            float fltRango = Math.Max(1f, Maximum - Minimum);
            float fltProporcion = Math.Clamp((Value - Minimum) / fltRango, 0f, 1f);
            float fltAnchoActivo = fltAnchoCanal * fltProporcion;

            // Parte recorrida
            if (fltAnchoActivo > 2f)
            {
                RectangleF rectActivo = new RectangleF(
                    rectCanal.X,
                    rectCanal.Y,
                    fltAnchoActivo,
                    rectCanal.Height);
                using GraphicsPath objRutaActivo = CrearRutaRedondeada(rectActivo, fltAltoCanal * 0.5f);
                using SolidBrush objBrochaActivo = new SolidBrush(clrRellenoActual);
                grpLienzo.FillPath(objBrochaActivo, objRutaActivo);
            }

            // Perilla redonda con degradado tipo cromo
            float fltCentroPerillaX = fltMargenX + fltAnchoActivo;
            RectangleF rectPerilla = new RectangleF(
                fltCentroPerillaX - fltRadioPerilla,
                fltCentroY - fltRadioPerilla,
                fltRadioPerilla * 2f,
                fltRadioPerilla * 2f);

            if (Focused && Enabled)
            {
                RectangleF rectFoco = RectangleF.Inflate(rectPerilla, 2.5f, 2.5f);
                using Pen objLapizFoco = new Pen(clrRellenoActual, 1.8f);
                grpLienzo.DrawEllipse(objLapizFoco, rectFoco);
            }

            using (LinearGradientBrush objBrochaPerilla = new LinearGradientBrush(
                rectPerilla,
                Color.White,
                clrPerillaActual,
                LinearGradientMode.Vertical))
            {
                grpLienzo.FillEllipse(objBrochaPerilla, rectPerilla);
            }

            using (Pen objLapizPerilla = new Pen(clrRellenoActual, 1.4f))
            {
                grpLienzo.DrawEllipse(objLapizPerilla, rectPerilla);
            }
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

            objRuta.AddArc(rectArea.X, rectArea.Y, fltDiametro, fltDiametro, 90f, 180f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Y, fltDiametro, fltDiametro, 270f, 180f);
            objRuta.CloseFigure();
            return objRuta;
        }
    }
}
