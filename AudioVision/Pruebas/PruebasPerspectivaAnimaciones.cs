using AudioVision.Modelo;
using AudioVision.Modelo.Curvas;
using AudioVision.Modelo.Entidades;
using AudioVision.Modelo.Graficos3D;

namespace AudioVision.Pruebas
{
    public class PruebasPerspectivaAnimaciones
    {
        private const double DblTolerancia = 0.001;

        // Ejecuta las pruebas de perspectiva, curvas y animaciones.
        public List<string> EjecutarPruebas()
        {
            List<string> lstResultados = new List<string>();
            lstResultados.Add(Reportar("Proyeccion del origen en el centro", ProbarProyeccionCentro()));
            lstResultados.Add(Reportar("Proyeccion de punto sin profundidad", ProbarProyeccionSinProfundidad()));
            lstResultados.Add(Reportar("La perspectiva reduce puntos lejanos", ProbarProyeccionLejana()));
            lstResultados.Add(Reportar("Proyeccion no divide por cero", ProbarProyeccionDivisionPorCero()));
            lstResultados.Add(Reportar("Puntos detras de la camara no se proyectan", ProbarProyeccionDetrasCamara()));
            lstResultados.Add(Reportar("Punto cercano a la camara es visible", ProbarVisibilidadCercana()));
            lstResultados.Add(Reportar("Angulo de rotacion avanza sin audio", ProbarRotacionSinAudio()));
            lstResultados.Add(Reportar("Audio aumenta el angulo de rotacion", ProbarRotacionConAudio()));
            lstResultados.Add(Reportar("Frecuencia dominante limita el angulo de figuras", ProbarAnguloFigurasLimitado()));
            lstResultados.Add(Reportar("El audio modifica puntos de control", ProbarPuntosControlConAudio()));
            lstResultados.Add(Reportar("Puntos de control permanecen dentro del lienzo", ProbarPuntosControlDentroLienzo()));
            lstResultados.Add(Reportar("Movimiento reducido disminuye desplazamiento a la mitad", ProbarMovimientoReducido()));
            lstResultados.Add(Reportar("Figura triangular cerrada y valida", ProbarFiguraTriangular()));
            lstResultados.Add(Reportar("Wireframe contiene cubo y piramide", ProbarModelosWireframe()));
            lstResultados.Add(Reportar("Vertices del wireframe son visibles y validos", ProbarVerticesWireframeVisibles()));
            lstResultados.Add(Reportar("Curva B-Spline genera puntos validos", ProbarCurvaBSplineValida()));
            return lstResultados;
        }

        private string Reportar(string strNombre, bool blnResultado)
        {
            return (blnResultado ? "[OK] " : "[FALLO] ") + strNombre;
        }

        private bool SonIguales(double dblValor, double dblEsperado)
        {
            return Math.Abs(dblValor - dblEsperado) < DblTolerancia;
        }

        private bool SonIguales(Punto2D objPunto, double dblX, double dblY)
        {
            return SonIguales(objPunto.DblX, dblX) && SonIguales(objPunto.DblY, dblY);
        }

        private bool ProbarProyeccionCentro()
        {
            Proyeccion3D objProyeccion = new Proyeccion3D(500, 400, 300);
            bool blnVisible = objProyeccion.Proyectar(new Vector3D(0, 0, 0), out Punto2D objPunto);
            return blnVisible && SonIguales(objPunto, 400, 300);
        }

        private bool ProbarProyeccionSinProfundidad()
        {
            Proyeccion3D objProyeccion = new Proyeccion3D(500, 400, 300);
            bool blnVisible = objProyeccion.Proyectar(new Vector3D(100, 50, 0), out Punto2D objPunto);
            return blnVisible && SonIguales(objPunto, 500, 350);
        }

        private bool ProbarProyeccionLejana()
        {
            Proyeccion3D objProyeccion = new Proyeccion3D(500, 400, 300);
            bool blnVisible = objProyeccion.Proyectar(new Vector3D(100, 0, 500), out Punto2D objPunto);
            return blnVisible && SonIguales(objPunto, 450, 300);
        }

