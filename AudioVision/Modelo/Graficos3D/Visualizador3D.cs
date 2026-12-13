using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Interfaces;
using AudioVision.Modelo.Curvas;
using AudioVision.Modelo.Entidades;
using PuntoPantalla = AudioVision.Graficos2D.Entidades.Punto2D;

namespace AudioVision.Modelo.Graficos3D
{
    /// <summary>
    /// Visualizador de curvas y modelos Wireframe 3D dibujados a mano sobre un LienzoBitmap.
    /// </summary>
    public class Visualizador3D : IVisualizador3D, IDisposable
    {
        private const double DblDistanciaCamara = 600;
        private const double DblVelocidadRotacion = 30;

        private readonly LienzoBitmap _objLienzo;
        private readonly AlgoritmoBresenham _objBresenham;
        private readonly AlgoritmoDda _objDda;
        private readonly Proyeccion3D _objProyeccion;
        private DatosAudio _objDatosAudio;
        private double _dblAnguloRotacion;
        private double _dblTiempo;
        private double _dblAnguloFiguras;

        public string StrNombreEscena => "AudioVision 3D - Curvas y Wireframe";
        public double DblAnguloRotacion => _dblAnguloRotacion;
        public double DblAnguloFiguras => _dblAnguloFiguras;

        public Visualizador3D()
        {
            _objLienzo = new LienzoBitmap(1024, 580);
            _objBresenham = new AlgoritmoBresenham();
            _objDda = new AlgoritmoDda();
            _objProyeccion = new Proyeccion3D(DblDistanciaCamara, 512, 290);
            _objDatosAudio = new DatosAudio();
        }

        public void Inicializar(int intAncho, int intAlto)
        {
            Redimensionar(intAncho, intAlto);
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            _objDatosAudio = objDatosAudio;
            _dblTiempo += dblTiempoDelta;
            _dblAnguloRotacion += DblVelocidadRotacion * dblTiempoDelta;
            _dblAnguloFiguras += (30 + Math.Min(objDatosAudio.FltFrecuenciaDominanteHz, 2000) / 20.0) * dblTiempoDelta;
        }

        // Dibuja el efecto del modo elegido en el lienzo y lo pega en el Graphics
        public void Renderizar(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            if (objParametros.IntAncho != _objLienzo.IntAncho || objParametros.IntAlto != _objLienzo.IntAlto)
            {
                Redimensionar(objParametros.IntAncho, objParametros.IntAlto);
            }

            _objLienzo.Limpiar(objParametros.ClrColorFondo);

            switch (objParametros.ObjModoVisualizacion)
            {
                case ModoVisualizacion.CurvasBezier:
                    DibujarCurva(objParametros, true);
                    break;
                case ModoVisualizacion.BSpline:
                    DibujarCurva(objParametros, false);
                    break;
                case ModoVisualizacion.Wireframe3D:
                    DibujarWireframe(objParametros);
                    break;
            }

            grpLienzo.DrawImageUnscaled(_objLienzo.ObtenerBitmapActualizado(), 0, 0);
        }

        public void ConfigurarCamara(Vector3D objPosicionCamara, Vector3D objObjetivoCamara)
        {
            double dblDx = objPosicionCamara.FltX - objObjetivoCamara.FltX;
            double dblDy = objPosicionCamara.FltY - objObjetivoCamara.FltY;
            double dblDz = objPosicionCamara.FltZ - objObjetivoCamara.FltZ;
            _objProyeccion.DblDistancia = Math.Sqrt(dblDx * dblDx + dblDy * dblDy + dblDz * dblDz);
        }

        public void Redimensionar(int intAncho, int intAlto)
        {
            _objLienzo.Redimensionar(intAncho, intAlto);
            _objProyeccion.DblCentroX = _objLienzo.IntAncho / 2.0;
            _objProyeccion.DblCentroY = _objLienzo.IntAlto / 2.0;
        }

        // Calcula puntos de control que oscilan segun la amplitud, el RMS y las bandas de frecuencia
        public List<PuntoControl> CalcularPuntosControl(int intCantidad, double dblFactorMovimiento)
        {
            List<PuntoControl> lstPuntos = new List<PuntoControl>();
            float[] arrEnergias = { _objDatosAudio.FltEnergiaGraves, _objDatosAudio.FltEnergiaMedios, _objDatosAudio.FltEnergiaAgudos };
            double dblMargen = _objLienzo.IntAncho * 0.1;
            double dblPaso = (_objLienzo.IntAncho - 2 * dblMargen) / (intCantidad - 1);
            double dblAlturaMaxima = _objLienzo.IntAlto * 0.4 * dblFactorMovimiento;
            double dblIntensidad = 0.2 + 0.4 * _objDatosAudio.FltAmplitudPico + 0.4 * _objDatosAudio.FltNivelRms;

            for (int intI = 0; intI < intCantidad; intI++)
            {
                double dblEnergia = 0.3 + 0.7 * arrEnergias[intI % 3];
                double dblOnda = Math.Sin(_dblTiempo * 2 + intI * 1.3);
                double dblX = dblMargen + intI * dblPaso;
                double dblY = _objLienzo.IntAlto / 2.0 + dblAlturaMaxima * dblIntensidad * dblEnergia * dblOnda;
                lstPuntos.Add(new PuntoControl(dblX, dblY));
            }

            return lstPuntos;
        }

