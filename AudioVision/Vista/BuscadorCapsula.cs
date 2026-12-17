using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AudioVision.Vista
{
    /// <summary>
    /// Campo de búsqueda con forma de cápsula completamente redondeada (estilo Spotify),
    /// lupa vectorial integrada y botón rápido para limpiar el texto.
    /// </summary>
    public class BuscadorCapsula : UserControl
    {
        private readonly TextBox _txtInterno;
        private Color _clrFondoPadre = Color.White;
        private Color _clrFondoCapsula = Color.FromArgb(234, 236, 239);
        private Color _clrBorde = Color.FromArgb(220, 223, 228);
        private Color _clrFoco = Color.FromArgb(24, 26, 31);
        private Color _clrTexto = Color.FromArgb(20, 22, 26);
        private Color _clrIcono = Color.FromArgb(89, 96, 107);
        private bool _blnTieneFoco;
        private RectangleF _rectLimpiar = RectangleF.Empty;

        public event EventHandler? TextoCambiado;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrFondoPadre
        {
            get => _clrFondoPadre;
            set { _clrFondoPadre = value; BackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrFondoCapsula
        {
            get => _clrFondoCapsula;
            set
            {
                _clrFondoCapsula = value;
                _txtInterno.BackColor = value;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrBorde
        {
            get => _clrBorde;
            set { _clrBorde = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrFoco
        {
            get => _clrFoco;
            set { _clrFoco = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrTexto
        {
            get => _clrTexto;
            set
            {
                _clrTexto = value;
                _txtInterno.ForeColor = value;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ClrIcono
        {
            get => _clrIcono;
            set { _clrIcono = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TextoBusqueda
        {
            get => _txtInterno.Text;
            set => _txtInterno.Text = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PlaceholderText
        {
            get => _txtInterno.PlaceholderText;
            set => _txtInterno.PlaceholderText = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new string? AccessibleName
        {
            get => base.AccessibleName;
            set
            {
                base.AccessibleName = value;
                if (_txtInterno is not null)
                {
                    _txtInterno.AccessibleName = value;
                }
            }
        }

        public BuscadorCapsula()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);

            Height = 30;
            MinimumSize = new Size(80, 26);
            Cursor = Cursors.IBeam;

            _txtInterno = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                BackColor = _clrFondoCapsula,
                ForeColor = _clrTexto,
                PlaceholderText = "Buscar pista..."
            };

            _txtInterno.TextChanged += (_, _) =>
            {
                Invalidate();
                TextoCambiado?.Invoke(this, EventArgs.Empty);
            };
            _txtInterno.GotFocus += (_, _) => { _blnTieneFoco = true; Invalidate(); };
            _txtInterno.LostFocus += (_, _) => { _blnTieneFoco = false; Invalidate(); };

            Controls.Add(_txtInterno);
            ActualizarDisposicionInterna();
        }

        protected override void OnResize(EventArgs objArgs)
        {
            base.OnResize(objArgs);
            ActualizarDisposicionInterna();
        }

        protected override void OnFontChanged(EventArgs objArgs)
        {
            base.OnFontChanged(objArgs);
            if (_txtInterno is not null)
            {
                _txtInterno.Font = Font;
                ActualizarDisposicionInterna();
            }
        }

        protected override void OnMouseDown(MouseEventArgs objArgs)
        {
            base.OnMouseDown(objArgs);
            if (!string.IsNullOrEmpty(_txtInterno.Text) && _rectLimpiar.Contains(objArgs.Location))
            {
                _txtInterno.Clear();
                _txtInterno.Focus();
                return;
            }

            _txtInterno.Focus();
        }

        protected override void OnMouseMove(MouseEventArgs objArgs)
        {
            base.OnMouseMove(objArgs);
            bool blnSobreLimpiar = !string.IsNullOrEmpty(_txtInterno.Text) && _rectLimpiar.Contains(objArgs.Location);
            Cursor = blnSobreLimpiar ? Cursors.Hand : Cursors.IBeam;
        }

        private void ActualizarDisposicionInterna()
        {
            if (_txtInterno is null)
            {
                return;
            }

            int intIzq = 30;
            int intDer = 24;
            int intAltoTexto = Math.Max(16, _txtInterno.PreferredHeight);
            int intY = Math.Max(2, (Height - intAltoTexto) / 2);
            _txtInterno.Location = new Point(intIzq, intY);
            _txtInterno.Width = Math.Max(24, Width - intIzq - intDer);
            _rectLimpiar = new RectangleF(Width - 22f, (Height - 16f) * 0.5f, 16f, 16f);
        }

        protected override void OnPaint(PaintEventArgs objArgs)
        {
            Graphics grp = objArgs.Graphics;
            grp.SmoothingMode = SmoothingMode.AntiAlias;
            grp.Clear(_clrFondoPadre);

            RectangleF rectCapsula = new RectangleF(1f, 1f, Math.Max(16f, Width - 3f), Math.Max(16f, Height - 3f));
            using GraphicsPath objRuta = CrearRutaCapsula(rectCapsula);

            using (SolidBrush objBrochaFondo = new SolidBrush(_clrFondoCapsula))
            {
                grp.FillPath(objBrochaFondo, objRuta);
            }

            using (Pen objLapizBorde = new Pen(_blnTieneFoco ? _clrFoco : _clrBorde, _blnTieneFoco ? 1.4f : 1f))
            {
                grp.DrawPath(objLapizBorde, objRuta);
            }

            // Lupa vectorial minimalista a la izquierda
            float fltLupaTam = 8.5f;
            float fltLupaX = 11f;
            float fltLupaY = (Height - fltLupaTam) * 0.5f - 1f;
            using (Pen objLapizIcono = new Pen(_clrIcono, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                grp.DrawEllipse(objLapizIcono, fltLupaX, fltLupaY, fltLupaTam, fltLupaTam);
                grp.DrawLine(
                    objLapizIcono,
                    fltLupaX + fltLupaTam - 1.2f,
                    fltLupaY + fltLupaTam - 1.2f,
                    fltLupaX + fltLupaTam + 2.6f,
                    fltLupaY + fltLupaTam + 2.6f);

                // Botón rápido "×" cuando hay texto
                if (!string.IsNullOrEmpty(_txtInterno.Text))
                {
                    float fltCx = Width - 14f;
                    float fltCy = Height * 0.5f;
                    float fltR = 3.2f;
                    grp.DrawLine(objLapizIcono, fltCx - fltR, fltCy - fltR, fltCx + fltR, fltCy + fltR);
                    grp.DrawLine(objLapizIcono, fltCx - fltR, fltCy + fltR, fltCx + fltR, fltCy - fltR);
                }
            }
        }

        private static GraphicsPath CrearRutaCapsula(RectangleF rectArea)
        {
            GraphicsPath objRuta = new GraphicsPath();
            float fltDiametro = Math.Min(rectArea.Width, rectArea.Height);
            if (fltDiametro <= 1f)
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
