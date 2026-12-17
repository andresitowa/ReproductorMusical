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

        private Color _clrCanal = Color.FromArgb(24, 31, 46);
        private Color _clrRelleno = Color.FromArgb(48, 224, 255);
        private Color _clrPerilla = Color.FromArgb(242, 246, 252);
        private bool _blnEncima;
        private bool _blnArrastrando;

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

        protected override void OnMouseEnter(EventArgs objArgumentos)
        {
            base.OnMouseEnter(objArgumentos);
            _blnEncima = true;
            Invalidate(ClientRectangle, false);
        }

        protected override void OnMouseLeave(EventArgs objArgumentos)
        {
            base.OnMouseLeave(objArgumentos);
            _blnEncima = false;
            Invalidate(ClientRectangle, false);
        }

        protected override void OnMouseCaptureChanged(EventArgs objArgumentos)
        {
            base.OnMouseCaptureChanged(objArgumentos);
            _blnArrastrando = false;
        }

        private void ActualizarValorDesdeX(int intX)
        {
            const float fltMargenX = 8f;
            float fltAnchoCanal = Math.Max(1f, Width - (fltMargenX * 2f));
            float fltProporcion = Math.Clamp((intX - fltMargenX) / fltAnchoCanal, 0f, 1f);
            int intNuevoValor = Math.Clamp((int)MathF.Round(Minimum + (fltProporcion * (Maximum - Minimum))), Minimum, Maximum);
            if (intNuevoValor != Value)
            {
                Value = intNuevoValor;
                OnScroll(EventArgs.Empty);
                Invalidate(ClientRectangle, false);
                Update();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs objArgumentos)
        {
            // El fondo completo se limpia en OnPaint con doble búfer para evitar parpadeo y rastros.
        }

        // Fuerza invalidación completa y maneja el arrastre directo para actualizar Value y etiquetas en tiempo real
        protected override void WndProc(ref Message objMensaje)
        {
            if (objMensaje.Msg == IntWmEraseBkgnd)
            {
                objMensaje.Result = (IntPtr)1;
                return;
            }

            if (objMensaje.Msg == IntWmLButtonDown && Enabled)
            {
                int intX = (short)(objMensaje.LParam.ToInt64() & 0xFFFF);
                int intY = (short)((objMensaje.LParam.ToInt64() >> 16) & 0xFFFF);
                Focus();
                _blnArrastrando = true;
                Capture = true;
                OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, intX, intY, 0));
                ActualizarValorDesdeX(intX);
                return;
            }

            if (objMensaje.Msg == IntWmMouseMove && _blnArrastrando && Enabled)
            {
                int intX = (short)(objMensaje.LParam.ToInt64() & 0xFFFF);
                int intY = (short)((objMensaje.LParam.ToInt64() >> 16) & 0xFFFF);
                ActualizarValorDesdeX(intX);
                OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, intX, intY, 0));
                return;
            }

            if (objMensaje.Msg == IntWmLButtonUp && _blnArrastrando)
            {
                int intX = (short)(objMensaje.LParam.ToInt64() & 0xFFFF);
                int intY = (short)((objMensaje.LParam.ToInt64() >> 16) & 0xFFFF);
                _blnArrastrando = false;
                Capture = false;
                ActualizarValorDesdeX(intX);
                OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, intX, intY, 0));
                return;
            }

            bool blnRequiereRepintadoCompleto =
                objMensaje.Msg == IntWmMouseWheel
                || objMensaje.Msg == IntWmKeyDown
                || objMensaje.Msg == IntTbmSetPos;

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

        private Color ObtenerColorFondoOpaco()
        {
            if (BackColor != Color.Transparent && BackColor.A == 255)
            {
                return BackColor;
            }

            Control? objActual = Parent;
            while (objActual is not null)
            {
                if (objActual.BackColor != Color.Transparent && objActual.BackColor.A == 255)
                {
                    return objActual.BackColor;
                }

                objActual = objActual.Parent;
            }

            return Color.FromArgb(21, 30, 48);
        }

        // Dibuja el canal limpio, relleno luminoso y perilla con micro-halo futurista
        protected override void OnPaint(PaintEventArgs objArgumentos)
        {
            Graphics grpLienzo = objArgumentos.Graphics;
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;

            grpLienzo.Clear(ObtenerColorFondoOpaco());

            float fltRadioPerilla = (_blnEncima || Focused) && Enabled ? 5.8f : 4.4f;
            float fltMargenX = 8f;
            float fltAnchoCanal = Math.Max(10f, Width - (fltMargenX * 2f));
            float fltAltoCanal = _blnEncima && Enabled ? 4.5f : 3.5f;
            float fltCentroY = Height * 0.5f;

            RectangleF rectCanal = new RectangleF(
                fltMargenX,
                fltCentroY - (fltAltoCanal * 0.5f),
                fltAnchoCanal,
                fltAltoCanal);

            Color clrCanalActual = Enabled ? _clrCanal : Color.FromArgb(36, 42, 52);
            Color clrRellenoActual = Enabled ? _clrRelleno : Color.FromArgb(85, 92, 104);
            Color clrPerillaActual = Enabled ? _clrPerilla : Color.FromArgb(120, 126, 138);

            using (GraphicsPath objRutaCanal = CrearRutaRedondeada(rectCanal, fltAltoCanal * 0.5f))
            using (SolidBrush objBrochaCanal = new SolidBrush(clrCanalActual))
            {
                grpLienzo.FillPath(objBrochaCanal, objRutaCanal);
            }

            float fltRango = Math.Max(1f, Maximum - Minimum);
            float fltProporcion = Math.Clamp((Value - Minimum) / fltRango, 0f, 1f);
            float fltAnchoActivo = fltAnchoCanal * fltProporcion;

            if (fltAnchoActivo > 1.5f)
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

            float fltCentroPerillaX = fltMargenX + fltAnchoActivo;
            RectangleF rectPerilla = new RectangleF(
                fltCentroPerillaX - fltRadioPerilla,
                fltCentroY - fltRadioPerilla,
                fltRadioPerilla * 2f,
                fltRadioPerilla * 2f);

            if ((_blnEncima || Focused) && Enabled)
            {
                RectangleF rectHalo = RectangleF.Inflate(rectPerilla, 2.5f, 2.5f);
                using SolidBrush objBrochaHalo = new SolidBrush(Color.FromArgb(60, clrRellenoActual));
                grpLienzo.FillEllipse(objBrochaHalo, rectHalo);
            }

            using (SolidBrush objBrochaPerilla = new SolidBrush(clrPerillaActual))
            {
                grpLienzo.FillEllipse(objBrochaPerilla, rectPerilla);
            }

            using (Pen objLapizPerilla = new Pen(clrRellenoActual, 1.2f))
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