        private bool ProbarProyeccionDivisionPorCero()
        {
            Proyeccion3D objProyeccion = new Proyeccion3D(500, 400, 300);
            return !objProyeccion.Proyectar(new Vector3D(0, 0, -500), out Punto2D _);
        }

        private bool ProbarProyeccionDetrasCamara()
        {
            Proyeccion3D objProyeccion = new Proyeccion3D(500, 400, 300);
            return !objProyeccion.Proyectar(new Vector3D(0, 0, -600), out Punto2D _);
        }

        private bool ProbarVisibilidadCercana()
        {
            Proyeccion3D objProyeccion = new Proyeccion3D(500, 400, 300);
            return objProyeccion.EsVisible(new Vector3D(0, 0, -499));
        }

        private bool ProbarRotacionSinAudio()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                objVisualizador.Actualizar(new DatosAudio(), 1);
                return SonIguales(objVisualizador.DblAnguloRotacion, 30);
            }
        }

        private bool ProbarRotacionConAudio()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                DatosAudio objDatosAudio = new DatosAudio
                {
                    FltNivelRms = 1,
                    FltEnergiaGraves = 1
                };
                objVisualizador.Actualizar(objDatosAudio, 1);
                return SonIguales(objVisualizador.DblAnguloRotacion, 210);
            }
        }

        private bool ProbarAnguloFigurasLimitado()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                DatosAudio objDatosAudio = new DatosAudio { FltFrecuenciaDominanteHz = 20000 };
                objVisualizador.Actualizar(objDatosAudio, 1);
                return SonIguales(objVisualizador.DblAnguloFiguras, 130);
            }
        }

        private bool ProbarPuntosControlConAudio()
        {
            using (Visualizador3D objVisualizadorSilencio = new Visualizador3D())
            using (Visualizador3D objVisualizadorAudio = new Visualizador3D())
            {
                objVisualizadorSilencio.Inicializar(800, 500);
                objVisualizadorAudio.Inicializar(800, 500);

                DatosAudio objAudioSilencio = new DatosAudio();
                DatosAudio objAudioCompleto = new DatosAudio
                {
                    FltAmplitudPico = 1,
                    FltNivelRms = 1,
                    FltEnergiaGraves = 1,
                    FltEnergiaMedios = 1,
                    FltEnergiaAgudos = 1,
                    FltFrecuenciaDominanteHz = 1
                };
                objVisualizadorSilencio.Actualizar(objAudioSilencio, 0.5);
                objVisualizadorAudio.Actualizar(objAudioCompleto, 0.5);

                List<PuntoControl> lstPuntosSilencio = objVisualizadorSilencio.CalcularPuntosControl(5, 1);
                List<PuntoControl> lstPuntosAudio = objVisualizadorAudio.CalcularPuntosControl(5, 1);
                for (int intI = 0; intI < lstPuntosSilencio.Count; intI++)
                {
                    if (!SonIguales(lstPuntosSilencio[intI].ObjPosicion.DblY, lstPuntosAudio[intI].ObjPosicion.DblY))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        private bool ProbarPuntosControlDentroLienzo()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                DatosAudio objDatosAudio = new DatosAudio
                {
                    FltAmplitudPico = 1,
                    FltNivelRms = 1,
                    FltEnergiaGraves = 1,
                    FltEnergiaMedios = 1,
                    FltEnergiaAgudos = 1,
                    FltFrecuenciaDominanteHz = 1
                };

                for (int intI = 0; intI < 300; intI++)
                {
                    objVisualizador.Actualizar(objDatosAudio, 1.0 / 60);
                }

                List<PuntoControl> lstPuntos = objVisualizador.CalcularPuntosControl(8, 1);
                foreach (PuntoControl objPunto in lstPuntos)
                {
                    double dblX = objPunto.ObjPosicion.DblX;
                    double dblY = objPunto.ObjPosicion.DblY;
                    if (double.IsNaN(dblX) || double.IsNaN(dblY) ||
                        dblX < 0 || dblX > 800 || dblY < 0 || dblY > 500)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        private bool ProbarMovimientoReducido()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                DatosAudio objDatosAudio = new DatosAudio
                {
                    FltAmplitudPico = 1,
                    FltNivelRms = 1,
                    FltEnergiaGraves = 1,
                    FltEnergiaMedios = 1,
                    FltEnergiaAgudos = 1,
                    FltFrecuenciaDominanteHz = 1
                };
                objVisualizador.Actualizar(objDatosAudio, 0.5);

                List<PuntoControl> lstPuntosNormal = objVisualizador.CalcularPuntosControl(5, 1);
                List<PuntoControl> lstPuntosReducidos = objVisualizador.CalcularPuntosControl(5, 0.5);
                for (int intI = 0; intI < lstPuntosNormal.Count; intI++)
                {
                    double dblDesplazamientoNormal = Math.Abs(lstPuntosNormal[intI].ObjPosicion.DblY - 250);
                    double dblDesplazamientoReducido = Math.Abs(lstPuntosReducidos[intI].ObjPosicion.DblY - 250);
                    if (!SonIguales(dblDesplazamientoReducido, dblDesplazamientoNormal * 0.5))
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        private bool ProbarFiguraTriangular()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                List<Punto2D> lstPuntos = objVisualizador.CalcularFigura(3, 100, 100, 1);
                if (lstPuntos.Count != 4 ||
                    !SonIguales(lstPuntos[0], lstPuntos[lstPuntos.Count - 1].DblX, lstPuntos[lstPuntos.Count - 1].DblY))
                {
                    return false;
                }

                foreach (Punto2D objPunto in lstPuntos)
                {
                    if (double.IsNaN(objPunto.DblX) || double.IsNaN(objPunto.DblY))
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        private bool ProbarModelosWireframe()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                List<Modelo3D> lstModelos = objVisualizador.CrearModelosWireframe(1);
                return lstModelos.Count == 2 &&
                       lstModelos[0].LstVertices.Count == 8 &&
                       lstModelos[1].LstVertices.Count == 5;
            }
        }

        private bool ProbarVerticesWireframeVisibles()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                DatosAudio objDatosAudio = new DatosAudio
                {
                    FltAmplitudPico = 1,
                    FltNivelRms = 1,
                    FltEnergiaGraves = 1,
                    FltEnergiaMedios = 1,
                    FltEnergiaAgudos = 1,
                    FltFrecuenciaDominanteHz = 1
                };

                for (int intI = 0; intI < 400; intI++)
                {
                    objVisualizador.Actualizar(objDatosAudio, 1.0 / 60);
                }

                List<Modelo3D> lstModelos = objVisualizador.CrearModelosWireframe(1);
                foreach (Modelo3D objModelo in lstModelos)
                {
                    foreach (Vector3D objVertice in objModelo.LstVertices)
                    {
                        if (float.IsNaN(objVertice.FltX) || float.IsNaN(objVertice.FltY) ||
                            float.IsNaN(objVertice.FltZ) || !objVisualizador.ObjProyeccion.EsVisible(objVertice))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }

        private bool ProbarCurvaBSplineValida()
        {
            using (Visualizador3D objVisualizador = new Visualizador3D())
            {
                objVisualizador.Inicializar(800, 500);
                List<PuntoControl> lstPuntosControl = objVisualizador.CalcularPuntosControl(8, 1);
                List<Punto2D> lstPuntos = new CurvaBSpline(lstPuntosControl, 3).GenerarCurva(100);
                if (lstPuntos.Count != 101)
                {
                    return false;
                }

                foreach (Punto2D objPunto in lstPuntos)
                {
                    if (double.IsNaN(objPunto.DblX) || double.IsNaN(objPunto.DblY))
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }
}
