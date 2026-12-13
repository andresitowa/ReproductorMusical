namespace AudioVision.Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlContenedor = null!;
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
            pnlEncabezado = new Panel();
            pnlBarraInferior = new Panel();
            lblTituloApp = new Label();
            lblEstado = new Label();
            lblPista = new Label();
            lblFps = new Label();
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
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(0, 56);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Padding = new Padding(12);
            pnlContenedor.Size = new Size(1280, 534);
            pnlContenedor.TabIndex = 1;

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
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlBarraInferior.ResumeLayout(false);
            pnlBarraInferior.PerformLayout();
            ResumeLayout(false);
        }
    }
}
