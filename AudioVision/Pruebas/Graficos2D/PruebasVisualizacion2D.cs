using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Recorte;
using AudioVision.Graficos2D.Relleno;
using AudioVision.Graficos2D.Visualizacion;
using AudioVision.Modelo;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas integrales de sincronización de audio simulado, recorte estricto y contrato IVisualizador2D.
    /// </summary>
    public static class PruebasVisualizacion2D
    {
        public static void EjecutarTodas()
        {
            ProbarSincronizacionAnillosPorFrecuencia();
            ProbarLimitesRecorteOndaYEspectro();
            ProbarLimitesRecorteEfectosGeometricos();
            ProbarCicloCompletoVisualizadorYMetodosEsteban();
        }

        private static void ProbarSincronizacionAnillosPorFrecuencia()
        {
            using VisualizadorGraficos2D objVisualizador = new VisualizadorGraficos2D();
            objVisualizador.Inicializar(1024, 580);

            // Estado inicial en silencio
            objVisualizador.Actualizar(SimuladorDatosAudio2D.CrearSilencio(), 0.2);
            int intRadioGravesBase = objVisualizador.IntRadioAnilloGraves;
            int intRadioMediosBase = objVisualizador.IntRadioAnilloMedios;
            int intRadioAgudosBase = objVisualizador.IntRadioAnilloAgudos;
            int intElipseYBase = objVisualizador.IntRadioElipseYActual;

            // Pulso de graves: debe expandir el anillo de graves
            objVisualizador.Actualizar(SimuladorDatosAudio2D.CrearPulsoGraves(1.0f), 0.2);
            AsercionesGraficos2D.VerificarVerdadero(
                objVisualizador.IntRadioAnilloGraves > intRadioGravesBase,
                "Anillo de graves debe expandir su radio ante energía de graves");

            // Pulso de medios/agudos: debe expandir anillos de medios, agudos y la elipse Y
            objVisualizador.Actualizar(SimuladorDatosAudio2D.CrearPulsoMediosAgudos(1.0f, 1.0f), 0.2);
            AsercionesGraficos2D.VerificarVerdadero(
                objVisualizador.IntRadioAnilloMedios > intRadioMediosBase,
                "Anillo de medios debe expandir su radio ante energía de medios");
            AsercionesGraficos2D.VerificarVerdadero(
                objVisualizador.IntRadioAnilloAgudos > intRadioAgudosBase,
                "Anillo de agudos debe expandir su radio ante energía de agudos");
            AsercionesGraficos2D.VerificarVerdadero(
                objVisualizador.IntRadioElipseYActual > intElipseYBase,
                "Elipse envolvente debe expandir su radio Y ante energía de agudos");
        }

        private static void ProbarLimitesRecorteOndaYEspectro()
        {
            Color clrFondo = Color.FromArgb(18, 18, 24);
            DatosAudio objExtremos = SimuladorDatosAudio2D.CrearDatosSobrecargadosExtremos();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(40, 30, 260, 150);

            // 1. Verificar recorte estricto de forma de onda DDA con muestras de ±3.5
            using (LienzoBitmap objLienzoOnda = new LienzoBitmap(300, 200))
            {
                objLienzoOnda.Limpiar(clrFondo);
                RenderizadorOndaDda objOnda = new RenderizadorOndaDda();
                objOnda.Dibujar(
                    objLienzoOnda,
                    objVentana,
                    objExtremos,
                    new AlgoritmoDda(),
                    new ConstructorPoligonos2D(),
                    new RecortadorCohenSutherland(),
                    Color.Cyan,
                    Color.SteelBlue);

                VerificarCeroPixelesFueraDeVentana(objLienzoOnda, objVentana, clrFondo, "RenderizadorOndaDda");
            }

            // 2. Verificar recorte estricto de espectro FFT con magnitudes de 4.0
            using (LienzoBitmap objLienzoEspectro = new LienzoBitmap(300, 200))
            {
                objLienzoEspectro.Limpiar(clrFondo);
                RenderizadorEspectro2D objEspectro = new RenderizadorEspectro2D(14);
                objEspectro.Actualizar(objExtremos, 0.1);
                objEspectro.Dibujar(
                    objLienzoEspectro,
                    objVentana,
                    new ConstructorPoligonos2D(),
                    new AlgoritmoBresenham(),
                    new AlgoritmoFloodFill(),
                    new RecortadorCohenSutherland(),
                    new RecortadorSutherlandHodgman(),
                    Color.Cyan,
                    Color.DeepPink,
                    Color.SteelBlue);

                VerificarCeroPixelesFueraDeVentana(objLienzoEspectro, objVentana, clrFondo, "RenderizadorEspectro2D");
            }
        }

        private static void ProbarLimitesRecorteEfectosGeometricos()
        {
            Color clrFondo = Color.FromArgb(18, 18, 24);
            VentanaRecorte2D objVentana = new VentanaRecorte2D(50, 40, 230, 140);
            DatosAudio objExtremos = SimuladorDatosAudio2D.CrearDatosSobrecargadosExtremos();

            using VisualizadorGraficos2D objVisualizador = new VisualizadorGraficos2D();
            using LienzoBitmap objLienzo = new LienzoBitmap(300, 200);
            objLienzo.Limpiar(clrFondo);

            objVisualizador.DibujarEfectosGeometricosRecortados(
                objLienzo,
                objVentana,
                objExtremos,
                Color.Cyan,
                Color.HotPink);

            VerificarCeroPixelesFueraDeVentana(objLienzo, objVentana, clrFondo, "EfectosGeometricosRecortados");
        }

        private static void ProbarCicloCompletoVisualizadorYMetodosEsteban()
        {
            using VisualizadorGraficos2D objVisualizador = new VisualizadorGraficos2D();
            objVisualizador.Inicializar(900, 520);
            objVisualizador.Actualizar(SimuladorDatosAudio2D.CrearCuadroMusicalCompleto(1.25), 0.016);

            using Bitmap objDestino = new Bitmap(900, 520);
            using Graphics grpLienzo = Graphics.FromImage(objDestino);
            ParametrosRenderizado objParametros = new ParametrosRenderizado
            {
                IntAncho = 900,
                IntAlto = 520,
                DblTiempoDelta = 0.016
            };

            objVisualizador.Dibujar(grpLienzo, objParametros);

            // Verificar que métodos reutilizables para Esteban dibujan correctamente
            using LienzoBitmap objLienzoEsteban = new LienzoBitmap(200, 200);
            objLienzoEsteban.Limpiar(Color.Black);
            VentanaRecorte2D objVentana = new VentanaRecorte2D(10, 10, 190, 190);

            int intPixCurva = objVisualizador.DibujarPolilineaCurvaDda(
                objLienzoEsteban,
                new List<Punto2D> { new Punto2D(0, 100), new Punto2D(100, 20), new Punto2D(200, 100) },
                Color.Lime,
                objVentana);

            int intPixMalla = objVisualizador.DibujarAristasObjeto3D(
                objLienzoEsteban,
                new List<PointF> { new PointF(40, 40), new PointF(160, 40), new PointF(160, 160), new PointF(40, 160) },
                new List<(int, int)> { (0, 1), (1, 2), (2, 3), (3, 0) },
                Color.Yellow,
                objVentana);

            AsercionesGraficos2D.VerificarVerdadero(intPixCurva > 50, "Método reutilizable de curva DDA para Esteban");
            AsercionesGraficos2D.VerificarVerdadero(intPixMalla > 200, "Método reutilizable de aristas 3D para Esteban");
        }

        private static void VerificarCeroPixelesFueraDeVentana(
            LienzoBitmap objLienzo,
            VentanaRecorte2D objVentana,
            Color clrFondo,
            string strComponente)
        {
            int intFondoArgb = clrFondo.ToArgb();

            for (int intY = 0; intY < objLienzo.IntAlto; intY++)
            {
                for (int intX = 0; intX < objLienzo.IntAncho; intX++)
                {
                    if (objVentana.ContienePunto(intX, intY))
                    {
                        continue;
                    }

                    int intActual = objLienzo.ObtenerColorArgb(intX, intY);
                    AsercionesGraficos2D.VerificarIgual(
                        intFondoArgb,
                        intActual,
                        $"{strComponente} no debe dibujar fuera de la ventana en ({intX}, {intY})");
                }
            }
        }
    }
}
