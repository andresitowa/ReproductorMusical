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
        private const int IntWmEraseBkgnd = 0x0014;
        private const int IntWmMouseMove = 0x0200;
        private const int IntWmLButtonDown = 0x0201;
        private const int IntWmLButtonUp = 0x0202;
        private const int IntWmMouseWheel = 0x020A;
        private const int IntWmKeyDown = 0x0100;
        private const int IntTbmSetPos = 0x0405;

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
            Invalidate(ClientRectangle, false);
        }

        protected override void OnScroll(EventArgs objArgumentos)
        {
            base.OnScroll(objArgumentos);
            Invalidate(ClientRectangle, false);
        }

        protected override void OnEnabledChanged(EventArgs objArgumentos)
        {
            base.OnEnabledChanged(objArgumentos);
            Invalidate(ClientRectangle, false);
        }

        protected override void OnGotFocus(EventArgs objArgumentos)
        {
            base.OnGotFocus(objArgumentos);
            Invalidate(ClientRectangle, false);
        }

        protected override void OnLostFocus(EventArgs objArgumentos)
        {
            base.OnLostFocus(objArgumentos);
            Invalidate(ClientRectangle, false);
        }

        protected override void OnPaintBackground(PaintEventArgs objArgumentos)
        {
            // El fondo completo se limpia en OnPaint con doble búfer para evitar parpadeo y rastros.
        }

        // Fuerza invalidación completa antes y después del arrastre nativo para evitar rastros de la perilla
        protected override void WndProc(ref Message objMensaje)
        {
            if (objMensaje.Msg == IntWmEraseBkgnd)
            {
                objMensaje.Result = (IntPtr)1;
                return;
            }

            bool blnRequiereRepintadoCompleto =
                objMensaje.Msg == IntWmLButtonDown
                || objMensaje.Msg == IntWmLButtonUp
                || objMensaje.Msg == IntWmMouseWheel
                || objMensaje.Msg == IntWmKeyDown
                || objMensaje.Msg == IntTbmSetPos
                || (objMensaje.Msg == IntWmMouseMove && (MouseButtons & MouseButtons.Left) == MouseButtons.Left);

            if (blnRequiereRepintadoCompleto)
            {
                Invalidate(ClientRectangle, false);
            }

            base.WndProc(ref objMensaje);

            if (blnRequiereRepintadoCompleto)
            {
                Invalidate(ClientRectangle, false);
            }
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

            float fltRadioPerilla = Math.Clamp((Height - 10f) * 0.40f, 4.5f, 7.5f);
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
