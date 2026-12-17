namespace AudioVision.Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlTarjetaPrincipal = null!;
        private TableLayoutPanel tlpTarjeta = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTituloApp = null!;
        private TableLayoutPanel tlpModosCentro = null!;
        private FlowLayoutPanel flpModos = null!;
        private BotonRetro btnModoCombinado = null!;
        private BotonRetro btnModoEspectro = null!;
        private BotonRetro btnModoOnda = null!;
        private BotonRetro btnModoFiguras = null!;
        private BotonRetro btnModoBezier = null!;
        private BotonRetro btnModoBSpline = null!;
        private BotonRetro btnModo3D = null!;
        private FlowLayoutPanel flpHeaderDer = null!;
        private PictureBox picBandasMini = null!;
        private Label lblNotaDominante = null!;
        private Label lblFps = null!;
        private BotonRetro btnCaptura = null!;
        private BotonRetro btnInfoMath = null!;
        private BotonRetro btnStudio = null!;
        private BotonRetro btnInmersivo = null!;
        private Panel pnlSepTop = null!;
        private Panel pnlCentroGaleria = null!;
        private Panel pnlUnidadCentral = null!;
        private PictureBox picVisualizador = null!;
        private Panel pnlStudio = null!;
        private TableLayoutPanel tlpStudioTabs = null!;
        private BotonRetro btnTabCola = null!;
        private BotonRetro btnTabEstudio = null!;
        private Panel pnlVistaCola = null!;
        private FlowLayoutPanel flpColaAcciones = null!;
        private BotonRetro btnAgregarPistas = null!;
        private BotonRetro btnLimpiarCola = null!;
        private Panel pnlColaBusqueda = null!;
        private BuscadorCapsula buscadorCola = null!;
        private BotonRetro btnSoloFavoritos = null!;
        private ListBox lstCola = null!;
        private ContextMenuStrip cmsCola = null!;
        private ToolStripMenuItem mniReproducirCola = null!;
        private ToolStripMenuItem mniFavoritoCola = null!;
        private ToolStripMenuItem mniQuitarCola = null!;
        private Panel pnlVistaEstudio = null!;
        private Label lblSecPresets = null!;
        private BotonRetro btnPresetEditorial = null!;
        private BotonRetro btnPresetBassClub = null!;
        private BotonRetro btnPresetTecnico = null!;
        private BotonRetro btnPresetNeon = null!;
        private Label lblSecColor = null!;
        private Label lblTema = null!;
        private ComboBox cmbTemas = null!;
        private BotonRetro btnColorPrimario = null!;
        private BotonRetro btnColorSecundario = null!;
        private Label lblSecDinamica = null!;
        private Label lblSensibilidad = null!;
        private DeslizadorRetro trkSensibilidad = null!;
        private Label lblEscala = null!;
        private DeslizadorRetro trkEscala = null!;
        private Label lblVelocidad = null!;
        private DeslizadorRetro trkVelocidad = null!;
        private Label lblPerspectiva = null!;
        private DeslizadorRetro trkPerspectiva = null!;
        private Label lblSuavizado = null!;
        private DeslizadorRetro trkSuavizado = null!;
        private Label lblSecGeometria = null!;
        private Label lblBarras = null!;
        private ComboBox cmbBarras = null!;
        private Label lblFigura3D = null!;
        private ComboBox cmbFigura3D = null!;
        private InterruptorMinimalista chkEspectroEspejo = null!;
        private InterruptorMinimalista chkCuadriculaTecnica = null!;
        private InterruptorMinimalista chkEstelaLuminosa = null!;
        private InterruptorMinimalista chkPoligonoControl = null!;
        private InterruptorMinimalista chkMovimientoReducido = null!;
        private BotonRetro btnRestablecerEstudio = null!;
        private Panel pnlSepBot = null!;
        private TableLayoutPanel tlpDockInferior = null!;
        private TableLayoutPanel tlpIzqConVinilo = null!;
        private PictureBox picVinilo = null!;
        private TableLayoutPanel tlpInfoIzq = null!;
        private Label lblPista = null!;
        private Label lblArtista = null!;
        private TableLayoutPanel tlpEstadoContextual = null!;
        private Label lblEstado = null!;
        private Label lblMensajeContextual = null!;
        private TableLayoutPanel tlpCentroDock = null!;
        private TableLayoutPanel tlpTransporte = null!;
        private FlowLayoutPanel flpMultimedia = null!;
        private BotonRetro btnRepetir = null!;
        private BotonRetro btnAnterior = null!;
        private BotonRetro btnDetener = null!;
        private BotonRetro btnReproducir = null!;
        private BotonRetro btnPausar = null!;
        private BotonRetro btnSiguiente = null!;
        private BotonRetro btnAleatorio = null!;
        private TableLayoutPanel tlpProgreso = null!;
        private Label lblTiempoActual = null!;
        private DeslizadorRetro trkProgreso = null!;
        private Label lblTiempoTotal = null!;
        private TableLayoutPanel tlpDerDock = null!;
        private FlowLayoutPanel flpDerDock = null!;
        private BotonRetro btnFavorito = null!;
        private BotonRetro btnSilencio = null!;
        private DeslizadorRetro trkVolumen = null!;
        private Label lblVolumen = null!;
        private BotonRetro btnAbrir = null!;
        private System.Windows.Forms.Timer tmrAnimacion = null!;
        private ToolTip tipAyuda = null!;

        protected override void Dispose(bool blnDisposing)
        {
            if (blnDisposing)
            {
                LiberarRecursosVista();
                components?.Dispose();
            }

            base.Dispose(blnDisposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlTarjetaPrincipal = new Panel();
            tlpTarjeta = new TableLayoutPanel();
            tlpHeader = new TableLayoutPanel();
            lblTituloApp = new Label();
            tlpModosCentro = new TableLayoutPanel();
            flpModos = new FlowLayoutPanel();
            btnModoCombinado = new BotonRetro();
            btnModoEspectro = new BotonRetro();
            btnModoOnda = new BotonRetro();
            btnModoFiguras = new BotonRetro();
            btnModoBezier = new BotonRetro();
            btnModoBSpline = new BotonRetro();
            btnModo3D = new BotonRetro();
            flpHeaderDer = new FlowLayoutPanel();
            picBandasMini = new PictureBox();
            lblNotaDominante = new Label();
            lblFps = new Label();
            btnCaptura = new BotonRetro();
            btnInfoMath = new BotonRetro();
            btnStudio = new BotonRetro();
            btnInmersivo = new BotonRetro();
            pnlSepTop = new Panel();
            pnlCentroGaleria = new Panel();
            pnlUnidadCentral = new Panel();
            picVisualizador = new PictureBox();
            pnlStudio = new Panel();
            tlpStudioTabs = new TableLayoutPanel();
            btnTabCola = new BotonRetro();
            btnTabEstudio = new BotonRetro();
            pnlVistaCola = new Panel();
            flpColaAcciones = new FlowLayoutPanel();
            btnAgregarPistas = new BotonRetro();
            btnLimpiarCola = new BotonRetro();
            pnlColaBusqueda = new Panel();
            buscadorCola = new BuscadorCapsula();
            btnSoloFavoritos = new BotonRetro();
            lstCola = new ListBox();
            cmsCola = new ContextMenuStrip(components);
            mniReproducirCola = new ToolStripMenuItem();
            mniFavoritoCola = new ToolStripMenuItem();
            mniQuitarCola = new ToolStripMenuItem();
            pnlVistaEstudio = new Panel();
            lblSecPresets = new Label();
            btnPresetEditorial = new BotonRetro();
            btnPresetBassClub = new BotonRetro();
            btnPresetTecnico = new BotonRetro();
            btnPresetNeon = new BotonRetro();
            lblSecColor = new Label();
            lblTema = new Label();
            cmbTemas = new ComboBox();
            btnColorPrimario = new BotonRetro();
            btnColorSecundario = new BotonRetro();
            lblSecDinamica = new Label();
            lblSensibilidad = new Label();
            trkSensibilidad = new DeslizadorRetro();
            lblEscala = new Label();
            trkEscala = new DeslizadorRetro();
            lblVelocidad = new Label();
            trkVelocidad = new DeslizadorRetro();
            lblPerspectiva = new Label();
            trkPerspectiva = new DeslizadorRetro();
            lblSuavizado = new Label();
            trkSuavizado = new DeslizadorRetro();
            lblSecGeometria = new Label();
            lblBarras = new Label();
            cmbBarras = new ComboBox();
            lblFigura3D = new Label();
            cmbFigura3D = new ComboBox();
            chkEspectroEspejo = new InterruptorMinimalista();
            chkCuadriculaTecnica = new InterruptorMinimalista();
            chkEstelaLuminosa = new InterruptorMinimalista();
            chkPoligonoControl = new InterruptorMinimalista();
            chkMovimientoReducido = new InterruptorMinimalista();
            btnRestablecerEstudio = new BotonRetro();
            pnlSepBot = new Panel();
            tlpDockInferior = new TableLayoutPanel();
            tlpIzqConVinilo = new TableLayoutPanel();
            picVinilo = new PictureBox();
            tlpInfoIzq = new TableLayoutPanel();
            lblPista = new Label();
            lblArtista = new Label();
            tlpEstadoContextual = new TableLayoutPanel();
            lblEstado = new Label();
            lblMensajeContextual = new Label();
            tlpCentroDock = new TableLayoutPanel();
            tlpTransporte = new TableLayoutPanel();
            flpMultimedia = new FlowLayoutPanel();
            btnRepetir = new BotonRetro();
            btnAnterior = new BotonRetro();
            btnDetener = new BotonRetro();
            btnReproducir = new BotonRetro();
            btnPausar = new BotonRetro();
            btnSiguiente = new BotonRetro();
            btnAleatorio = new BotonRetro();
            tlpProgreso = new TableLayoutPanel();
            lblTiempoActual = new Label();
            trkProgreso = new DeslizadorRetro();
            lblTiempoTotal = new Label();
            tlpDerDock = new TableLayoutPanel();
            flpDerDock = new FlowLayoutPanel();
            btnFavorito = new BotonRetro();
            btnSilencio = new BotonRetro();
            trkVolumen = new DeslizadorRetro();
            lblVolumen = new Label();
            btnAbrir = new BotonRetro();
            tmrAnimacion = new System.Windows.Forms.Timer(components);
            tipAyuda = new ToolTip(components);

            pnlTarjetaPrincipal.SuspendLayout();
            tlpTarjeta.SuspendLayout();
            tlpHeader.SuspendLayout();
            tlpModosCentro.SuspendLayout();
            flpModos.SuspendLayout();
            flpHeaderDer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBandasMini).BeginInit();
            pnlCentroGaleria.SuspendLayout();
            pnlUnidadCentral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVisualizador).BeginInit();
            pnlStudio.SuspendLayout();
            tlpStudioTabs.SuspendLayout();
            pnlVistaCola.SuspendLayout();
            flpColaAcciones.SuspendLayout();
            pnlVistaEstudio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkSensibilidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkEscala).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVelocidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkPerspectiva).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkSuavizado).BeginInit();
            tlpDockInferior.SuspendLayout();
            tlpIzqConVinilo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVinilo).BeginInit();
            tlpInfoIzq.SuspendLayout();
            tlpEstadoContextual.SuspendLayout();
            tlpCentroDock.SuspendLayout();
            tlpTransporte.SuspendLayout();
            flpMultimedia.SuspendLayout();
            tlpProgreso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkProgreso).BeginInit();
            tlpDerDock.SuspendLayout();
            flpDerDock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkVolumen).BeginInit();
            SuspendLayout();

            // pnlTarjetaPrincipal (marco blanco editorial redondeado)
            pnlTarjetaPrincipal.BackColor = Color.White;
            pnlTarjetaPrincipal.Controls.Add(tlpTarjeta);
            pnlTarjetaPrincipal.Dock = DockStyle.Fill;
            pnlTarjetaPrincipal.Name = "pnlTarjetaPrincipal";
            pnlTarjetaPrincipal.Padding = new Padding(20, 14, 20, 14);

            // tlpTarjeta: 0 = Header (44px), 1 = SepTop (10px), 2 = Galería (100%), 3 = SepBot (10px), 4 = Dock (78px)
            tlpTarjeta.BackColor = Color.White;
            tlpTarjeta.ColumnCount = 1;
            tlpTarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTarjeta.Controls.Add(tlpHeader, 0, 0);
            tlpTarjeta.Controls.Add(pnlSepTop, 0, 1);
            tlpTarjeta.Controls.Add(pnlCentroGaleria, 0, 2);
            tlpTarjeta.Controls.Add(pnlSepBot, 0, 3);
            tlpTarjeta.Controls.Add(tlpDockInferior, 0, 4);
            tlpTarjeta.Dock = DockStyle.Fill;
            tlpTarjeta.Name = "tlpTarjeta";
            tlpTarjeta.RowCount = 5;
            tlpTarjeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTarjeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tlpTarjeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTarjeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tlpTarjeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.BackColor = Color.White;
            tlpHeader.ColumnCount = 3;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(lblTituloApp, 0, 0);
            tlpHeader.Controls.Add(tlpModosCentro, 1, 0);
            tlpHeader.Controls.Add(flpHeaderDer, 2, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTituloApp.AutoSize = true;
            lblTituloApp.Dock = DockStyle.Fill;
            lblTituloApp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloApp.Margin = new Padding(0, 0, 10, 0);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Text = "AUDIOVISION";
            lblTituloApp.TextAlign = ContentAlignment.MiddleLeft;

            // tlpModosCentro (centra las 7 píldoras de modo)
            tlpModosCentro.AutoSize = true;
            tlpModosCentro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpModosCentro.BackColor = Color.White;
            tlpModosCentro.ColumnCount = 3;
            tlpModosCentro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpModosCentro.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpModosCentro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpModosCentro.Controls.Add(flpModos, 1, 0);
            tlpModosCentro.Dock = DockStyle.Fill;
            tlpModosCentro.Name = "tlpModosCentro";
            tlpModosCentro.RowCount = 1;
            tlpModosCentro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            flpModos.AutoSize = true;
            flpModos.BackColor = Color.FromArgb(234, 236, 239);
            flpModos.Controls.Add(btnModoCombinado);
            flpModos.Controls.Add(btnModoEspectro);
            flpModos.Controls.Add(btnModoOnda);
            flpModos.Controls.Add(btnModoFiguras);
            flpModos.Controls.Add(btnModoBezier);
            flpModos.Controls.Add(btnModoBSpline);
            flpModos.Controls.Add(btnModo3D);
            flpModos.Dock = DockStyle.Fill;
            flpModos.FlowDirection = FlowDirection.LeftToRight;
            flpModos.Margin = new Padding(0, 4, 0, 4);
            flpModos.Name = "flpModos";
            flpModos.Padding = new Padding(5, 3, 5, 3);
            flpModos.WrapContents = false;

            ConfigurarPildoraModo(btnModoCombinado, "btnModoCombinado", "Fusión", 70);
            ConfigurarPildoraModo(btnModoEspectro, "btnModoEspectro", "Espectro", 72);
            ConfigurarPildoraModo(btnModoOnda, "btnModoOnda", "Onda", 54);
            ConfigurarPildoraModo(btnModoFiguras, "btnModoFiguras", "Geometría", 76);
            ConfigurarPildoraModo(btnModoBezier, "btnModoBezier", "Bézier", 58);
            ConfigurarPildoraModo(btnModoBSpline, "btnModoBSpline", "B-Spline", 66);
            ConfigurarPildoraModo(btnModo3D, "btnModo3D", "3D", 42);

            // flpHeaderDer
            flpHeaderDer.AutoSize = true;
            flpHeaderDer.BackColor = Color.White;
            flpHeaderDer.Controls.Add(picBandasMini);
            flpHeaderDer.Controls.Add(lblNotaDominante);
            flpHeaderDer.Controls.Add(lblFps);
            flpHeaderDer.Controls.Add(btnCaptura);
            flpHeaderDer.Controls.Add(btnInfoMath);
            flpHeaderDer.Controls.Add(btnStudio);
            flpHeaderDer.Controls.Add(btnInmersivo);
            flpHeaderDer.Dock = DockStyle.Fill;
            flpHeaderDer.FlowDirection = FlowDirection.LeftToRight;
            flpHeaderDer.Name = "flpHeaderDer";
            flpHeaderDer.Padding = new Padding(0, 5, 0, 5);
            flpHeaderDer.WrapContents = false;

            picBandasMini.Margin = new Padding(0, 3, 4, 0);
            picBandasMini.Name = "picBandasMini";
            picBandasMini.Size = new Size(40, 22);
            picBandasMini.TabStop = false;

            lblNotaDominante.AutoSize = false;
            lblNotaDominante.Font = new Font("Consolas", 7.8F, FontStyle.Regular);
            lblNotaDominante.Margin = new Padding(0, 4, 4, 0);
            lblNotaDominante.Name = "lblNotaDominante";
            lblNotaDominante.Size = new Size(60, 20);
            lblNotaDominante.Text = "-- · -- Hz";
            lblNotaDominante.TextAlign = ContentAlignment.MiddleRight;

            lblFps.AutoSize = false;
            lblFps.Font = new Font("Consolas", 7.6F, FontStyle.Regular);
            lblFps.Margin = new Padding(0, 4, 4, 0);
            lblFps.Name = "lblFps";
            lblFps.Size = new Size(48, 20);
            lblFps.Text = "FPS: --";
            lblFps.TextAlign = ContentAlignment.MiddleRight;

            btnCaptura.BlnEstiloFantasma = true;
            btnCaptura.Margin = new Padding(0, 0, 2, 0);
            btnCaptura.Name = "btnCaptura";
            btnCaptura.ObjIcono = IconoRetro.Camara;
            btnCaptura.Size = new Size(28, 28);

            btnInfoMath.BlnEstiloFantasma = true;
            btnInfoMath.Margin = new Padding(0, 0, 2, 0);
            btnInfoMath.Name = "btnInfoMath";
            btnInfoMath.ObjIcono = IconoRetro.Info;
            btnInfoMath.Size = new Size(28, 28);

            btnStudio.BlnEstiloFantasma = true;
            btnStudio.Margin = new Padding(0, 0, 2, 0);
            btnStudio.Name = "btnStudio";
            btnStudio.ObjIcono = IconoRetro.Ajustes;
            btnStudio.Size = new Size(28, 28);

            btnInmersivo.BlnEstiloFantasma = true;
            btnInmersivo.Margin = new Padding(0);
            btnInmersivo.Name = "btnInmersivo";
            btnInmersivo.ObjIcono = IconoRetro.PantallaCompleta;
            btnInmersivo.Size = new Size(28, 28);

            pnlSepTop.BackColor = Color.White;
            pnlSepTop.Dock = DockStyle.Fill;
            pnlSepTop.Name = "pnlSepTop";

            // pnlCentroGaleria (Visualizador protagonista + panel lateral colapsable)
            pnlCentroGaleria.BackColor = Color.White;
            pnlCentroGaleria.Controls.Add(pnlUnidadCentral);
            pnlCentroGaleria.Controls.Add(pnlStudio);
            pnlCentroGaleria.Dock = DockStyle.Fill;
            pnlCentroGaleria.Name = "pnlCentroGaleria";

            pnlUnidadCentral.BackColor = Color.White;
            pnlUnidadCentral.Controls.Add(picVisualizador);
            pnlUnidadCentral.Dock = DockStyle.Fill;
            pnlUnidadCentral.Name = "pnlUnidadCentral";
            pnlUnidadCentral.Padding = new Padding(0, 4, 0, 4);

            picVisualizador.BackColor = Color.FromArgb(243, 244, 246);
            picVisualizador.Dock = DockStyle.Fill;
            picVisualizador.Name = "picVisualizador";
            picVisualizador.TabStop = false;

            // pnlStudio (colapsable a la derecha: Mi lista / Estudio)
            pnlStudio.BackColor = Color.White;
            pnlStudio.Controls.Add(pnlVistaEstudio);
            pnlStudio.Controls.Add(pnlVistaCola);
            pnlStudio.Controls.Add(tlpStudioTabs);
            pnlStudio.Dock = DockStyle.Right;
            pnlStudio.Name = "pnlStudio";
            pnlStudio.Padding = new Padding(14, 4, 0, 4);
            pnlStudio.Size = new Size(264, 520);
            pnlStudio.Visible = false;

            tlpStudioTabs.ColumnCount = 2;
            tlpStudioTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStudioTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStudioTabs.Controls.Add(btnTabEstudio, 0, 0);
            tlpStudioTabs.Controls.Add(btnTabCola, 1, 0);
            tlpStudioTabs.Dock = DockStyle.Top;
            tlpStudioTabs.Height = 34;
            tlpStudioTabs.Name = "tlpStudioTabs";
            tlpStudioTabs.RowCount = 1;
            tlpStudioTabs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnTabEstudio.BlnActivo = true;
            btnTabEstudio.Dock = DockStyle.Fill;
            btnTabEstudio.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnTabEstudio.Margin = new Padding(0, 0, 4, 4);
            btnTabEstudio.Name = "btnTabEstudio";
            btnTabEstudio.Text = "Estudio";

            btnTabCola.Dock = DockStyle.Fill;
            btnTabCola.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnTabCola.Margin = new Padding(4, 0, 0, 4);
            btnTabCola.Name = "btnTabCola";
            btnTabCola.Text = "Mi lista";

            pnlVistaCola.Controls.Add(lstCola);
            pnlVistaCola.Controls.Add(pnlColaBusqueda);
            pnlVistaCola.Controls.Add(flpColaAcciones);
            pnlVistaCola.Dock = DockStyle.Fill;
            pnlVistaCola.Name = "pnlVistaCola";
            pnlVistaCola.Visible = false;

            flpColaAcciones.Controls.Add(btnAgregarPistas);
            flpColaAcciones.Controls.Add(btnLimpiarCola);
            flpColaAcciones.Dock = DockStyle.Top;
            flpColaAcciones.Height = 36;
            flpColaAcciones.Name = "flpColaAcciones";
            flpColaAcciones.Padding = new Padding(0, 4, 0, 4);

            btnAgregarPistas.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            btnAgregarPistas.Margin = new Padding(0, 0, 6, 0);
            btnAgregarPistas.Name = "btnAgregarPistas";
            btnAgregarPistas.ObjIcono = IconoRetro.Agregar;
            btnAgregarPistas.Size = new Size(124, 28);
            btnAgregarPistas.Text = "Agregar";

            btnLimpiarCola.BlnEstiloFantasma = true;
            btnLimpiarCola.Font = new Font("Segoe UI", 8.0F, FontStyle.Regular);
            btnLimpiarCola.Margin = new Padding(0);
            btnLimpiarCola.Name = "btnLimpiarCola";
            btnLimpiarCola.Size = new Size(102, 28);
            btnLimpiarCola.Text = "Limpiar";

            pnlColaBusqueda.Controls.Add(buscadorCola);
            pnlColaBusqueda.Controls.Add(btnSoloFavoritos);
            pnlColaBusqueda.Dock = DockStyle.Top;
            pnlColaBusqueda.Height = 36;
            pnlColaBusqueda.Name = "pnlColaBusqueda";
            pnlColaBusqueda.Padding = new Padding(0, 3, 0, 3);

            buscadorCola.Dock = DockStyle.Fill;
            buscadorCola.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            buscadorCola.Margin = new Padding(0, 0, 6, 0);
            buscadorCola.Name = "buscadorCola";
            buscadorCola.PlaceholderText = "Buscar pista...";

            btnSoloFavoritos.BlnEstiloFantasma = true;
            btnSoloFavoritos.Dock = DockStyle.Right;
            btnSoloFavoritos.Margin = new Padding(6, 0, 0, 0);
            btnSoloFavoritos.Name = "btnSoloFavoritos";
            btnSoloFavoritos.ObjIcono = IconoRetro.Favorito;
            btnSoloFavoritos.Size = new Size(30, 30);

            lstCola.BorderStyle = BorderStyle.None;
            lstCola.ContextMenuStrip = cmsCola;
            lstCola.Dock = DockStyle.Fill;
            lstCola.DrawMode = DrawMode.OwnerDrawFixed;
            lstCola.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular);
            lstCola.ItemHeight = 32;
            lstCola.Name = "lstCola";

            mniReproducirCola.Name = "mniReproducirCola";
            mniReproducirCola.Text = "Reproducir ahora";
            mniFavoritoCola.Name = "mniFavoritoCola";
            mniFavoritoCola.Text = "Alternar favorito (♥)";
            mniQuitarCola.Name = "mniQuitarCola";
            mniQuitarCola.Text = "Quitar de la lista";
            cmsCola.Items.AddRange(new ToolStripItem[] { mniReproducirCola, mniFavoritoCola, new ToolStripSeparator(), mniQuitarCola });
            cmsCola.Name = "cmsCola";

            pnlVistaEstudio.AutoScroll = true;
            pnlVistaEstudio.Controls.Add(btnRestablecerEstudio);
            pnlVistaEstudio.Controls.Add(chkMovimientoReducido);
            pnlVistaEstudio.Controls.Add(chkEstelaLuminosa);
            pnlVistaEstudio.Controls.Add(chkPoligonoControl);
            pnlVistaEstudio.Controls.Add(chkCuadriculaTecnica);
            pnlVistaEstudio.Controls.Add(chkEspectroEspejo);
            pnlVistaEstudio.Controls.Add(cmbFigura3D);
            pnlVistaEstudio.Controls.Add(lblFigura3D);
            pnlVistaEstudio.Controls.Add(cmbBarras);
            pnlVistaEstudio.Controls.Add(lblBarras);
            pnlVistaEstudio.Controls.Add(lblSecGeometria);
            pnlVistaEstudio.Controls.Add(trkSuavizado);
            pnlVistaEstudio.Controls.Add(lblSuavizado);
            pnlVistaEstudio.Controls.Add(trkPerspectiva);
            pnlVistaEstudio.Controls.Add(lblPerspectiva);
            pnlVistaEstudio.Controls.Add(trkVelocidad);
            pnlVistaEstudio.Controls.Add(lblVelocidad);
            pnlVistaEstudio.Controls.Add(trkEscala);
            pnlVistaEstudio.Controls.Add(lblEscala);
            pnlVistaEstudio.Controls.Add(trkSensibilidad);
            pnlVistaEstudio.Controls.Add(lblSensibilidad);
            pnlVistaEstudio.Controls.Add(lblSecDinamica);
            pnlVistaEstudio.Controls.Add(btnColorSecundario);
            pnlVistaEstudio.Controls.Add(btnColorPrimario);
            pnlVistaEstudio.Controls.Add(cmbTemas);
            pnlVistaEstudio.Controls.Add(lblTema);
            pnlVistaEstudio.Controls.Add(lblSecColor);
            pnlVistaEstudio.Controls.Add(btnPresetNeon);
            pnlVistaEstudio.Controls.Add(btnPresetTecnico);
            pnlVistaEstudio.Controls.Add(btnPresetBassClub);
            pnlVistaEstudio.Controls.Add(btnPresetEditorial);
            pnlVistaEstudio.Controls.Add(lblSecPresets);
            pnlVistaEstudio.Dock = DockStyle.Fill;
            pnlVistaEstudio.Name = "pnlVistaEstudio";

            lblSecPresets.Font = new Font("Segoe UI", 7.4F, FontStyle.Bold);
            lblSecPresets.Location = new Point(4, 6);
            lblSecPresets.Name = "lblSecPresets";
            lblSecPresets.Size = new Size(220, 16);
            lblSecPresets.Text = "PRESETS RÁPIDOS";

            btnPresetEditorial.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            btnPresetEditorial.Location = new Point(4, 26);
            btnPresetEditorial.Name = "btnPresetEditorial";
            btnPresetEditorial.Size = new Size(106, 26);
            btnPresetEditorial.Text = "Editorial";

            btnPresetBassClub.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            btnPresetBassClub.Location = new Point(118, 26);
            btnPresetBassClub.Name = "btnPresetBassClub";
            btnPresetBassClub.Size = new Size(106, 26);
            btnPresetBassClub.Text = "Bass Club";

            btnPresetTecnico.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            btnPresetTecnico.Location = new Point(4, 56);
            btnPresetTecnico.Name = "btnPresetTecnico";
            btnPresetTecnico.Size = new Size(106, 26);
            btnPresetTecnico.Text = "Técnico";

            btnPresetNeon.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            btnPresetNeon.Location = new Point(118, 56);
            btnPresetNeon.Name = "btnPresetNeon";
            btnPresetNeon.Size = new Size(106, 26);
            btnPresetNeon.Text = "Noche Neón";

            lblSecColor.Font = new Font("Segoe UI", 7.4F, FontStyle.Bold);
            lblSecColor.Location = new Point(4, 94);
            lblSecColor.Name = "lblSecColor";
            lblSecColor.Size = new Size(220, 16);
            lblSecColor.Text = "COLOR";

            lblTema.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblTema.Location = new Point(4, 112);
            lblTema.Name = "lblTema";
            lblTema.Size = new Size(220, 18);
            lblTema.Text = "Paleta";

            cmbTemas.DrawMode = DrawMode.OwnerDrawFixed;
            cmbTemas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemas.FlatStyle = FlatStyle.Flat;
            cmbTemas.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            cmbTemas.ItemHeight = 20;
            cmbTemas.Location = new Point(4, 132);
            cmbTemas.Name = "cmbTemas";
            cmbTemas.Size = new Size(220, 26);

            btnColorPrimario.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnColorPrimario.Location = new Point(4, 164);
            btnColorPrimario.Name = "btnColorPrimario";
            btnColorPrimario.Size = new Size(106, 28);
            btnColorPrimario.Text = "Primario";

            btnColorSecundario.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnColorSecundario.Location = new Point(118, 164);
            btnColorSecundario.Name = "btnColorSecundario";
            btnColorSecundario.Size = new Size(106, 28);
            btnColorSecundario.Text = "Secundario";

            lblSecDinamica.Font = new Font("Segoe UI", 7.4F, FontStyle.Bold);
            lblSecDinamica.Location = new Point(4, 202);
            lblSecDinamica.Name = "lblSecDinamica";
            lblSecDinamica.Size = new Size(220, 16);
            lblSecDinamica.Text = "DINÁMICA";

            lblSensibilidad.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblSensibilidad.Location = new Point(4, 222);
            lblSensibilidad.Name = "lblSensibilidad";
            lblSensibilidad.Size = new Size(220, 18);
            lblSensibilidad.Text = "Sensibilidad: 125%";

            trkSensibilidad.Location = new Point(4, 240);
            trkSensibilidad.Maximum = 250;
            trkSensibilidad.Minimum = 50;
            trkSensibilidad.Name = "trkSensibilidad";
            trkSensibilidad.Size = new Size(220, 22);
            trkSensibilidad.Value = 125;

            lblEscala.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblEscala.Location = new Point(4, 266);
            lblEscala.Name = "lblEscala";
            lblEscala.Size = new Size(220, 18);
            lblEscala.Text = "Escala figuras: 100%";

            trkEscala.Location = new Point(4, 284);
            trkEscala.Maximum = 160;
            trkEscala.Minimum = 60;
            trkEscala.Name = "trkEscala";
            trkEscala.Size = new Size(220, 22);
            trkEscala.Value = 100;

            lblVelocidad.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblVelocidad.Location = new Point(4, 310);
            lblVelocidad.Name = "lblVelocidad";
            lblVelocidad.Size = new Size(220, 18);
            lblVelocidad.Text = "Velocidad: 100%";

            trkVelocidad.Location = new Point(4, 328);
            trkVelocidad.Maximum = 250;
            trkVelocidad.Minimum = 20;
            trkVelocidad.Name = "trkVelocidad";
            trkVelocidad.Size = new Size(220, 22);
            trkVelocidad.Value = 100;

            lblPerspectiva.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblPerspectiva.Location = new Point(4, 354);
            lblPerspectiva.Name = "lblPerspectiva";
            lblPerspectiva.Size = new Size(220, 18);
            lblPerspectiva.Text = "Perspectiva 3D: 120%";

            trkPerspectiva.Location = new Point(4, 372);
            trkPerspectiva.Maximum = 220;
            trkPerspectiva.Minimum = 60;
            trkPerspectiva.Name = "trkPerspectiva";
            trkPerspectiva.Size = new Size(220, 22);
            trkPerspectiva.Value = 120;

            lblSuavizado.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblSuavizado.Location = new Point(4, 398);
            lblSuavizado.Name = "lblSuavizado";
            lblSuavizado.Size = new Size(220, 18);
            lblSuavizado.Text = "Fluidez: 55%";

            trkSuavizado.Location = new Point(4, 416);
            trkSuavizado.Maximum = 95;
            trkSuavizado.Minimum = 15;
            trkSuavizado.Name = "trkSuavizado";
            trkSuavizado.Size = new Size(220, 22);
            trkSuavizado.Value = 55;

            lblSecGeometria.Font = new Font("Segoe UI", 7.4F, FontStyle.Bold);
            lblSecGeometria.Location = new Point(4, 448);
            lblSecGeometria.Name = "lblSecGeometria";
            lblSecGeometria.Size = new Size(220, 16);
            lblSecGeometria.Text = "GEOMETRÍA Y LIENZO";

            lblBarras.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblBarras.Location = new Point(4, 470);
            lblBarras.Name = "lblBarras";
            lblBarras.Size = new Size(106, 20);
            lblBarras.Text = "Barras FFT";

            cmbBarras.DrawMode = DrawMode.OwnerDrawFixed;
            cmbBarras.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBarras.FlatStyle = FlatStyle.Flat;
            cmbBarras.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            cmbBarras.ItemHeight = 20;
            cmbBarras.Location = new Point(118, 468);
            cmbBarras.Name = "cmbBarras";
            cmbBarras.Size = new Size(106, 26);

            lblFigura3D.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblFigura3D.Location = new Point(4, 502);
            lblFigura3D.Name = "lblFigura3D";
            lblFigura3D.Size = new Size(106, 20);
            lblFigura3D.Text = "Figura 3D";

            cmbFigura3D.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFigura3D.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFigura3D.FlatStyle = FlatStyle.Flat;
            cmbFigura3D.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            cmbFigura3D.ItemHeight = 20;
            cmbFigura3D.Location = new Point(118, 500);
            cmbFigura3D.Name = "cmbFigura3D";
            cmbFigura3D.Size = new Size(106, 26);

            chkEspectroEspejo.Checked = true;
            chkEspectroEspejo.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular);
            chkEspectroEspejo.Location = new Point(4, 534);
            chkEspectroEspejo.Name = "chkEspectroEspejo";
            chkEspectroEspejo.Size = new Size(220, 26);
            chkEspectroEspejo.Text = "Espectro simétrico";

            chkCuadriculaTecnica.Checked = true;
            chkCuadriculaTecnica.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular);
            chkCuadriculaTecnica.Location = new Point(4, 562);
            chkCuadriculaTecnica.Name = "chkCuadriculaTecnica";
            chkCuadriculaTecnica.Size = new Size(220, 26);
            chkCuadriculaTecnica.Text = "Cuadrícula técnica";

            chkPoligonoControl.Checked = true;
            chkPoligonoControl.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular);
            chkPoligonoControl.Location = new Point(4, 590);
            chkPoligonoControl.Name = "chkPoligonoControl";
            chkPoligonoControl.Size = new Size(220, 26);
            chkPoligonoControl.Text = "Nodos y polígono control";

            chkEstelaLuminosa.Checked = false;
            chkEstelaLuminosa.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular);
            chkEstelaLuminosa.Location = new Point(4, 618);
            chkEstelaLuminosa.Name = "chkEstelaLuminosa";
            chkEstelaLuminosa.Size = new Size(220, 26);
            chkEstelaLuminosa.Text = "Estela luminosa (Trail)";

            chkMovimientoReducido.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular);
            chkMovimientoReducido.Location = new Point(4, 646);
            chkMovimientoReducido.Name = "chkMovimientoReducido";
            chkMovimientoReducido.Size = new Size(220, 26);
            chkMovimientoReducido.Text = "Movimiento reducido";

            btnRestablecerEstudio.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            btnRestablecerEstudio.Location = new Point(4, 680);
            btnRestablecerEstudio.Name = "btnRestablecerEstudio";
            btnRestablecerEstudio.Size = new Size(220, 30);
            btnRestablecerEstudio.Text = "Restablecer ajustes";

            pnlSepBot.BackColor = Color.White;
            pnlSepBot.Dock = DockStyle.Fill;
            pnlSepBot.Name = "pnlSepBot";

            // tlpDockInferior
            tlpDockInferior.AutoSize = true;
            tlpDockInferior.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpDockInferior.BackColor = Color.White;
            tlpDockInferior.ColumnCount = 3;
            tlpDockInferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpDockInferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpDockInferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpDockInferior.Controls.Add(tlpIzqConVinilo, 0, 0);
            tlpDockInferior.Controls.Add(tlpCentroDock, 1, 0);
            tlpDockInferior.Controls.Add(tlpDerDock, 2, 0);
            tlpDockInferior.Dock = DockStyle.Fill;
            tlpDockInferior.Name = "tlpDockInferior";
            tlpDockInferior.RowCount = 1;
            tlpDockInferior.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Izquierda: Carátula + vinilo giratorio + Título + Artista/Álbum + Estado
            tlpIzqConVinilo.BackColor = Color.White;
            tlpIzqConVinilo.ColumnCount = 2;
            tlpIzqConVinilo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            tlpIzqConVinilo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpIzqConVinilo.Controls.Add(picVinilo, 0, 0);
            tlpIzqConVinilo.Controls.Add(tlpInfoIzq, 1, 0);
            tlpIzqConVinilo.Dock = DockStyle.Fill;
            tlpIzqConVinilo.Name = "tlpIzqConVinilo";
            tlpIzqConVinilo.RowCount = 1;
            tlpIzqConVinilo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            picVinilo.Anchor = AnchorStyles.Left;
            picVinilo.Cursor = Cursors.Hand;
            picVinilo.Margin = new Padding(0, 4, 8, 4);
            picVinilo.Name = "picVinilo";
            picVinilo.Size = new Size(74, 52);
            picVinilo.TabStop = false;

            tlpInfoIzq.BackColor = Color.White;
            tlpInfoIzq.ColumnCount = 1;
            tlpInfoIzq.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInfoIzq.Controls.Add(lblPista, 0, 0);
            tlpInfoIzq.Controls.Add(lblArtista, 0, 1);
            tlpInfoIzq.Controls.Add(tlpEstadoContextual, 0, 2);
            tlpInfoIzq.Dock = DockStyle.Fill;
            tlpInfoIzq.Name = "tlpInfoIzq";
            tlpInfoIzq.RowCount = 3;
            tlpInfoIzq.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tlpInfoIzq.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            tlpInfoIzq.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));

            lblPista.AutoEllipsis = true;
            lblPista.Dock = DockStyle.Fill;
            lblPista.Font = new Font("Segoe UI", 10.0F, FontStyle.Bold);
            lblPista.Name = "lblPista";
            lblPista.Text = "Carga tu música";
            lblPista.TextAlign = ContentAlignment.BottomLeft;

            lblArtista.AutoEllipsis = true;
            lblArtista.Dock = DockStyle.Fill;
            lblArtista.Font = new Font("Segoe UI", 8.3F, FontStyle.Regular);
            lblArtista.Name = "lblArtista";
            lblArtista.Text = "Sin artista · MP3 / WAV";
            lblArtista.TextAlign = ContentAlignment.MiddleLeft;

            tlpEstadoContextual.BackColor = Color.White;
            tlpEstadoContextual.ColumnCount = 2;
            tlpEstadoContextual.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpEstadoContextual.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEstadoContextual.Controls.Add(lblEstado, 0, 0);
            tlpEstadoContextual.Controls.Add(lblMensajeContextual, 1, 0);
            tlpEstadoContextual.Dock = DockStyle.Fill;
            tlpEstadoContextual.Name = "tlpEstadoContextual";
            tlpEstadoContextual.RowCount = 1;
            tlpEstadoContextual.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblEstado.AutoSize = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblEstado.Margin = new Padding(0, 0, 8, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Sin archivo";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;

            lblMensajeContextual.AutoEllipsis = true;
            lblMensajeContextual.Dock = DockStyle.Fill;
            lblMensajeContextual.Font = new Font("Segoe UI", 8.0F, FontStyle.Regular);
            lblMensajeContextual.Name = "lblMensajeContextual";
            lblMensajeContextual.Text = "· Pulsa + o arrastra MP3/WAV";
            lblMensajeContextual.TextAlign = ContentAlignment.MiddleLeft;

            // Centro: Transporte + Progreso
            tlpCentroDock.AutoSize = true;
            tlpCentroDock.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCentroDock.BackColor = Color.White;
            tlpCentroDock.ColumnCount = 1;
            tlpCentroDock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCentroDock.Controls.Add(tlpTransporte, 0, 0);
            tlpCentroDock.Controls.Add(tlpProgreso, 0, 1);
            tlpCentroDock.Dock = DockStyle.Fill;
            tlpCentroDock.Name = "tlpCentroDock";
            tlpCentroDock.RowCount = 2;
            tlpCentroDock.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCentroDock.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

            tlpTransporte.AutoSize = true;
            tlpTransporte.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTransporte.BackColor = Color.White;
            tlpTransporte.ColumnCount = 3;
            tlpTransporte.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTransporte.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTransporte.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTransporte.Controls.Add(flpMultimedia, 1, 0);
            tlpTransporte.Dock = DockStyle.Fill;
            tlpTransporte.Name = "tlpTransporte";
            tlpTransporte.RowCount = 1;
            tlpTransporte.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            flpMultimedia.AutoSize = true;
            flpMultimedia.BackColor = Color.White;
            flpMultimedia.Controls.Add(btnRepetir);
            flpMultimedia.Controls.Add(btnAnterior);
            flpMultimedia.Controls.Add(btnDetener);
            flpMultimedia.Controls.Add(btnReproducir);
            flpMultimedia.Controls.Add(btnPausar);
            flpMultimedia.Controls.Add(btnSiguiente);
            flpMultimedia.Controls.Add(btnAleatorio);
            flpMultimedia.Dock = DockStyle.Fill;
            flpMultimedia.FlowDirection = FlowDirection.LeftToRight;
            flpMultimedia.Name = "flpMultimedia";
            flpMultimedia.WrapContents = false;

            btnRepetir.BlnEstiloFantasma = true;
            btnRepetir.Margin = new Padding(0, 8, 6, 4);
            btnRepetir.Name = "btnRepetir";
            btnRepetir.ObjIcono = IconoRetro.Repetir;
            btnRepetir.Size = new Size(28, 28);

            btnAnterior.BlnEstiloFantasma = true;
            btnAnterior.Enabled = false;
            btnAnterior.Margin = new Padding(0, 7, 6, 4);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.ObjIcono = IconoRetro.Anterior;
            btnAnterior.Size = new Size(30, 30);

            btnDetener.BlnEstiloFantasma = true;
            btnDetener.Enabled = false;
            btnDetener.Margin = new Padding(0, 7, 6, 4);
            btnDetener.Name = "btnDetener";
            btnDetener.ObjIcono = IconoRetro.Detener;
            btnDetener.Size = new Size(30, 30);
            btnDetener.TabIndex = 4;

            btnReproducir.BlnEsPrimario = true;
            btnReproducir.Enabled = false;
            btnReproducir.Margin = new Padding(0, 2, 6, 4);
            btnReproducir.Name = "btnReproducir";
            btnReproducir.ObjIcono = IconoRetro.Reproducir;
            btnReproducir.Size = new Size(40, 40);
            btnReproducir.TabIndex = 2;

            btnPausar.BlnEstiloFantasma = true;
            btnPausar.Enabled = false;
            btnPausar.Margin = new Padding(0, 7, 6, 4);
            btnPausar.Name = "btnPausar";
            btnPausar.ObjIcono = IconoRetro.Pausar;
            btnPausar.Size = new Size(30, 30);
            btnPausar.TabIndex = 3;

            btnSiguiente.BlnEstiloFantasma = true;
            btnSiguiente.Enabled = false;
            btnSiguiente.Margin = new Padding(0, 7, 6, 4);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.ObjIcono = IconoRetro.Siguiente;
            btnSiguiente.Size = new Size(30, 30);

            btnAleatorio.BlnEstiloFantasma = true;
            btnAleatorio.Margin = new Padding(0, 8, 0, 4);
            btnAleatorio.Name = "btnAleatorio";
            btnAleatorio.ObjIcono = IconoRetro.Aleatorio;
            btnAleatorio.Size = new Size(28, 28);

            tlpProgreso.BackColor = Color.White;
            tlpProgreso.ColumnCount = 3;
            tlpProgreso.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            tlpProgreso.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpProgreso.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            tlpProgreso.Controls.Add(lblTiempoActual, 0, 0);
            tlpProgreso.Controls.Add(trkProgreso, 1, 0);
            tlpProgreso.Controls.Add(lblTiempoTotal, 2, 0);
            tlpProgreso.Dock = DockStyle.Fill;
            tlpProgreso.Name = "tlpProgreso";
            tlpProgreso.RowCount = 1;
            tlpProgreso.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTiempoActual.Dock = DockStyle.Fill;
            lblTiempoActual.Font = new Font("Consolas", 8.2F, FontStyle.Regular);
            lblTiempoActual.Name = "lblTiempoActual";
            lblTiempoActual.Text = "00:00";
            lblTiempoActual.TextAlign = ContentAlignment.MiddleLeft;

            trkProgreso.AutoSize = false;
            trkProgreso.Dock = DockStyle.Fill;
            trkProgreso.Enabled = false;
            trkProgreso.Margin = new Padding(4, 1, 4, 1);
            trkProgreso.Maximum = 1000;
            trkProgreso.Name = "trkProgreso";
            trkProgreso.TabIndex = 0;

            lblTiempoTotal.Dock = DockStyle.Fill;
            lblTiempoTotal.Font = new Font("Consolas", 8.2F, FontStyle.Regular);
            lblTiempoTotal.Name = "lblTiempoTotal";
            lblTiempoTotal.Text = "00:00";
            lblTiempoTotal.TextAlign = ContentAlignment.MiddleRight;

            // Derecha: Volumen + Abrir (+)
            tlpDerDock.BackColor = Color.White;
            tlpDerDock.ColumnCount = 2;
            tlpDerDock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDerDock.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpDerDock.Controls.Add(flpDerDock, 1, 0);
            tlpDerDock.Dock = DockStyle.Fill;
            tlpDerDock.Name = "tlpDerDock";
            tlpDerDock.RowCount = 1;
            tlpDerDock.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            flpDerDock.AutoSize = true;
            flpDerDock.BackColor = Color.White;
            flpDerDock.Controls.Add(btnFavorito);
            flpDerDock.Controls.Add(btnSilencio);
            flpDerDock.Controls.Add(trkVolumen);
            flpDerDock.Controls.Add(lblVolumen);
            flpDerDock.Controls.Add(btnAbrir);
            flpDerDock.Dock = DockStyle.Fill;
            flpDerDock.FlowDirection = FlowDirection.LeftToRight;
            flpDerDock.Name = "flpDerDock";
            flpDerDock.Padding = new Padding(0, 14, 0, 4);
            flpDerDock.WrapContents = false;

            btnFavorito.BlnEstiloFantasma = true;
            btnFavorito.Margin = new Padding(0, 1, 2, 0);
            btnFavorito.Name = "btnFavorito";
            btnFavorito.ObjIcono = IconoRetro.Favorito;
            btnFavorito.Size = new Size(28, 28);

            btnSilencio.BlnEstiloFantasma = true;
            btnSilencio.Margin = new Padding(0, 1, 2, 0);
            btnSilencio.Name = "btnSilencio";
            btnSilencio.ObjIcono = IconoRetro.Silencio;
            btnSilencio.Size = new Size(28, 28);
            btnSilencio.TabIndex = 5;

            trkVolumen.AutoSize = false;
            trkVolumen.Margin = new Padding(0, 3, 4, 0);
            trkVolumen.Maximum = 100;
            trkVolumen.Name = "trkVolumen";
            trkVolumen.Size = new Size(74, 24);
            trkVolumen.TabIndex = 6;
            trkVolumen.Value = 75;

            lblVolumen.AutoSize = false;
            lblVolumen.Font = new Font("Consolas", 8.2F, FontStyle.Regular);
            lblVolumen.Margin = new Padding(0, 5, 8, 0);
            lblVolumen.Name = "lblVolumen";
            lblVolumen.Size = new Size(36, 20);
            lblVolumen.Text = "75%";
            lblVolumen.TextAlign = ContentAlignment.MiddleLeft;

            btnAbrir.BlnEstiloFantasma = true;
            btnAbrir.Margin = new Padding(0);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.ObjIcono = IconoRetro.Agregar;
            btnAbrir.Size = new Size(30, 30);
            btnAbrir.TabIndex = 1;

            tmrAnimacion.Interval = 16;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(242, 242, 240);
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlTarjetaPrincipal);
            KeyPreview = true;
            MinimumSize = new Size(960, 640);
            Name = "FrmPrincipal";
            Padding = new Padding(18, 14, 18, 14);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AudioVision — Reproductor Musical y Visualizador";

            ((System.ComponentModel.ISupportInitialize)picVisualizador).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBandasMini).EndInit();
            ((System.ComponentModel.ISupportInitialize)picVinilo).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSensibilidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkEscala).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVelocidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkPerspectiva).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSuavizado).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkProgreso).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVolumen).EndInit();
            flpModos.ResumeLayout(false);
            tlpModosCentro.ResumeLayout(false);
            tlpModosCentro.PerformLayout();
            flpHeaderDer.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            pnlUnidadCentral.ResumeLayout(false);
            tlpStudioTabs.ResumeLayout(false);
            flpColaAcciones.ResumeLayout(false);
            pnlVistaCola.ResumeLayout(false);
            pnlVistaEstudio.ResumeLayout(false);
            pnlStudio.ResumeLayout(false);
            pnlCentroGaleria.ResumeLayout(false);
            tlpEstadoContextual.ResumeLayout(false);
            tlpEstadoContextual.PerformLayout();
            tlpInfoIzq.ResumeLayout(false);
            tlpIzqConVinilo.ResumeLayout(false);
            flpMultimedia.ResumeLayout(false);
            tlpTransporte.ResumeLayout(false);
            tlpTransporte.PerformLayout();
            tlpProgreso.ResumeLayout(false);
            tlpCentroDock.ResumeLayout(false);
            flpDerDock.ResumeLayout(false);
            tlpDerDock.ResumeLayout(false);
            tlpDerDock.PerformLayout();
            tlpDockInferior.ResumeLayout(false);
            tlpTarjeta.ResumeLayout(false);
            pnlTarjetaPrincipal.ResumeLayout(false);
            ResumeLayout(true);
            PerformLayout();
        }

        private static void ConfigurarPildoraModo(BotonRetro btnModo, string strNombre, string strTexto, int intAncho)
        {
            btnModo.BlnEstiloFantasma = true;
            btnModo.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            btnModo.Margin = new Padding(2, 2, 2, 2);
            btnModo.Name = strNombre;
            btnModo.Size = new Size(intAncho, 28);
            btnModo.Text = strTexto;
        }
    }
}
