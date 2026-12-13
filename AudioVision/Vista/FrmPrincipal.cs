using AudioVision.Controlador;
using AudioVision.Interfaces;
using AudioVision.Modelo;

namespace AudioVision.Vista
{
    /// <summary>
    /// Formulario principal de la aplicación AudioVision (Vista MVC).
    /// Presenta los controles Windows Forms y delega toda la lógica al ControladorPrincipal.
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
            if (InvokeRequired)
            {
                BeginInvoke(() => ActualizarEstadoReproduccion(objEstado));
                return;
            }

            lblEstado.Text = $"Estado: {ObtenerTextoEstado(objEstado)}";
        }

        public void ActualizarInformacionPista(PistaAudio? objPista)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => ActualizarInformacionPista(objPista));
                return;
            }

            lblPista.Text = objPista is null
                ? "Pista: Ninguna cargada"
                : $"Pista: {objPista.StrTitulo}";
        }

        public void SolicitarRedibujado()
        {
            if (InvokeRequired)
            {
                BeginInvoke(SolicitarRedibujado);
                return;
            }

            picVisualizador.Invalidate();
        }

        public void MostrarMensaje(string strTitulo, string strMensaje)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => MostrarMensaje(strTitulo, strMensaje));
                return;
            }

            lblEstado.Text = $"{strTitulo}: {strMensaje}";
        }

        private static string ObtenerTextoEstado(EstadoReproduccion objEstado)
        {
            return objEstado switch
            {
                EstadoReproduccion.SinArchivo => "Sin archivo",
                EstadoReproduccion.Cargado => "Cargado",
                EstadoReproduccion.Reproduciendo => "Reproduciendo",
                EstadoReproduccion.Pausado => "Pausado",
                EstadoReproduccion.Detenido => "Detenido",
                EstadoReproduccion.Finalizado => "Finalizado",
                EstadoReproduccion.Error => "Error",
                _ => objEstado.ToString()
            };
        }

        private void LiberarRecursosVista()
        {
            // Se liberan recursos gráficos y temporizadores en etapas posteriores.
        }
    }
}
