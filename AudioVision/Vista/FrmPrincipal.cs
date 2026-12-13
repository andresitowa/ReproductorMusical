using AudioVision.Controlador;
using AudioVision.Interfaces;
using AudioVision.Modelo;
using AudioVision.Modelo.Audio;
using AudioVision.Modelo.Simulacion;
using AudioVision.Utilidades;

namespace AudioVision.Vista
{
    /// <summary>
    /// Formulario principal de la aplicación AudioVision (Vista MVC).
    /// Presenta los controles Windows Forms y delega toda la lógica al ControladorPrincipal.
    /// </summary>
    public partial class FrmPrincipal : Form, IVistaPrincipal
    {
        private readonly ControladorPrincipal _objControlador;
        private bool _blnArrastrandoProgreso;
        private bool _blnActualizandoControles;

        public ControladorPrincipal ObjControlador => _objControlador;

        public FrmPrincipal()
            : this(new ReproductorAudio(new ProcesadorAudio()), new VisualizadorSimulado2D(), new VisualizadorSimulado3D())
        {
        }

        public FrmPrincipal(
            IReproductorAudio objReproductor,
            IVisualizador2D? objVisualizador2D = null,
            IVisualizador3D? objVisualizador3D = null)
        {
            InitializeComponent();
            DoubleBuffered = true;

            _objControlador = new ControladorPrincipal(
                this,
                objReproductor,
                objVisualizador2D ?? new VisualizadorSimulado2D(),
                objVisualizador3D ?? new VisualizadorSimulado3D());

            ConfigurarSelectores();
            ConectarEventos();
            ActualizarEstadoReproduccion(_objControlador.ObjEstadoActual);
        }

        private void ConfigurarSelectores()
        {
            _blnActualizandoControles = true;
            cmbEfectos.DataSource = Enum.GetValues<ModoVisualizacion>();
            cmbEfectos.SelectedItem = ModoVisualizacion.Combinado;
            _blnActualizandoControles = false;
        }

        private void ConectarEventos()
        {
            btnAbrir.Click += (_, _) => AbrirDialogoArchivo();
            btnReproducir.Click += (_, _) => _objControlador.Reproducir();
            btnPausar.Click += (_, _) => _objControlador.Pausar();
            btnDetener.Click += (_, _) => _objControlador.Detener();
            btnSilencio.Click += (_, _) =>
            {
                bool blnSilenciado = _objControlador.AlternarSilencio();
                ActualizarUiVolumen(blnSilenciado);
            };

            trkVolumen.ValueChanged += (_, _) =>
            {
                if (_blnActualizandoControles)
                {
                    return;
                }

                float fltVol = trkVolumen.Value / 100f;
                _objControlador.EstablecerVolumen(fltVol);
                ActualizarUiVolumen(_objControlador.BlnSilenciado);
            };

            trkProgreso.MouseDown += (_, _) => _blnArrastrandoProgreso = true;
            trkProgreso.MouseUp += (_, _) =>
            {
                _blnArrastrandoProgreso = false;
                AplicarBusquedaDesdeBarra();
            };
            trkProgreso.KeyUp += (_, _) => AplicarBusquedaDesdeBarra();

            cmbEfectos.SelectedIndexChanged += (_, _) =>
            {
                if (!_blnActualizandoControles && cmbEfectos.SelectedItem is ModoVisualizacion objModo)
                {
                    _objControlador.CambiarModoVisualizacion(objModo);
                }
            };

            chkMovimientoReducido.CheckedChanged += (_, _) =>
            {
                _objControlador.CambiarMovimientoReducido(chkMovimientoReducido.Checked);
            };
        }

        private void AbrirDialogoArchivo()
        {
            using OpenFileDialog objDialogo = new OpenFileDialog
            {
                Title = "Seleccionar archivo de audio (MP3 o WAV)",
                Filter = ConstantesAudioVision.StrFiltroArchivosAudio,
                CheckFileExists = true,
                Multiselect = false
            };

            if (objDialogo.ShowDialog(this) == DialogResult.OK)
            {
                _objControlador.CargarArchivo(objDialogo.FileName);
            }
        }

        private void AplicarBusquedaDesdeBarra()
        {
            double dblDuracion = _objControlador.ObjPistaActual?.DblDuracionSegundos ?? 0.0;
            if (dblDuracion <= 0.0)
            {
                return;
            }

            double dblDestino = (trkProgreso.Value / (double)trkProgreso.Maximum) * dblDuracion;
            _objControlador.BuscarPosicion(dblDestino);
            lblTiempoActual.Text = ReproductorAudio.FormatearTiempo(dblDestino);
        }

        private void ActualizarUiVolumen(bool blnSilenciado)
        {
            _blnActualizandoControles = true;
            int intPorcentaje = (int)Math.Round(_objControlador.FltVolumenActual * 100f);
            trkVolumen.Value = Math.Clamp(intPorcentaje, 0, 100);
            lblVolumen.Text = blnSilenciado ? "0%" : $"{intPorcentaje}%";
            btnSilencio.Text = blnSilenciado ? "Activar" : "Silencio";
            _blnActualizandoControles = false;
        }

        public void ActualizarEstadoReproduccion(EstadoReproduccion objEstado)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => ActualizarEstadoReproduccion(objEstado));
                return;
            }

            lblEstado.Text = $"Estado: {ObtenerTextoEstado(objEstado)}";
            bool blnTieneArchivo = _objControlador.ObjPistaActual is not null;
            btnReproducir.Enabled = blnTieneArchivo && objEstado != EstadoReproduccion.Reproduciendo;
            btnPausar.Enabled = objEstado == EstadoReproduccion.Reproduciendo;
            btnDetener.Enabled = blnTieneArchivo && (objEstado == EstadoReproduccion.Reproduciendo || objEstado == EstadoReproduccion.Pausado);
            trkProgreso.Enabled = blnTieneArchivo;
        }

        public void ActualizarInformacionPista(PistaAudio? objPista)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => ActualizarInformacionPista(objPista));
                return;
            }

            if (objPista is null)
            {
                lblPista.Text = "Pista: Ninguna cargada (arrastra un archivo MP3 o WAV)";
                lblTiempoActual.Text = "00:00";
                lblTiempoTotal.Text = "00:00";
                trkProgreso.Value = 0;
            }
            else
            {
                lblPista.Text = $"Pista: {objPista.StrTitulo}";
                lblTiempoActual.Text = "00:00";
                lblTiempoTotal.Text = ReproductorAudio.FormatearTiempo(objPista.DblDuracionSegundos);
                trkProgreso.Value = 0;
            }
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

            lblMensajeContextual.Text = $"{strTitulo}: {strMensaje}";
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
            tmrAnimacion?.Stop();
            _objControlador?.Dispose();
        }
    }
}
