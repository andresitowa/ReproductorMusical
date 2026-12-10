namespace AudioVision.Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlLienzo = null!;
        private Panel pnlBarraInferior = null!;
        private Label lblEstado = null!;
        private Label lblPista = null!;

        protected override void Dispose(bool blnDisposing)
        {
            if (blnDisposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(blnDisposing);
        }

        private void InitializeComponent()
        {
            pnlLienzo = new Panel();
            pnlBarraInferior = new Panel();
            lblEstado = new Label();
            lblPista = new Label();
            pnlBarraInferior.SuspendLayout();
            SuspendLayout();

            // pnlLienzo
            pnlLienzo.BackColor = Color.FromArgb(18, 18, 24);
            pnlLienzo.Dock = DockStyle.Fill;
            pnlLienzo.Location = new Point(0, 0);
            pnlLienzo.Name = "pnlLienzo";
            pnlLienzo.Size = new Size(1024, 580);
            pnlLienzo.TabIndex = 0;

            // pnlBarraInferior
            pnlBarraInferior.BackColor = Color.FromArgb(28, 28, 36);
            pnlBarraInferior.Controls.Add(lblPista);
            pnlBarraInferior.Controls.Add(lblEstado);
            pnlBarraInferior.Dock = DockStyle.Bottom;
            pnlBarraInferior.Location = new Point(0, 580);
            pnlBarraInferior.Name = "pnlBarraInferior";
            pnlBarraInferior.Padding = new Padding(12);
            pnlBarraInferior.Size = new Size(1024, 60);
            pnlBarraInferior.TabIndex = 1;

            // lblEstado
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.WhiteSmoke;
            lblEstado.Location = new Point(16, 20);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(109, 15);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Estado: Detenido";

            // lblPista
            lblPista.AutoSize = true;
            lblPista.ForeColor = Color.Gainsboro;
            lblPista.Location = new Point(220, 20);
            lblPista.Name = "lblPista";
            lblPista.Size = new Size(146, 15);
            lblPista.TabIndex = 1;
            lblPista.Text = "Pista: Ninguna cargada";

            // FrmPrincipal
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 640);
            Controls.Add(pnlLienzo);
            Controls.Add(pnlBarraInferior);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AudioVision — Estructura Base MVC";
            pnlBarraInferior.ResumeLayout(false);
            pnlBarraInferior.PerformLayout();
            ResumeLayout(false);
        }
    }
}
