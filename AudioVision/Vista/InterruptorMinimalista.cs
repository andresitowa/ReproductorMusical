using System.ComponentModel;
using System.Drawing.Drawing2D;
using AudioVision.Utilidades;

namespace AudioVision.Vista
{
    /// <summary>
    /// Interruptor tipo píldora (toggle switch) que hereda de CheckBox para conservar accesibilidad y navegación por teclado.
    /// </summary>
    public class InterruptorMinimalista : CheckBox
    {
        private Color _clrPistaInactiva = Color.FromArgb(38, 50, 74);
        private Color _clrPistaActiva = Color.FromArgb(48, 224, 255);
        private Color _clrPerilla = Color.FromArgb(242, 246, 252);
        private bool _blnEncima;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrPistaInactiva
        {
            get => _clrPistaInactiva;
            set { _clrPistaInactiva = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrPistaActiva
        {
            get => _clrPistaActiva;
            set { _clrPistaActiva = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrPerilla
        {
            get => _clrPerilla;
            set { _clrPerilla = value; Invalidate(); }
        }

        public InterruptorMinimalista()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);
            AutoSize = false;
            Cursor = Cursors.Hand;
            Size = new Size(220, 28);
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

        protected override void OnPaint(PaintEventArgs objArgumentos)
        {
            Graphics grpLienzo = objArgumentos.Graphics;
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;

            Color clrFondo = BackColor == Color.Transparent
                ? (Parent?.BackColor ?? Color.FromArgb(15, 19, 29))
                : BackColor;
            grpLienzo.Clear(clrFondo);

            float fltAnchoPista = 34f;
            float fltAltoPista = 18f;
            float fltPistaY = (Height - fltAltoPista) * 0.5f;
            RectangleF rectPista = new RectangleF(2f, fltPistaY, fltAnchoPista, fltAltoPista);

            Color clrPista = Checked ? _clrPistaActiva : _clrPistaInactiva;
            if (!Enabled)
            {
                clrPista = Color.FromArgb(42, 46, 54);
            }

            using (GraphicsPath objRutaPista = CrearRutaCapsula(rectPista))
            using (SolidBrush objBrochaPista = new SolidBrush(clrPista))
            {
                grpLienzo.FillPath(objBrochaPista, objRutaPista);

                if (Focused && Enabled)
                {
                    using Pen objLapizFoco = new Pen(_clrPistaActiva, 1.5f);
                    grpLienzo.DrawPath(objLapizFoco, objRutaPista);
                }
                else if (_blnEncima && Enabled)
                {
                    using Pen objLapizHover = new Pen(Color.FromArgb(130, _clrPerilla), 1f);
                    grpLienzo.DrawPath(objLapizHover, objRutaPista);
                }
            }

            float fltDiametroPerilla = fltAltoPista - 4f;
            float fltPerillaX = Checked
                ? rectPista.Right - fltDiametroPerilla - 2f
                : rectPista.Left + 2f;
            RectangleF rectPerilla = new RectangleF(
                fltPerillaX,
                rectPista.Y + 2f,
                fltDiametroPerilla,
                fltDiametroPerilla);

            Color clrPerillaFinal = Checked && PaletaEstilos.CalcularLuminanciaRelativa(_clrPistaActiva) > 0.45
                ? Color.FromArgb(11, 14, 20)
                : _clrPerilla;

            using (SolidBrush objBrochaPerilla = new SolidBrush(clrPerillaFinal))
            {
                grpLienzo.FillEllipse(objBrochaPerilla, rectPerilla);
            }

            Rectangle rectTexto = new Rectangle(
                (int)rectPista.Right + 8,
                0,
                Math.Max(10, Width - (int)rectPista.Right - 10),
                Height);

            TextRenderer.DrawText(
                grpLienzo,
                Text,
                Font,
                rectTexto,
                Enabled ? ForeColor : Color.FromArgb(110, 118, 132),
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath CrearRutaCapsula(RectangleF rectArea)
        {
            GraphicsPath objRuta = new GraphicsPath();
            float fltDiametro = Math.Min(rectArea.Width, rectArea.Height);
            objRuta.AddArc(rectArea.X, rectArea.Y, fltDiametro, fltDiametro, 90f, 180f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Y, fltDiametro, fltDiametro, 270f, 180f);
            objRuta.CloseFigure();
            return objRuta;
        }
    }
}
