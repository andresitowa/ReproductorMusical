namespace AudioVision.Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlEncabezado = null!;
        private TableLayoutPanel tlpEncabezado = null!;
        private Label lblTituloApp = null!;
        private Label lblPista = null!;
        private FlowLayoutPanel flpTiempoLcd = null!;
        private Label lblTiempoActual = null!;
        private Label lblSeparadorTiempo = null!;
        private Label lblTiempoTotal = null!;
        private Panel pnlEspacioNota = null!;
        private Label lblNotaDominante = null!;
        private Label lblFps = null!;
        private Panel pnlContenedor = null!;
        private TableLayoutPanel tlpEquipoSonido = null!;
        private Panel pnlParlanteIzquierdo = null!;
        private Label lblParlanteIzquierdo = null!;
        private PictureBox picMedidorGraves = null!;
        private Label lblNivelGraves = null!;
        private Panel pnlUnidadCentral = null!;
        private PictureBox picVisualizador = null!;
        private Panel pnlParlanteDerecho = null!;
        private TableLayoutPanel tlpMedidoresDerecho = null!;
        private Panel pnlMedidorMedios = null!;
        private Label lblTituloMedios = null!;
        private PictureBox picMedidorMedios = null!;
        private Label lblNivelMedios = null!;
        private Panel pnlMedidorAgudos = null!;
        private Label lblTituloAgudos = null!;
        private PictureBox picMedidorAgudos = null!;
        private Label lblNivelAgudos = null!;
        private Panel pnlBarraInferior = null!;
        private TableLayoutPanel tlpControles = null!;
        private DeslizadorRetro trkProgreso = null!;
        private FlowLayoutPanel flpMultimedia = null!;
        private FlowLayoutPanel flpSelectores = null!;
        private Label lblEfecto = null!;
        private ComboBox cmbEfectos = null!;
        private Label lblTema = null!;
        private ComboBox cmbTemas = null!;
        private CheckBox chkMovimientoReducido = null!;
        private BotonRetro btnAbrir = null!;
        private BotonRetro btnReproducir = null!;
        private BotonRetro btnPausar = null!;
        private BotonRetro btnDetener = null!;
        private BotonRetro btnSilencio = null!;
        private DeslizadorRetro trkVolumen = null!;
        private Label lblVolumen = null!;
        private TableLayoutPanel tlpEstadoContextual = null!;
        private Label lblEstado = null!;
        private Label lblMensajeContextual = null!;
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
            pnlEncabezado = new Panel();
            tlpEncabezado = new TableLayoutPanel();
            lblTituloApp = new Label();
            lblPista = new Label();
            flpTiempoLcd = new FlowLayoutPanel();
            lblTiempoActual = new Label();
            lblSeparadorTiempo = new Label();
            lblTiempoTotal = new Label();
            pnlEspacioNota = new Panel();
            lblNotaDominante = new Label();
            lblFps = new Label();
            pnlContenedor = new Panel();
            tlpEquipoSonido = new TableLayoutPanel();
            pnlParlanteIzquierdo = new Panel();
            lblParlanteIzquierdo = new Label();
            picMedidorGraves = new PictureBox();
            lblNivelGraves = new Label();
            pnlUnidadCentral = new Panel();
            picVisualizador = new PictureBox();
            pnlParlanteDerecho = new Panel();
            tlpMedidoresDerecho = new TableLayoutPanel();
            pnlMedidorMedios = new Panel();
            lblTituloMedios = new Label();
            picMedidorMedios = new PictureBox();
            lblNivelMedios = new Label();
            pnlMedidorAgudos = new Panel();
            lblTituloAgudos = new Label();
            picMedidorAgudos = new PictureBox();
            lblNivelAgudos = new Label();
            pnlBarraInferior = new Panel();
            tlpControles = new TableLayoutPanel();
            trkProgreso = new DeslizadorRetro();
            flpMultimedia = new FlowLayoutPanel();
            flpSelectores = new FlowLayoutPanel();
            lblEfecto = new Label();
            cmbEfectos = new ComboBox();
            lblTema = new Label();
            cmbTemas = new ComboBox();
            chkMovimientoReducido = new CheckBox();
            btnAbrir = new BotonRetro();
            btnReproducir = new BotonRetro();
            btnPausar = new BotonRetro();
            btnDetener = new BotonRetro();
            btnSilencio = new BotonRetro();
            trkVolumen = new DeslizadorRetro();
            lblVolumen = new Label();
            tlpEstadoContextual = new TableLayoutPanel();
            lblEstado = new Label();
            lblMensajeContextual = new Label();
            tmrAnimacion = new System.Windows.Forms.Timer(components);
            tipAyuda = new ToolTip(components);

            pnlEncabezado.SuspendLayout();
            tlpEncabezado.SuspendLayout();
            flpTiempoLcd.SuspendLayout();
            pnlEspacioNota.SuspendLayout();
            pnlContenedor.SuspendLayout();
            tlpEquipoSonido.SuspendLayout();
            pnlParlanteIzquierdo.SuspendLayout();
            pnlUnidadCentral.SuspendLayout();
            pnlParlanteDerecho.SuspendLayout();
            tlpMedidoresDerecho.SuspendLayout();
            pnlMedidorMedios.SuspendLayout();
            pnlMedidorAgudos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMedidorGraves).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picVisualizador).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMedidorMedios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMedidorAgudos).BeginInit();
            pnlBarraInferior.SuspendLayout();
            tlpControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkProgreso).BeginInit();
            flpMultimedia.SuspendLayout();
            flpSelectores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkVolumen).BeginInit();
            tlpEstadoContextual.SuspendLayout();
            SuspendLayout();

            // pnlEncabezado (pantalla LCD retro)
            pnlEncabezado.BackColor = Color.FromArgb(14, 16, 24);
            pnlEncabezado.Controls.Add(tlpEncabezado);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Padding = new Padding(18, 10, 18, 10);
            pnlEncabezado.Size = new Size(1280, 54);
            pnlEncabezado.TabIndex = 0;

            // tlpEncabezado
            tlpEncabezado.BackColor = Color.Transparent;
            tlpEncabezado.ColumnCount = 5;
            tlpEncabezado.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpEncabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEncabezado.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpEncabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            tlpEncabezado.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpEncabezado.Controls.Add(lblTituloApp, 0, 0);
            tlpEncabezado.Controls.Add(lblPista, 1, 0);
            tlpEncabezado.Controls.Add(flpTiempoLcd, 2, 0);
            tlpEncabezado.Controls.Add(pnlEspacioNota, 3, 0);
            tlpEncabezado.Controls.Add(lblFps, 4, 0);
            tlpEncabezado.Dock = DockStyle.Fill;
            tlpEncabezado.Name = "tlpEncabezado";
            tlpEncabezado.RowCount = 1;
            tlpEncabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // lblTituloApp
            lblTituloApp.AutoSize = true;
            lblTituloApp.Dock = DockStyle.Fill;
            lblTituloApp.Font = new Font("Consolas", 12F, FontStyle.Bold);
            lblTituloApp.ForeColor = Color.FromArgb(56, 224, 255);
            lblTituloApp.Margin = new Padding(4, 0, 16, 0);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.TabIndex = 0;
            lblTituloApp.Text = "AUDIOVISION";
            lblTituloApp.TextAlign = ContentAlignment.MiddleLeft;

            // lblPista
            lblPista.AutoEllipsis = true;
            lblPista.Dock = DockStyle.Fill;
            lblPista.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            lblPista.ForeColor = Color.FromArgb(235, 240, 250);
            lblPista.Name = "lblPista";
            lblPista.TabIndex = 1;
            lblPista.Text = "Pista: Ninguna cargada (arrastra un archivo MP3 o WAV)";
            lblPista.TextAlign = ContentAlignment.MiddleCenter;

            // flpTiempoLcd
            flpTiempoLcd.AutoSize = true;
            flpTiempoLcd.BackColor = Color.Transparent;
            flpTiempoLcd.Controls.Add(lblTiempoActual);
            flpTiempoLcd.Controls.Add(lblSeparadorTiempo);
            flpTiempoLcd.Controls.Add(lblTiempoTotal);
            flpTiempoLcd.Dock = DockStyle.Fill;
            flpTiempoLcd.FlowDirection = FlowDirection.LeftToRight;
            flpTiempoLcd.Margin = new Padding(8, 0, 8, 0);
            flpTiempoLcd.Name = "flpTiempoLcd";
            flpTiempoLcd.Padding = new Padding(0, 6, 0, 0);
            flpTiempoLcd.WrapContents = false;

            // lblTiempoActual
            lblTiempoActual.AutoSize = true;
            lblTiempoActual.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            lblTiempoActual.ForeColor = Color.FromArgb(230, 236, 248);
            lblTiempoActual.Margin = new Padding(0);
            lblTiempoActual.Name = "lblTiempoActual";
            lblTiempoActual.Text = "00:00";

            // lblSeparadorTiempo
            lblSeparadorTiempo.AutoSize = true;
            lblSeparadorTiempo.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            lblSeparadorTiempo.ForeColor = Color.FromArgb(140, 158, 185);
            lblSeparadorTiempo.Margin = new Padding(3, 0, 3, 0);
            lblSeparadorTiempo.Name = "lblSeparadorTiempo";
            lblSeparadorTiempo.Text = "/";

            // lblTiempoTotal
            lblTiempoTotal.AutoSize = true;
            lblTiempoTotal.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            lblTiempoTotal.ForeColor = Color.FromArgb(180, 195, 215);
            lblTiempoTotal.Margin = new Padding(0);
            lblTiempoTotal.Name = "lblTiempoTotal";
            lblTiempoTotal.Text = "00:00";

            // pnlEspacioNota (nota dominante y frecuencia en pantalla LCD)
            pnlEspacioNota.BackColor = Color.Transparent;
            pnlEspacioNota.Controls.Add(lblNotaDominante);
            pnlEspacioNota.Dock = DockStyle.Fill;
            pnlEspacioNota.Margin = new Padding(4, 0, 4, 0);
            pnlEspacioNota.Name = "pnlEspacioNota";

            // lblNotaDominante
            lblNotaDominante.Dock = DockStyle.Fill;
            lblNotaDominante.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblNotaDominante.ForeColor = Color.FromArgb(170, 110, 255);
            lblNotaDominante.Name = "lblNotaDominante";
            lblNotaDominante.Text = "-- · -- Hz";
            lblNotaDominante.TextAlign = ContentAlignment.MiddleCenter;

            // lblFps
            lblFps.AutoSize = true;
            lblFps.Dock = DockStyle.Fill;
            lblFps.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lblFps.ForeColor = Color.FromArgb(180, 195, 215);
            lblFps.Margin = new Padding(6, 0, 4, 0);
            lblFps.Name = "lblFps";
            lblFps.TabIndex = 2;
            lblFps.Text = "FPS: --";
            lblFps.TextAlign = ContentAlignment.MiddleRight;

            // pnlContenedor
            pnlContenedor.BackColor = Color.FromArgb(14, 16, 24);
            pnlContenedor.Controls.Add(tlpEquipoSonido);
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Padding = new Padding(12, 6, 12, 6);
            pnlContenedor.TabIndex = 1;

            // tlpEquipoSonido
            tlpEquipoSonido.ColumnCount = 3;
            tlpEquipoSonido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tlpEquipoSonido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpEquipoSonido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tlpEquipoSonido.Controls.Add(pnlParlanteIzquierdo, 0, 0);
            tlpEquipoSonido.Controls.Add(pnlUnidadCentral, 1, 0);
            tlpEquipoSonido.Controls.Add(pnlParlanteDerecho, 2, 0);
            tlpEquipoSonido.Dock = DockStyle.Fill;
            tlpEquipoSonido.Name = "tlpEquipoSonido";
            tlpEquipoSonido.RowCount = 1;
            tlpEquipoSonido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEquipoSonido.TabIndex = 0;

            // pnlParlanteIzquierdo (medidor GRAVES)
            pnlParlanteIzquierdo.BackColor = Color.FromArgb(20, 23, 34);
            pnlParlanteIzquierdo.BorderStyle = BorderStyle.None;
            pnlParlanteIzquierdo.Controls.Add(picMedidorGraves);
            pnlParlanteIzquierdo.Controls.Add(lblNivelGraves);
            pnlParlanteIzquierdo.Controls.Add(lblParlanteIzquierdo);
            pnlParlanteIzquierdo.Dock = DockStyle.Fill;
            pnlParlanteIzquierdo.Margin = new Padding(4);
            pnlParlanteIzquierdo.Name = "pnlParlanteIzquierdo";
            pnlParlanteIzquierdo.Padding = new Padding(10, 8, 10, 8);
            pnlParlanteIzquierdo.TabIndex = 0;

            // picMedidorGraves
            picMedidorGraves.BackColor = Color.FromArgb(16, 18, 26);
            picMedidorGraves.Dock = DockStyle.Fill;
            picMedidorGraves.Name = "picMedidorGraves";
            picMedidorGraves.SizeMode = PictureBoxSizeMode.Normal;
            picMedidorGraves.TabStop = false;

            // lblParlanteIzquierdo
            lblParlanteIzquierdo.Dock = DockStyle.Top;
            lblParlanteIzquierdo.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblParlanteIzquierdo.ForeColor = Color.FromArgb(0, 212, 255);
            lblParlanteIzquierdo.Height = 36;
            lblParlanteIzquierdo.Name = "lblParlanteIzquierdo";
            lblParlanteIzquierdo.Text = "GRAVES\r\n20–250 Hz";
            lblParlanteIzquierdo.TextAlign = ContentAlignment.MiddleCenter;

            // lblNivelGraves
            lblNivelGraves.Dock = DockStyle.Bottom;
            lblNivelGraves.Font = new Font("Consolas", 9F, FontStyle.Regular);
            lblNivelGraves.ForeColor = Color.FromArgb(220, 230, 245);
            lblNivelGraves.Height = 24;
            lblNivelGraves.Name = "lblNivelGraves";
            lblNivelGraves.Text = "Nivel: 0%";
            lblNivelGraves.TextAlign = ContentAlignment.MiddleCenter;

            // pnlUnidadCentral
            pnlUnidadCentral.BackColor = Color.FromArgb(18, 20, 30);
            pnlUnidadCentral.BorderStyle = BorderStyle.None;
            pnlUnidadCentral.Controls.Add(picVisualizador);
            pnlUnidadCentral.Dock = DockStyle.Fill;
            pnlUnidadCentral.Margin = new Padding(4);
            pnlUnidadCentral.Name = "pnlUnidadCentral";
            pnlUnidadCentral.Padding = new Padding(8);
            pnlUnidadCentral.TabIndex = 1;

            // picVisualizador
            picVisualizador.BackColor = Color.FromArgb(16, 18, 26);
            picVisualizador.Dock = DockStyle.Fill;
            picVisualizador.Name = "picVisualizador";
            picVisualizador.SizeMode = PictureBoxSizeMode.Normal;
            picVisualizador.TabIndex = 0;
            picVisualizador.TabStop = false;

            // pnlParlanteDerecho (medidores MEDIOS y AGUDOS)
            pnlParlanteDerecho.BackColor = Color.FromArgb(20, 23, 34);
            pnlParlanteDerecho.BorderStyle = BorderStyle.None;
            pnlParlanteDerecho.Controls.Add(tlpMedidoresDerecho);
            pnlParlanteDerecho.Dock = DockStyle.Fill;
            pnlParlanteDerecho.Margin = new Padding(4);
            pnlParlanteDerecho.Name = "pnlParlanteDerecho";
            pnlParlanteDerecho.Padding = new Padding(8, 8, 8, 8);
            pnlParlanteDerecho.TabIndex = 2;

            // tlpMedidoresDerecho
            tlpMedidoresDerecho.ColumnCount = 2;
            tlpMedidoresDerecho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMedidoresDerecho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMedidoresDerecho.Controls.Add(pnlMedidorMedios, 0, 0);
            tlpMedidoresDerecho.Controls.Add(pnlMedidorAgudos, 1, 0);
            tlpMedidoresDerecho.Dock = DockStyle.Fill;
            tlpMedidoresDerecho.Name = "tlpMedidoresDerecho";
            tlpMedidoresDerecho.RowCount = 1;
            tlpMedidoresDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlMedidorMedios
            pnlMedidorMedios.Controls.Add(picMedidorMedios);
            pnlMedidorMedios.Controls.Add(lblNivelMedios);
            pnlMedidorMedios.Controls.Add(lblTituloMedios);
            pnlMedidorMedios.Dock = DockStyle.Fill;
            pnlMedidorMedios.Margin = new Padding(0, 0, 3, 0);
            pnlMedidorMedios.Name = "pnlMedidorMedios";

            // lblTituloMedios
            lblTituloMedios.Dock = DockStyle.Top;
            lblTituloMedios.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            lblTituloMedios.ForeColor = Color.FromArgb(162, 132, 255);
            lblTituloMedios.Height = 36;
            lblTituloMedios.Name = "lblTituloMedios";
            lblTituloMedios.Text = "MEDIOS\r\n250–2000 Hz";
            lblTituloMedios.TextAlign = ContentAlignment.MiddleCenter;

            // picMedidorMedios
            picMedidorMedios.BackColor = Color.FromArgb(16, 18, 26);
            picMedidorMedios.Dock = DockStyle.Fill;
            picMedidorMedios.Name = "picMedidorMedios";
            picMedidorMedios.SizeMode = PictureBoxSizeMode.Normal;
            picMedidorMedios.TabStop = false;

            // lblNivelMedios
            lblNivelMedios.Dock = DockStyle.Bottom;
            lblNivelMedios.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lblNivelMedios.ForeColor = Color.FromArgb(220, 230, 245);
            lblNivelMedios.Height = 24;
            lblNivelMedios.Name = "lblNivelMedios";
            lblNivelMedios.Text = "Nivel: 0%";
            lblNivelMedios.TextAlign = ContentAlignment.MiddleCenter;

            // pnlMedidorAgudos
            pnlMedidorAgudos.Controls.Add(picMedidorAgudos);
            pnlMedidorAgudos.Controls.Add(lblNivelAgudos);
            pnlMedidorAgudos.Controls.Add(lblTituloAgudos);
            pnlMedidorAgudos.Dock = DockStyle.Fill;
            pnlMedidorAgudos.Margin = new Padding(3, 0, 0, 0);
            pnlMedidorAgudos.Name = "pnlMedidorAgudos";

            // lblTituloAgudos
            lblTituloAgudos.Dock = DockStyle.Top;
            lblTituloAgudos.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            lblTituloAgudos.ForeColor = Color.FromArgb(255, 118, 168);
            lblTituloAgudos.Height = 36;
            lblTituloAgudos.Name = "lblTituloAgudos";
            lblTituloAgudos.Text = "AGUDOS\r\n2–20 kHz";
            lblTituloAgudos.TextAlign = ContentAlignment.MiddleCenter;

            // picMedidorAgudos
            picMedidorAgudos.BackColor = Color.FromArgb(16, 18, 26);
            picMedidorAgudos.Dock = DockStyle.Fill;
            picMedidorAgudos.Name = "picMedidorAgudos";
            picMedidorAgudos.SizeMode = PictureBoxSizeMode.Normal;
            picMedidorAgudos.TabStop = false;

            // lblNivelAgudos
            lblNivelAgudos.Dock = DockStyle.Bottom;
            lblNivelAgudos.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lblNivelAgudos.ForeColor = Color.FromArgb(220, 230, 245);
            lblNivelAgudos.Height = 24;
            lblNivelAgudos.Name = "lblNivelAgudos";
            lblNivelAgudos.Text = "Nivel: 0%";
            lblNivelAgudos.TextAlign = ContentAlignment.MiddleCenter;

            // pnlBarraInferior (consola retro)
            pnlBarraInferior.BackColor = Color.FromArgb(22, 24, 34);
            pnlBarraInferior.Controls.Add(tlpControles);
            pnlBarraInferior.Dock = DockStyle.Bottom;
            pnlBarraInferior.Name = "pnlBarraInferior";
            pnlBarraInferior.Padding = new Padding(14, 6, 14, 6);
            pnlBarraInferior.Size = new Size(1280, 172);
            pnlBarraInferior.TabIndex = 2;

            // tlpControles
            tlpControles.ColumnCount = 1;
            tlpControles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpControles.Controls.Add(trkProgreso, 0, 0);
            tlpControles.Controls.Add(flpMultimedia, 0, 1);
            tlpControles.Controls.Add(flpSelectores, 0, 2);
            tlpControles.Controls.Add(tlpEstadoContextual, 0, 3);
            tlpControles.Dock = DockStyle.Fill;
            tlpControles.Name = "tlpControles";
            tlpControles.RowCount = 4;
            tlpControles.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpControles.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpControles.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpControles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpControles.TabIndex = 0;

            // trkProgreso
            trkProgreso.AutoSize = false;
            trkProgreso.Dock = DockStyle.Fill;
            trkProgreso.Enabled = false;
            trkProgreso.Margin = new Padding(0, 2, 0, 2);
            trkProgreso.Maximum = 1000;
            trkProgreso.Name = "trkProgreso";
            trkProgreso.TabIndex = 0;
            trkProgreso.TickStyle = TickStyle.None;

            // flpMultimedia
            flpMultimedia.AutoScroll = false;
            flpMultimedia.Controls.Add(btnAbrir);
            flpMultimedia.Controls.Add(btnDetener);
            flpMultimedia.Controls.Add(btnReproducir);
            flpMultimedia.Controls.Add(btnPausar);
            flpMultimedia.Controls.Add(btnSilencio);
            flpMultimedia.Controls.Add(trkVolumen);
            flpMultimedia.Controls.Add(lblVolumen);
            flpMultimedia.Dock = DockStyle.Fill;
            flpMultimedia.FlowDirection = FlowDirection.LeftToRight;
            flpMultimedia.Name = "flpMultimedia";
            flpMultimedia.Padding = new Padding(0, 2, 0, 0);
            flpMultimedia.TabIndex = 1;
            flpMultimedia.WrapContents = false;

            // btnAbrir
            btnAbrir.ForeColor = Color.White;
            btnAbrir.Margin = new Padding(0, 10, 10, 0);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.ObjIcono = IconoRetro.Abrir;
            btnAbrir.Size = new Size(38, 38);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = string.Empty;

            // btnDetener
            btnDetener.Enabled = false;
            btnDetener.ForeColor = Color.White;
            btnDetener.Margin = new Padding(0, 8, 10, 0);
            btnDetener.Name = "btnDetener";
            btnDetener.ObjIcono = IconoRetro.Detener;
            btnDetener.Size = new Size(42, 42);
            btnDetener.TabIndex = 4;
            btnDetener.Text = string.Empty;

            // btnReproducir (botón central grande)
            btnReproducir.Enabled = false;
            btnReproducir.ForeColor = Color.White;
            btnReproducir.Margin = new Padding(0, 2, 10, 0);
            btnReproducir.Name = "btnReproducir";
            btnReproducir.ObjIcono = IconoRetro.Reproducir;
            btnReproducir.Size = new Size(54, 54);
            btnReproducir.TabIndex = 2;
            btnReproducir.Text = string.Empty;

            // btnPausar
            btnPausar.Enabled = false;
            btnPausar.ForeColor = Color.White;
            btnPausar.Margin = new Padding(0, 8, 18, 0);
            btnPausar.Name = "btnPausar";
            btnPausar.ObjIcono = IconoRetro.Pausar;
            btnPausar.Size = new Size(42, 42);
            btnPausar.TabIndex = 3;
            btnPausar.Text = string.Empty;

            // btnSilencio
            btnSilencio.ForeColor = Color.White;
            btnSilencio.Margin = new Padding(0, 10, 8, 0);
            btnSilencio.Name = "btnSilencio";
            btnSilencio.ObjIcono = IconoRetro.Silencio;
            btnSilencio.Size = new Size(38, 38);
            btnSilencio.TabIndex = 5;
            btnSilencio.Text = string.Empty;

            // trkVolumen
            trkVolumen.AutoSize = false;
            trkVolumen.Margin = new Padding(0, 16, 6, 0);
            trkVolumen.Maximum = 100;
            trkVolumen.Name = "trkVolumen";
            trkVolumen.Size = new Size(120, 26);
            trkVolumen.TabIndex = 6;
            trkVolumen.TickStyle = TickStyle.None;
            trkVolumen.Value = 75;

            // lblVolumen
            lblVolumen.AutoSize = false;
            lblVolumen.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            lblVolumen.ForeColor = Color.FromArgb(230, 236, 248);
            lblVolumen.Margin = new Padding(0, 18, 0, 0);
            lblVolumen.Name = "lblVolumen";
            lblVolumen.Size = new Size(44, 22);
            lblVolumen.Text = "75%";
            lblVolumen.TextAlign = ContentAlignment.MiddleLeft;

            // flpSelectores
            flpSelectores.Controls.Add(lblEfecto);
            flpSelectores.Controls.Add(cmbEfectos);
            flpSelectores.Controls.Add(lblTema);
            flpSelectores.Controls.Add(cmbTemas);
            flpSelectores.Controls.Add(chkMovimientoReducido);
            flpSelectores.Dock = DockStyle.Fill;
            flpSelectores.FlowDirection = FlowDirection.LeftToRight;
            flpSelectores.Name = "flpSelectores";
            flpSelectores.Padding = new Padding(0, 6, 0, 0);
            flpSelectores.TabIndex = 2;
            flpSelectores.WrapContents = false;

            // lblEfecto
            lblEfecto.AutoSize = true;
            lblEfecto.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lblEfecto.ForeColor = Color.FromArgb(200, 210, 228);
            lblEfecto.Margin = new Padding(8, 7, 4, 0);
            lblEfecto.Name = "lblEfecto";
            lblEfecto.Text = "Efecto:";

            // cmbEfectos
            cmbEfectos.BackColor = Color.FromArgb(30, 35, 50);
            cmbEfectos.DrawMode = DrawMode.OwnerDrawFixed;
            cmbEfectos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEfectos.FlatStyle = FlatStyle.Flat;
            cmbEfectos.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            cmbEfectos.ForeColor = Color.White;
            cmbEfectos.ItemHeight = 19;
            cmbEfectos.Margin = new Padding(0, 2, 10, 0);
            cmbEfectos.Name = "cmbEfectos";
            cmbEfectos.Size = new Size(140, 25);
            cmbEfectos.TabIndex = 7;

            // lblTema
            lblTema.AutoSize = true;
            lblTema.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lblTema.ForeColor = Color.FromArgb(200, 210, 228);
            lblTema.Margin = new Padding(6, 7, 4, 0);
            lblTema.Name = "lblTema";
            lblTema.Text = "Color:";

            // cmbTemas
            cmbTemas.BackColor = Color.FromArgb(30, 35, 50);
            cmbTemas.DrawMode = DrawMode.OwnerDrawFixed;
            cmbTemas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemas.FlatStyle = FlatStyle.Flat;
            cmbTemas.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            cmbTemas.ForeColor = Color.White;
            cmbTemas.ItemHeight = 19;
            cmbTemas.Margin = new Padding(0, 2, 10, 0);
            cmbTemas.Name = "cmbTemas";
            cmbTemas.Size = new Size(140, 25);
            cmbTemas.TabIndex = 8;

            // chkMovimientoReducido
            chkMovimientoReducido.AutoSize = true;
            chkMovimientoReducido.FlatStyle = FlatStyle.Flat;
            chkMovimientoReducido.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            chkMovimientoReducido.ForeColor = Color.FromArgb(220, 230, 245);
            chkMovimientoReducido.Margin = new Padding(4, 6, 4, 0);
            chkMovimientoReducido.Name = "chkMovimientoReducido";
            chkMovimientoReducido.TabIndex = 9;
            chkMovimientoReducido.Text = "Mov. reducido";
            chkMovimientoReducido.UseVisualStyleBackColor = false;

            // tlpEstadoContextual
            tlpEstadoContextual.ColumnCount = 2;
            tlpEstadoContextual.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpEstadoContextual.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEstadoContextual.Controls.Add(lblEstado, 0, 0);
            tlpEstadoContextual.Controls.Add(lblMensajeContextual, 1, 0);
            tlpEstadoContextual.Dock = DockStyle.Fill;
            tlpEstadoContextual.Name = "tlpEstadoContextual";
            tlpEstadoContextual.RowCount = 1;
            tlpEstadoContextual.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEstadoContextual.TabIndex = 3;

            // lblEstado (píldora LED)
            lblEstado.AutoSize = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            lblEstado.ForeColor = Color.FromArgb(40, 150, 255);
            lblEstado.Margin = new Padding(0, 2, 14, 2);
            lblEstado.Name = "lblEstado";
            lblEstado.Padding = new Padding(20, 2, 10, 2);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Estado: Sin archivo";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;

            // lblMensajeContextual
            lblMensajeContextual.AutoEllipsis = true;
            lblMensajeContextual.Dock = DockStyle.Fill;
            lblMensajeContextual.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lblMensajeContextual.ForeColor = Color.FromArgb(200, 210, 228);
            lblMensajeContextual.Name = "lblMensajeContextual";
            lblMensajeContextual.TabIndex = 1;
            lblMensajeContextual.Text = "Listo. Pulsa Abrir (Ctrl+O) o arrastra un archivo MP3/WAV.";
            lblMensajeContextual.TextAlign = ContentAlignment.MiddleLeft;

            // tmrAnimacion
            tmrAnimacion.Interval = 16;

            // FrmPrincipal
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(14, 16, 24);
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlContenedor);
            Controls.Add(pnlBarraInferior);
            Controls.Add(pnlEncabezado);
            KeyPreview = true;
            MinimumSize = new Size(960, 640);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AudioVision — Reproductor Musical y Visualizador en Tiempo Real";

            ((System.ComponentModel.ISupportInitialize)picMedidorGraves).EndInit();
            ((System.ComponentModel.ISupportInitialize)picVisualizador).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMedidorMedios).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMedidorAgudos).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkProgreso).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVolumen).EndInit();
            pnlEspacioNota.ResumeLayout(false);
            flpTiempoLcd.ResumeLayout(false);
            flpTiempoLcd.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            tlpEncabezado.ResumeLayout(false);
            tlpEncabezado.PerformLayout();
            pnlParlanteIzquierdo.ResumeLayout(false);
            pnlUnidadCentral.ResumeLayout(false);
            pnlUnidadCentral.PerformLayout();
            pnlMedidorMedios.ResumeLayout(false);
            pnlMedidorAgudos.ResumeLayout(false);
            tlpMedidoresDerecho.ResumeLayout(false);
            pnlParlanteDerecho.ResumeLayout(false);
            tlpEquipoSonido.ResumeLayout(false);
            tlpEquipoSonido.PerformLayout();
            pnlContenedor.ResumeLayout(false);
            pnlContenedor.PerformLayout();
            flpMultimedia.ResumeLayout(false);
            flpSelectores.ResumeLayout(false);
            flpSelectores.PerformLayout();
            tlpEstadoContextual.ResumeLayout(false);
            tlpEstadoContextual.PerformLayout();
            tlpControles.ResumeLayout(false);
            tlpControles.PerformLayout();
            pnlBarraInferior.ResumeLayout(false);
            pnlBarraInferior.PerformLayout();
            ResumeLayout(true);
            PerformLayout();
        }
    }
}
