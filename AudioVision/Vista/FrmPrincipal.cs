using AudioVision.Controlador;
using AudioVision.Interfaces;
using AudioVision.Modelo;

namespace AudioVision.Vista
{
    /// <summary>
    /// Formulario principal de la aplicación AudioVision (Vista MVC).
    /// </summary>
    public partial class FrmPrincipal : Form, IVistaPrincipal
    {
        private readonly ControladorPrincipal _objControlador;

        public FrmPrincipal()
        {
            InitializeComponent();
            DoubleBuffered = true;
            _objControlador = new ControladorPrincipal(this);
        }

        public void ActualizarEstadoReproduccion(EstadoReproduccion objEstado)
        {
            lblEstado.Text = $"Estado: {objEstado}";
        }

        public void ActualizarInformacionPista(PistaAudio? objPista)
        {
            lblPista.Text = objPista is null
                ? "Pista: Ninguna cargada"
                : $"Pista: {objPista.StrTitulo} - {objPista.StrArtista}";
        }

        public void SolicitarRedibujado()
        {
            pnlLienzo.Invalidate();
        }

        public void MostrarMensaje(string strTitulo, string strMensaje)
        {
            MessageBox.Show(this, strMensaje, strTitulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
