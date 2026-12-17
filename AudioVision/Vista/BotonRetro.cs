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
        SinSonido = 6,
        Info = 7,
        PantallaCompleta = 8,
        Ajustes = 9,
        Anterior = 10,
        Siguiente = 11,
        Agregar = 12,
        Repetir = 13,
        Aleatorio = 14,
        Favorito = 15,
        Camara = 16
    }

    /// <summary>
    /// Botón redondo o píldora con estética oscura futurista limpia, halo sutil e icono vectorial propio.
    /// </summary>
    public class BotonRetro : Button
    {
        private Color _clrBase = Color.FromArgb(24, 31, 46);
        private Color _clrBrillo = Color.FromArgb(48, 224, 255);
        private Color _clrBorde = Color.FromArgb(38, 50, 74);
        private IconoRetro _objIcono = IconoRetro.Ninguno;
        private bool _blnEsPrimario;
        private bool _blnActivo;
        private bool _blnEstiloFantasma;
        private bool _blnEstiloSidebar;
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

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool BlnEsPrimario
        {
            get => _blnEsPrimario;
            set { _blnEsPrimario = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool BlnActivo
        {
            get => _blnActivo;
            set { _blnActivo = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool BlnEstiloFantasma
        {
            get => _blnEstiloFantasma;
            set { _blnEstiloFantasma = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool BlnEstiloSidebar
        {
            get => _blnEstiloSidebar;
            set { _blnEstiloSidebar = value; Invalidate(); }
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

        private Color ObtenerColorFondoPadre()
        {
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

        // Dibuja superficie futurista limpia, micro-resplandor sutil, borde fino e icono/texto
        protected override void OnPaint(PaintEventArgs objArgumentos)
        {
            if (_blnEstiloSidebar)
            {
                DibujarEstiloSidebar(objArgumentos.Graphics);
                return;
            }

            Graphics grpLienzo = objArgumentos.Graphics;
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;

            Color clrFondoPadre = ObtenerColorFondoPadre();
            grpLienzo.Clear(clrFondoPadre);

            RectangleF rectCuerpo = new RectangleF(2.5f, 2.5f, Math.Max(8f, Width - 6f), Math.Max(8f, Height - 6f));
            Color clrBordeBase = FlatAppearance.BorderColor.IsEmpty ? _clrBorde : FlatAppearance.BorderColor;
            Color clrFondo;
            Color clrBordeActual;
            Color clrContenido;

            if (!Enabled)
            {
                if (_blnEsPrimario)
                {
                    bool blnFondoClaro = AudioVision.Utilidades.PaletaEstilos.CalcularLuminanciaRelativa(clrFondoPadre) > 0.45;
                    clrFondo = blnFondoClaro ? Color.FromArgb(215, 219, 226) : Color.FromArgb(44, 56, 78);
                    clrBordeActual = clrFondo;
                    clrContenido = blnFondoClaro ? Color.White : Color.FromArgb(150, 165, 190);
                }
                else
                {
                    clrFondo = _blnEstiloFantasma ? Color.Transparent : DesaturarColor(_clrBase);
                    clrBordeActual = _blnEstiloFantasma ? Color.Transparent : DesaturarColor(clrBordeBase);
                    clrContenido = Color.FromArgb(148, 156, 170);
                }
            }
            else if (_blnEsPrimario)
            {
                clrFondo = _blnPresionado
                    ? OscurecerColor(_clrBrillo, 28)
                    : _blnEncima
                        ? AclararColor(_clrBrillo, 18)
                        : _clrBrillo;
                clrBordeActual = AclararColor(clrFondo, 24);
                clrContenido = AudioVision.Utilidades.PaletaEstilos.CalcularLuminanciaRelativa(clrFondo) > 0.35
                    ? Color.FromArgb(9, 12, 18)
                    : Color.White;
            }
            else if (_blnActivo)
            {
                bool blnFondoClaro = AudioVision.Utilidades.PaletaEstilos.CalcularLuminanciaRelativa(clrFondoPadre) > 0.5;
                if (blnFondoClaro)
                {
                    clrFondo = _blnEncima ? AclararColor(_clrBrillo, 18) : _clrBrillo;
                    clrBordeActual = clrFondo;
                    clrContenido = AudioVision.Utilidades.PaletaEstilos.CalcularLuminanciaRelativa(clrFondo) > 0.35
                        ? Color.FromArgb(17, 19, 24)
                        : Color.White;
                }
                else
                {
                    clrFondo = Color.FromArgb(_blnEncima ? 56 : 36, _clrBrillo);
                    clrBordeActual = _clrBrillo;
                    clrContenido = _clrBrillo;
                }
            }
            else if (_blnEstiloFantasma)
            {
                clrFondo = _blnPresionado
                    ? Color.FromArgb(28, ForeColor)
                    : _blnEncima
                        ? Color.FromArgb(16, ForeColor)
                        : Color.Transparent;
                clrBordeActual = Color.Transparent;
                clrContenido = ForeColor;
            }
            else
            {
                clrFondo = _blnPresionado
                    ? OscurecerColor(_clrBase, 10)
                    : _blnEncima
                        ? AclararColor(_clrBase, 14)
                        : _clrBase;
                clrBordeActual = _blnEncima ? _clrBrillo : clrBordeBase;
                clrContenido = ForeColor;
            }

            // Halo futurista sutil en botón primario, activo o hover
            if (Enabled && (_blnEsPrimario || _blnActivo || _blnEncima))
            {
                RectangleF rectHalo = RectangleF.Inflate(rectCuerpo, 1.5f, 1.5f);
                using GraphicsPath objRutaHalo = CrearRutaCapsula(rectHalo);
                using Pen objLapizHalo = new Pen(Color.FromArgb(_blnEsPrimario ? 80 : 48, _clrBrillo), 2.2f);
                grpLienzo.DrawPath(objLapizHalo, objRutaHalo);
            }

            using GraphicsPath objRuta = CrearRutaCapsula(rectCuerpo);
            if (clrFondo != Color.Transparent)
            {
                using SolidBrush objBrochaFondo = new SolidBrush(clrFondo);
                grpLienzo.FillPath(objBrochaFondo, objRuta);
            }

            if (clrBordeActual != Color.Transparent)
            {
                float fltGrosor = Focused && Enabled ? 1.8f : 1f;
                Color clrBordeFinal = Focused && Enabled ? _clrBrillo : clrBordeActual;
                using Pen objLapizBorde = new Pen(clrBordeFinal, fltGrosor);
                grpLienzo.DrawPath(objLapizBorde, objRuta);
            }
            else if (Focused && Enabled)
            {
                using Pen objLapizFoco = new Pen(_clrBrillo, 1.6f);
                grpLienzo.DrawPath(objLapizFoco, objRuta);
            }

            float fltDesplazamiento = _blnPresionado ? 1f : 0f;
            DibujarContenido(grpLienzo, rectCuerpo, clrContenido, fltDesplazamiento);
        }

        private void DibujarContenido(Graphics grpLienzo, RectangleF rectArea, Color clrContenido, float fltDesplazamiento)
        {
            bool blnTieneTexto = !string.IsNullOrWhiteSpace(Text);
            bool blnTieneIcono = _objIcono != IconoRetro.Ninguno;

            if (blnTieneIcono && !blnTieneTexto)
            {
                float fltTamano = Math.Min(rectArea.Width, rectArea.Height) * (_blnEstiloFantasma ? 0.50f : 0.44f);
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
                    SizeF szTexto = grpLienzo.MeasureString(Text, Font);
                    float fltAnchoGrupo = fltTamano + 7f + szTexto.Width;
                    float fltInicioX = rectArea.X + Math.Max(10f, (rectArea.Width - fltAnchoGrupo) * 0.5f);

                    RectangleF rectIcono = new RectangleF(
                        fltInicioX,
                        rectArea.Y + ((rectArea.Height - fltTamano) * 0.5f) + fltDesplazamiento,
                        fltTamano,
                        fltTamano);
                    DibujarIcono(grpLienzo, rectIcono, clrContenido);

                    RectangleF rectTexto = new RectangleF(
                        rectIcono.Right + 6f,
                        rectArea.Y + fltDesplazamiento,
                        szTexto.Width + 4f,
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
                case IconoRetro.Info:
                {
                    grpLienzo.DrawEllipse(objLapiz, rectIcono);
                    float fltCx = rectIcono.X + (rectIcono.Width * 0.5f);
                    float fltPuntoR = Math.Max(1.2f, rectIcono.Width * 0.08f);
                    grpLienzo.FillEllipse(objBrocha, fltCx - fltPuntoR, rectIcono.Top + (rectIcono.Height * 0.24f) - fltPuntoR, fltPuntoR * 2f, fltPuntoR * 2f);
                    grpLienzo.DrawLine(objLapiz, fltCx, rectIcono.Top + (rectIcono.Height * 0.44f), fltCx, rectIcono.Bottom - (rectIcono.Height * 0.24f));
                    break;
                }
                case IconoRetro.PantallaCompleta:
                {
                    float fltTramo = rectIcono.Width * 0.30f;
                    grpLienzo.DrawLine(objLapiz, rectIcono.Left, rectIcono.Top + fltTramo, rectIcono.Left, rectIcono.Top);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Left, rectIcono.Top, rectIcono.Left + fltTramo, rectIcono.Top);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Right - fltTramo, rectIcono.Top, rectIcono.Right, rectIcono.Top);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Right, rectIcono.Top, rectIcono.Right, rectIcono.Top + fltTramo);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Left, rectIcono.Bottom - fltTramo, rectIcono.Left, rectIcono.Bottom);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Left, rectIcono.Bottom, rectIcono.Left + fltTramo, rectIcono.Bottom);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Right - fltTramo, rectIcono.Bottom, rectIcono.Right, rectIcono.Bottom);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Right, rectIcono.Bottom - fltTramo, rectIcono.Right, rectIcono.Bottom);
                    break;
                }
                case IconoRetro.Ajustes:
                {
                    float fltPasoY = rectIcono.Height * 0.26f;
                    for (int intI = 0; intI < 3; intI++)
                    {
                        float fltY = rectIcono.Top + (rectIcono.Height * 0.20f) + (intI * fltPasoY);
                        grpLienzo.DrawLine(objLapiz, rectIcono.Left, fltY, rectIcono.Right, fltY);
                        float fltPerillaX = intI == 1 ? rectIcono.Right - (rectIcono.Width * 0.28f) : rectIcono.Left + (rectIcono.Width * (0.28f + (intI * 0.14f)));
                        float fltR = Math.Max(1.6f, rectIcono.Width * 0.12f);
                        grpLienzo.FillEllipse(objBrocha, fltPerillaX - fltR, fltY - fltR, fltR * 2f, fltR * 2f);
                    }
                    break;
                }
                case IconoRetro.Anterior:
                {
                    float fltBarraW = Math.Max(1.8f, rectIcono.Width * 0.14f);
                    grpLienzo.FillRectangle(objBrocha, rectIcono.Left + (rectIcono.Width * 0.08f), rectIcono.Top + (rectIcono.Height * 0.12f), fltBarraW, rectIcono.Height * 0.76f);
                    PointF[] arrTri =
                    {
                        new PointF(rectIcono.Right - (rectIcono.Width * 0.08f), rectIcono.Top + (rectIcono.Height * 0.12f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.26f), rectIcono.Top + (rectIcono.Height * 0.5f)),
                        new PointF(rectIcono.Right - (rectIcono.Width * 0.08f), rectIcono.Bottom - (rectIcono.Height * 0.12f))
                    };
                    grpLienzo.FillPolygon(objBrocha, arrTri);
                    break;
                }
                case IconoRetro.Siguiente:
                {
                    float fltBarraW = Math.Max(1.8f, rectIcono.Width * 0.14f);
                    grpLienzo.FillRectangle(objBrocha, rectIcono.Right - (rectIcono.Width * 0.08f) - fltBarraW, rectIcono.Top + (rectIcono.Height * 0.12f), fltBarraW, rectIcono.Height * 0.76f);
                    PointF[] arrTri =
                    {
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.08f), rectIcono.Top + (rectIcono.Height * 0.12f)),
                        new PointF(rectIcono.Right - (rectIcono.Width * 0.26f), rectIcono.Top + (rectIcono.Height * 0.5f)),
                        new PointF(rectIcono.Left + (rectIcono.Width * 0.08f), rectIcono.Bottom - (rectIcono.Height * 0.12f))
                    };
                    grpLienzo.FillPolygon(objBrocha, arrTri);
                    break;
                }
                case IconoRetro.Agregar:
                {
                    float fltCx = rectIcono.Left + (rectIcono.Width * 0.5f);
                    float fltCy = rectIcono.Top + (rectIcono.Height * 0.5f);
                    grpLienzo.DrawLine(objLapiz, fltCx, rectIcono.Top + 1f, fltCx, rectIcono.Bottom - 1f);
                    grpLienzo.DrawLine(objLapiz, rectIcono.Left + 1f, fltCy, rectIcono.Right - 1f, fltCy);
                    break;
                }
                case IconoRetro.Repetir:
                {
                    RectangleF rectArco = new RectangleF(
                        rectIcono.Left + (rectIcono.Width * 0.08f),
                        rectIcono.Top + (rectIcono.Height * 0.12f),
                        rectIcono.Width * 0.84f,
                        rectIcono.Height * 0.76f);
                    grpLienzo.DrawArc(objLapiz, rectArco, 200f, 145f);
                    grpLienzo.DrawArc(objLapiz, rectArco, 20f, 145f);
                    float fltPunta = rectIcono.Width * 0.16f;
                    grpLienzo.DrawLine(objLapiz, rectArco.Right, rectArco.Top + (rectArco.Height * 0.25f), rectArco.Right - fltPunta, rectArco.Top + (rectArco.Height * 0.05f));
                    grpLienzo.DrawLine(objLapiz, rectArco.Left, rectArco.Bottom - (rectArco.Height * 0.25f), rectArco.Left + fltPunta, rectArco.Bottom - (rectArco.Height * 0.05f));
                    break;
                }
                case IconoRetro.Aleatorio:
                {
                    float fltX0 = rectIcono.Left + (rectIcono.Width * 0.08f);
                    float fltX1 = rectIcono.Right - (rectIcono.Width * 0.12f);
                    float fltYTop = rectIcono.Top + (rectIcono.Height * 0.24f);
                    float fltYBot = rectIcono.Bottom - (rectIcono.Height * 0.24f);
                    float fltMidX = (fltX0 + fltX1) * 0.5f;
                    grpLienzo.DrawLine(objLapiz, fltX0, fltYTop, fltMidX - 1f, fltYTop);
                    grpLienzo.DrawLine(objLapiz, fltMidX - 1f, fltYTop, fltMidX + 1f, fltYBot);
                    grpLienzo.DrawLine(objLapiz, fltMidX + 1f, fltYBot, fltX1, fltYBot);

                    grpLienzo.DrawLine(objLapiz, fltX0, fltYBot, fltMidX - 1f, fltYBot);
                    grpLienzo.DrawLine(objLapiz, fltMidX - 1f, fltYBot, fltMidX + 1f, fltYTop);
                    grpLienzo.DrawLine(objLapiz, fltMidX + 1f, fltYTop, fltX1, fltYTop);

                    float fltF = rectIcono.Width * 0.16f;
                    grpLienzo.DrawLine(objLapiz, fltX1 - fltF, fltYTop - fltF * 0.7f, fltX1, fltYTop);
                    grpLienzo.DrawLine(objLapiz, fltX1 - fltF, fltYTop + fltF * 0.7f, fltX1, fltYTop);
                    grpLienzo.DrawLine(objLapiz, fltX1 - fltF, fltYBot - fltF * 0.7f, fltX1, fltYBot);
                    grpLienzo.DrawLine(objLapiz, fltX1 - fltF, fltYBot + fltF * 0.7f, fltX1, fltYBot);
                    break;
                }
                case IconoRetro.Favorito:
                {
                    float fltCx = rectIcono.Left + (rectIcono.Width * 0.5f);
                    float fltTop = rectIcono.Top + (rectIcono.Height * 0.22f);
                    float fltW = rectIcono.Width * 0.42f;
                    float fltH = rectIcono.Height * 0.62f;
                    using GraphicsPath objCorazon = new GraphicsPath();
                    objCorazon.AddBezier(
                        fltCx, fltTop + fltH * 0.26f,
                        fltCx - fltW * 0.55f, fltTop - fltH * 0.15f,
                        fltCx - fltW * 1.15f, fltTop + fltH * 0.42f,
                        fltCx, fltTop + fltH);
                    objCorazon.AddBezier(
                        fltCx, fltTop + fltH,
                        fltCx + fltW * 1.15f, fltTop + fltH * 0.42f,
                        fltCx + fltW * 0.55f, fltTop - fltH * 0.15f,
                        fltCx, fltTop + fltH * 0.26f);
                    objCorazon.CloseFigure();
                    if (_blnActivo)
                    {
                        grpLienzo.FillPath(objBrocha, objCorazon);
                    }
                    else
                    {
                        grpLienzo.DrawPath(objLapiz, objCorazon);
                    }
                    break;
                }
                case IconoRetro.Camara:
                {
                    RectangleF rectCuerpo = new RectangleF(
                        rectIcono.Left + (rectIcono.Width * 0.08f),
                        rectIcono.Top + (rectIcono.Height * 0.24f),
                        rectIcono.Width * 0.84f,
                        rectIcono.Height * 0.62f);
                    grpLienzo.DrawRectangle(objLapiz, rectCuerpo.X, rectCuerpo.Y, rectCuerpo.Width, rectCuerpo.Height);
                    float fltVisorW = rectCuerpo.Width * 0.34f;
                    grpLienzo.DrawLine(objLapiz, rectCuerpo.X + (rectCuerpo.Width * 0.22f), rectCuerpo.Y, rectCuerpo.X + (rectCuerpo.Width * 0.33f), rectIcono.Top + (rectIcono.Height * 0.12f));
                    grpLienzo.DrawLine(objLapiz, rectCuerpo.X + (rectCuerpo.Width * 0.33f), rectIcono.Top + (rectIcono.Height * 0.12f), rectCuerpo.X + (rectCuerpo.Width * 0.33f) + fltVisorW, rectIcono.Top + (rectIcono.Height * 0.12f));
                    grpLienzo.DrawLine(objLapiz, rectCuerpo.X + (rectCuerpo.Width * 0.33f) + fltVisorW, rectIcono.Top + (rectIcono.Height * 0.12f), rectCuerpo.X + (rectCuerpo.Width * 0.78f), rectCuerpo.Y);
                    float fltLente = Math.Min(rectCuerpo.Width, rectCuerpo.Height) * 0.46f;
                    grpLienzo.DrawEllipse(
                        objLapiz,
                        rectCuerpo.Left + ((rectCuerpo.Width - fltLente) * 0.5f),
                        rectCuerpo.Top + ((rectCuerpo.Height - fltLente) * 0.5f),
                        fltLente,
                        fltLente);
                    break;
                }
            }
        }

        private void DibujarEstiloSidebar(Graphics grpLienzo)
        {
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            Color clrFondoPadre = ObtenerColorFondoPadre();
            grpLienzo.Clear(clrFondoPadre);

            RectangleF rectCuerpo = new RectangleF(1f, 1f, Math.Max(10f, Width - 3f), Math.Max(10f, Height - 3f));
            using GraphicsPath objRuta = CrearRutaRedondeada(rectCuerpo, 8f);

            if (_blnActivo)
            {
                using SolidBrush objBrochaActivo = new SolidBrush(Color.FromArgb(34, _clrBrillo));
                grpLienzo.FillPath(objBrochaActivo, objRuta);

                using Pen objLapizActivo = new Pen(Color.FromArgb(110, _clrBrillo), 1f);
                grpLienzo.DrawPath(objLapizActivo, objRuta);

                RectangleF rectIndicador = new RectangleF(rectCuerpo.X + 3f, rectCuerpo.Y + 6f, 3f, Math.Max(6f, rectCuerpo.Height - 12f));
                using SolidBrush objBrochaIndicador = new SolidBrush(_clrBrillo);
                grpLienzo.FillRectangle(objBrochaIndicador, rectIndicador);
            }
            else if (_blnEncima)
            {
                using SolidBrush objBrochaHover = new SolidBrush(Color.FromArgb(22, Color.White));
                grpLienzo.FillPath(objBrochaHover, objRuta);
            }

            if (Focused && Enabled)
            {
                using Pen objLapizFoco = new Pen(_clrBrillo, 1.4f);
                grpLienzo.DrawPath(objLapizFoco, objRuta);
            }

            Color clrTexto = !Enabled
                ? Color.FromArgb(105, 114, 128)
                : _blnActivo
                    ? _clrBrillo
                    : ForeColor;

            Rectangle rectTexto = new Rectangle(14, 0, Math.Max(10, Width - 20), Height);
            TextRenderer.DrawText(
                grpLienzo,
                Text,
                Font,
                rectTexto,
                clrTexto,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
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