        private void DibujarCurva(ParametrosRenderizado objParametros, bool blnEsBezier)
        {
            double dblFactorMovimiento = objParametros.BlnMovimientoReducido ? 0.5 : 1;
            List<PuntoControl> lstPuntosControl = CalcularPuntosControl(blnEsBezier ? 5 : 8, dblFactorMovimiento);
            List<Punto2D> lstCurva = blnEsBezier
                ? new CurvaBezier(lstPuntosControl).GenerarCurva(100)
                : new CurvaBSpline(lstPuntosControl, 3).GenerarCurva(100);

            List<Punto2D> lstPoligonoControl = new List<Punto2D>();
            foreach (PuntoControl objPuntoControl in lstPuntosControl)
            {
                lstPoligonoControl.Add(objPuntoControl.ObjPosicion);
            }

            DibujarPolilinea(lstPoligonoControl, objParametros.ClrColorAcento);
            DibujarPolilinea(lstCurva, objParametros.ClrColorPrimario);
            DibujarPolilinea(CalcularFigura(3, _objLienzo.IntAncho * 0.15, _objLienzo.IntAlto * 0.22, dblFactorMovimiento), objParametros.ClrColorSecundario);
            DibujarPolilinea(CalcularFigura(5, _objLienzo.IntAncho * 0.85, _objLienzo.IntAlto * 0.22, dblFactorMovimiento), objParametros.ClrColorSecundario);
        }

        // Crea un poligono regular cerrado y lo escala, rota y traslada segun el audio con Transformacion2D
        public List<Punto2D> CalcularFigura(int intLados, double dblCentroX, double dblCentroY, double dblFactorMovimiento)
        {
            double dblRadio = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * 0.07;
            List<Punto2D> lstFigura = new List<Punto2D>();

            for (int intI = 0; intI <= intLados; intI++)
            {
                double dblAngulo = 2 * Math.PI * intI / intLados - Math.PI / 2;
                lstFigura.Add(new Punto2D(dblRadio * Math.Cos(dblAngulo), dblRadio * Math.Sin(dblAngulo)));
            }

            double dblIntensidad = 0.4 * _objDatosAudio.FltAmplitudPico + 0.6 * _objDatosAudio.FltNivelRms;
            double dblEscala = 1 + dblIntensidad * dblFactorMovimiento;
            double dblDx = dblRadio * 1.5 * _objDatosAudio.FltEnergiaGraves * Math.Sin(_dblTiempo * 3) * dblFactorMovimiento;
            double dblDy = -dblRadio * _objDatosAudio.FltEnergiaAgudos * dblFactorMovimiento;
            Punto2D objOrigen = new Punto2D(0, 0);

            lstFigura = Transformacion2D.EscalarFigura(lstFigura, dblEscala, dblEscala, objOrigen);
            lstFigura = Transformacion2D.RotarFigura(lstFigura, _dblAnguloFiguras, objOrigen);
            return Transformacion2D.TrasladarFigura(lstFigura, dblCentroX + dblDx, dblCentroY + dblDy);
        }

        // Convierte los puntos al Punto2D de pantalla y los une con DDA
        private void DibujarPolilinea(List<Punto2D> lstPuntos, Color clrColor)
        {
            List<PuntoPantalla> lstPuntosPantalla = new List<PuntoPantalla>();
            foreach (Punto2D objPunto in lstPuntos)
            {
                lstPuntosPantalla.Add(new PuntoPantalla((float)objPunto.DblX, (float)objPunto.DblY));
            }

            _objDda.DibujarPolilinea(_objLienzo, lstPuntosPantalla, clrColor);
        }

        private void DibujarWireframe(ParametrosRenderizado objParametros)
        {
            float fltTamano = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * 0.3f;
            Modelo3D objCubo = Modelo3D.CrearCubo(fltTamano);
            Transformacion3D.RotarModeloX(objCubo, _dblAnguloRotacion * 0.5);
            Transformacion3D.RotarModeloY(objCubo, _dblAnguloRotacion);
            Transformacion3D.TrasladarModelo(objCubo, -fltTamano, 0, 0);
            DibujarModelo(objCubo, objParametros.ClrColorPrimario);

            Modelo3D objPiramide = Modelo3D.CrearPiramide(fltTamano);
            Transformacion3D.RotarModeloY(objPiramide, -_dblAnguloRotacion);
            Transformacion3D.TrasladarModelo(objPiramide, fltTamano, 0, 0);
            DibujarModelo(objPiramide, objParametros.ClrColorSecundario);
        }

        // Proyecta los vertices del modelo y dibuja con Bresenham las aristas visibles
        private void DibujarModelo(Modelo3D objModelo, Color clrColor)
        {
            List<PuntoPantalla> lstProyectados = new List<PuntoPantalla>();
            List<bool> lstVisibles = new List<bool>();

            foreach (Vector3D objVertice in objModelo.LstVertices)
            {
                bool blnVisible = _objProyeccion.Proyectar(objVertice, out Punto2D objPunto);
                lstProyectados.Add(new PuntoPantalla((float)objPunto.DblX, (float)objPunto.DblY));
                lstVisibles.Add(blnVisible);
            }

            List<(int IntIndiceInicio, int IntIndiceFin)> lstAristas = new List<(int IntIndiceInicio, int IntIndiceFin)>();
            foreach (Arista objArista in objModelo.LstAristas)
            {
                if (lstVisibles[objArista.IntIndiceInicio] && lstVisibles[objArista.IntIndiceFin])
                {
                    lstAristas.Add((objArista.IntIndiceInicio, objArista.IntIndiceFin));
                }
            }

            _objBresenham.DibujarAristasMalla(_objLienzo, lstProyectados, lstAristas, clrColor);
        }

        public void Dispose()
        {
            _objLienzo.Dispose();
        }
    }
}
