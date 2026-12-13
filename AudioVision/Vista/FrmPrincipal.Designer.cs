namespace AudioVision.Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlContenedor = null!;
        private TableLayoutPanel tlpEquipoSonido = null!;
        private Panel pnlParlanteIzquierdo = null!;
        private Panel pnlUnidadCentral = null!;
        private Panel pnlParlanteDerecho = null!;
        private PictureBox picVisualizador = null!;
        private Label lblParlanteIzquierdo = null!;
        private Label lblNivelGraves = null!;
        private ProgressBar prgGraves = null!;
        private Label lblParlanteDerecho = null!;
        private Label lblNivelMediosAgudos = null!;
        private ProgressBar prgMediosAgudos = null!;
        private Panel pnlEncabezado = null!;
        private Panel pnlBarraInferior = null!;
        private Label lblTituloApp = null!;
        private Label lblEstado = null!;
        private Label lblPista = null!;
        private Label lblFps = null!;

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
            pnlContenedor = new Panel();
            tlpEquipoSonido = new TableLayoutPanel();
            pnlParlanteIzquierdo = new Panel();
            pnlUnidadCentral = new Panel();
            pnlParlanteDerecho = new Panel();
            picVisualizador = new PictureBox();
            lblParlanteIzquierdo = new Label();
            lblNivelGraves = new Label();
            prgGraves = new ProgressBar();
            lblParlanteDerecho = new Label();
            lblNivelMediosAgudos = new Label();
            prgMediosAgudos = new ProgressBar();
            pnlEncabezado = new Panel();
            pnlBarraInferior = new Panel();
            lblTituloApp = new Label();
            lblEstado = new Label();
            lblPista = new Label();
            lblFps = new Label();
            pnlContenedor.SuspendLayout();
            tlpEquipoSonido.SuspendLayout();
            pnlParlanteIzquierdo.SuspendLayout();
            pnlUnidadCentral.SuspendLayout();
            pnlParlanteDerecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVisualizador).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlBarraInferior.SuspendLayout();
            SuspendLayout();

            // pnlEncabezado
            pnlEncabezado.BackColor = Color.FromArgb(22, 24, 34);
            pnlEncabezado.Controls.Add(lblFps);
            pnlEncabezado.Controls.Add(lblPista);
            pnlEncabezado.Controls.Add(lblTituloApp);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Padding = new Padding(16, 10, 16, 10);
            pnlEncabezado.Size = new Size(1280, 56);
            pnlEncabezado.TabIndex = 0;

            // lblTituloApp
            lblTituloApp.AutoSize = true;
            lblTituloApp.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTituloApp.ForeColor = Color.FromArgb(0, 212, 255);
            lblTituloApp.Location = new Point(16, 14);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Size = new Size(125, 25);
            lblTituloApp.TabIndex = 0;
            lblTituloApp.Text = "AUDIOVISION";

            // lblPista
            lblPista.AutoSize = true;
            lblPista.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblPista.ForeColor = Color.FromArgb(235, 240, 250);
            lblPista.Location = new Point(170, 17);
            lblPista.Name = "lblPista";
            lblPista.Size = new Size(180, 19);
            lblPista.TabIndex = 1;
            lblPista.Text = "Pista: Ninguna cargada";

            // lblFps
            lblFps.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFps.AutoSize = true;
            lblFps.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            lblFps.ForeColor = Color.FromArgb(165, 180, 200);
            lblFps.Location = new Point(1170, 19);
            lblFps.Name = "lblFps";
            lblFps.Size = new Size(88, 15);
            lblFps.TabIndex = 2;
            lblFps.Text = "FPS: --";

            // pnlContenedor
            pnlContenedor.BackColor = Color.FromArgb(14, 16, 24);
            pnlContenedor.Controls.Add(tlpEquipoSonido);
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(0, 56);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Padding = new Padding(12);
            pnlContenedor.Size = new Size(1280, 534);
            pnlContenedor.TabIndex = 1;

            // tlpEquipoSonido
            tlpEquipoSonido.ColumnCount = 3;
            tlpEquipoSonido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpEquipoSonido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpEquipoSonido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpEquipoSonido.Controls.Add(pnlParlanteIzquierdo, 0, 0);
            tlpEquipoSonido.Controls.Add(pnlUnidadCentral, 1, 0);
            tlpEquipoSonido.Controls.Add(pnlParlanteDerecho, 2, 0);
            tlpEquipoSonido.Dock = DockStyle.Fill;
            tlpEquipoSonido.Location = new Point(12, 12);
            tlpEquipoSonido.Name = "tlpEquipoSonido";
            tlpEquipoSonido.RowCount = 1;
            tlpEquipoSonido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEquipoSonido.Size = new Size(1256, 510);
            tlpEquipoSonido.TabIndex = 0;

            // pnlParlanteIzquierdo
            pnlParlanteIzquierdo.BackColor = Color.FromArgb(20, 23, 34);
            pnlParlanteIzquierdo.BorderStyle = BorderStyle.FixedSingle;
            pnlParlanteIzquierdo.Controls.Add(prgGraves);
            pnlParlanteIzquierdo.Controls.Add(lblNivelGraves);
            pnlParlanteIzquierdo.Controls.Add(lblParlanteIzquierdo);
            pnlParlanteIzquierdo.Dock = DockStyle.Fill;
            pnlParlanteIzquierdo.Margin = new Padding(4);
            pnlParlanteIzquierdo.Name = "pnlParlanteIzquierdo";
            pnlParlanteIzquierdo.Padding = new Padding(10);
            pnlParlanteIzquierdo.TabIndex = 0;

            // lblParlanteIzquierdo
            lblParlanteIzquierdo.Dock = DockStyle.Top;
            lblParlanteIzquierdo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblParlanteIzquierdo.ForeColor = Color.FromArgb(0, 212, 255);
            lblParlanteIzquierdo.Height = 36;
            lblParlanteIzquierdo.Name = "lblParlanteIzquierdo";
            lblParlanteIzquierdo.Text = "PARLANTE IZQ.\r\nGRAVES (20–250 Hz)";
            lblParlanteIzquierdo.TextAlign = ContentAlignment.MiddleCenter;

            // lblNivelGraves
            lblNivelGraves.Dock = DockStyle.Bottom;
            lblNivelGraves.Font = new Font("Consolas", 9F, FontStyle.Regular);
            lblNivelGraves.ForeColor = Color.FromArgb(220, 230, 245);
            lblNivelGraves.Height = 24;
            lblNivelGraves.Name = "lblNivelGraves";
            lblNivelGraves.Text = "Nivel: 0%";
            lblNivelGraves.TextAlign = ContentAlignment.MiddleCenter;

            // prgGraves
            prgGraves.Dock = DockStyle.Bottom;
            prgGraves.Height = 16;
            prgGraves.Maximum = 100;
            prgGraves.Name = "prgGraves";
            prgGraves.Style = ProgressBarStyle.Continuous;

            // pnlUnidadCentral
            pnlUnidadCentral.BackColor = Color.FromArgb(18, 20, 30);
            pnlUnidadCentral.BorderStyle = BorderStyle.FixedSingle;
            pnlUnidadCentral.Controls.Add(picVisualizador);
            pnlUnidadCentral.Dock = DockStyle.Fill;
            pnlUnidadCentral.Margin = new Padding(4);
            pnlUnidadCentral.Name = "pnlUnidadCentral";
            pnlUnidadCentral.Padding = new Padding(6);
            pnlUnidadCentral.TabIndex = 1;

            // picVisualizador
            picVisualizador.BackColor = Color.FromArgb(16, 18, 26);
            picVisualizador.Dock = DockStyle.Fill;
            picVisualizador.Name = "picVisualizador";
            picVisualizador.SizeMode = PictureBoxSizeMode.Normal;
            picVisualizador.TabIndex = 0;
            picVisualizador.TabStop = false;

            // pnlParlanteDerecho
            pnlParlanteDerecho.BackColor = Color.FromArgb(20, 23, 34);
            pnlParlanteDerecho.BorderStyle = BorderStyle.FixedSingle;
            pnlParlanteDerecho.Controls.Add(prgMediosAgudos);
            pnlParlanteDerecho.Controls.Add(lblNivelMediosAgudos);
            pnlParlanteDerecho.Controls.Add(lblParlanteDerecho);
            pnlParlanteDerecho.Dock = DockStyle.Fill;
            pnlParlanteDerecho.Margin = new Padding(4);
            pnlParlanteDerecho.Name = "pnlParlanteDerecho";
            pnlParlanteDerecho.Padding = new Padding(10);
            pnlParlanteDerecho.TabIndex = 2;

            // lblParlanteDerecho
            lblParlanteDerecho.Dock = DockStyle.Top;
            lblParlanteDerecho.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblParlanteDerecho.ForeColor = Color.FromArgb(255, 110, 160);
            lblParlanteDerecho.Height = 36;
            lblParlanteDerecho.Name = "lblParlanteDerecho";
            lblParlanteDerecho.Text = "PARLANTE DER.\r\nMEDIOS / AGUDOS";
            lblParlanteDerecho.TextAlign = ContentAlignment.MiddleCenter;

            // lblNivelMediosAgudos
            lblNivelMediosAgudos.Dock = DockStyle.Bottom;
            lblNivelMediosAgudos.Font = new Font("Consolas", 9F, FontStyle.Regular);
            lblNivelMediosAgudos.ForeColor = Color.FromArgb(220, 230, 245);
            lblNivelMediosAgudos.Height = 24;
            lblNivelMediosAgudos.Name = "lblNivelMediosAgudos";
            lblNivelMediosAgudos.Text = "Nivel: 0%";
            lblNivelMediosAgudos.TextAlign = ContentAlignment.MiddleCenter;

            // prgMediosAgudos
            prgMediosAgudos.Dock = DockStyle.Bottom;
            prgMediosAgudos.Height = 16;
            prgMediosAgudos.Maximum = 100;
            prgMediosAgudos.Name = "prgMediosAgudos";
            prgMediosAgudos.Style = ProgressBarStyle.Continuous;

            // pnlBarraInferior
            pnlBarraInferior.BackColor = Color.FromArgb(22, 24, 34);
            pnlBarraInferior.Controls.Add(lblEstado);
            pnlBarraInferior.Dock = DockStyle.Bottom;
            pnlBarraInferior.Location = new Point(0, 590);
            pnlBarraInferior.Name = "pnlBarraInferior";
            pnlBarraInferior.Padding = new Padding(16, 10, 16, 10);
            pnlBarraInferior.Size = new Size(1280, 130);
            pnlBarraInferior.TabIndex = 2;

            // lblEstado
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblEstado.ForeColor = Color.FromArgb(235, 240, 250);
            lblEstado.Location = new Point(16, 16);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(135, 17);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Estado: Sin archivo";

            // FrmPrincipal
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(14, 16, 24);
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlContenedor);
            Controls.Add(pnlBarraInferior);
            Controls.Add(pnlEncabezado);
            MinimumSize = new Size(960, 640);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AudioVision — Reproductor Musical y Visualizador en Tiempo Real";
            pnlContenedor.ResumeLayout(false);
            tlpEquipoSonido.ResumeLayout(false);
            pnlParlanteIzquierdo.ResumeLayout(false);
            pnlUnidadCentral.ResumeLayout(false);
            pnlParlanteDerecho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picVisualizador).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlBarraInferior.ResumeLayout(false);
            pnlBarraInferior.PerformLayout();
            ResumeLayout(false);
        }
    }
}
