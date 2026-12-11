using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Recorte;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas unitarias de recorte de segmentos mediante el algoritmo Cohen-Sutherland.
    /// </summary>
    public static class PruebasCohenSutherland
    {
        public static void EjecutarTodas()
        {
            ProbarCodigosRegion();
            ProbarLineaCompletamenteVisible();
            ProbarLineasCompletamenteExteriores();
            ProbarLineasParcialmenteVisibles();
        }

        private static void ProbarCodigosRegion()
        {
            RecortadorCohenSutherland objRecortador = new RecortadorCohenSutherland();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(10, 20, 100, 80);

            AsercionesGraficos2D.VerificarIgual(RecortadorCohenSutherland.IntCodigoDentro, objRecortador.CalcularCodigoRegion(50, 50, objVentana), "Centro");
            AsercionesGraficos2D.VerificarIgual(RecortadorCohenSutherland.IntCodigoIzquierda, objRecortador.CalcularCodigoRegion(5, 50, objVentana), "Izquierda");
            AsercionesGraficos2D.VerificarIgual(RecortadorCohenSutherland.IntCodigoDerecha, objRecortador.CalcularCodigoRegion(120, 50, objVentana), "Derecha");
            AsercionesGraficos2D.VerificarIgual(RecortadorCohenSutherland.IntCodigoSuperior, objRecortador.CalcularCodigoRegion(50, 10, objVentana), "Superior");
            AsercionesGraficos2D.VerificarIgual(RecortadorCohenSutherland.IntCodigoInferior, objRecortador.CalcularCodigoRegion(50, 90, objVentana), "Inferior");
            AsercionesGraficos2D.VerificarIgual(
                RecortadorCohenSutherland.IntCodigoIzquierda | RecortadorCohenSutherland.IntCodigoSuperior,
                objRecortador.CalcularCodigoRegion(0, 0, objVentana),
                "Esquina superior izquierda");
        }

        private static void ProbarLineaCompletamenteVisible()
        {
            RecortadorCohenSutherland objRecortador = new RecortadorCohenSutherland();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(10, 10, 100, 100);
            Linea2D objLinea = new Linea2D(20, 30, 80, 70, Color.Cyan);

            Linea2D? objRecortada = objRecortador.RecortarLinea(objLinea, objVentana);

            AsercionesGraficos2D.VerificarVerdadero(objRecortada is not null, "Línea interior debe ser aceptada");
            AsercionesGraficos2D.VerificarCercano(20f, objRecortada!.PtoInicio.FltX, 0.01f, "X0 sin cambios");
            AsercionesGraficos2D.VerificarCercano(30f, objRecortada.PtoInicio.FltY, 0.01f, "Y0 sin cambios");
            AsercionesGraficos2D.VerificarCercano(80f, objRecortada.PtoFin.FltX, 0.01f, "X1 sin cambios");
            AsercionesGraficos2D.VerificarCercano(70f, objRecortada.PtoFin.FltY, 0.01f, "Y1 sin cambios");
        }

        private static void ProbarLineasCompletamenteExteriores()
        {
            RecortadorCohenSutherland objRecortador = new RecortadorCohenSutherland();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(10, 10, 100, 100);

            // Rechazo trivial por izquierda
            AsercionesGraficos2D.VerificarVerdadero(
                objRecortador.RecortarLinea(new Linea2D(0, 20, 5, 80, Color.Red), objVentana) is null,
                "Línea completamente a la izquierda debe rechazarse");

            // Rechazo no trivial: diagonal fuera de esquina superior izquierda
            AsercionesGraficos2D.VerificarVerdadero(
                objRecortador.RecortarLinea(new Linea2D(0, 15, 15, 0, Color.Red), objVentana) is null,
                "Diagonal exterior de esquina debe rechazarse");
        }

        private static void ProbarLineasParcialmenteVisibles()
        {
            RecortadorCohenSutherland objRecortador = new RecortadorCohenSutherland();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(10, 10, 100, 100);

            // Segmento horizontal que cruza ambos bordes laterales
            Linea2D? objHorizontal = objRecortador.RecortarLinea(new Linea2D(-20, 50, 220, 50, Color.Lime), objVentana);
            AsercionesGraficos2D.VerificarVerdadero(objHorizontal is not null, "Cruce horizontal debe aceptarse");
            AsercionesGraficos2D.VerificarCercano(10f, objHorizontal!.PtoInicio.FltX, 0.01f, "Recorte borde izquierdo");
            AsercionesGraficos2D.VerificarCercano(100f, objHorizontal.PtoFin.FltX, 0.01f, "Recorte borde derecho");

            // Diagonal y = x desde (-10, -10) hasta (120, 120) -> (10, 10) a (100, 100)
            Linea2D? objDiagonal = objRecortador.RecortarLinea(new Linea2D(-10, -10, 120, 120, Color.Yellow), objVentana);
            AsercionesGraficos2D.VerificarVerdadero(objDiagonal is not null, "Diagonal cruzando ventana debe aceptarse");
            AsercionesGraficos2D.VerificarCercano(10f, objDiagonal!.PtoInicio.FltX, 0.01f, "Diagonal X0");
            AsercionesGraficos2D.VerificarCercano(10f, objDiagonal.PtoInicio.FltY, 0.01f, "Diagonal Y0");
            AsercionesGraficos2D.VerificarCercano(100f, objDiagonal.PtoFin.FltX, 0.01f, "Diagonal X1");
            AsercionesGraficos2D.VerificarCercano(100f, objDiagonal.PtoFin.FltY, 0.01f, "Diagonal Y1");
        }
    }
}
