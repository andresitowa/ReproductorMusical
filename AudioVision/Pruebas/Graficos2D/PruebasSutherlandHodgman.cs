using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Recorte;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas unitarias de recorte de polígonos mediante el algoritmo Sutherland-Hodgman.
    /// </summary>
    public static class PruebasSutherlandHodgman
    {
        public static void EjecutarTodas()
        {
            ProbarPoligonoCompletamenteInterior();
            ProbarPoligonoCompletamenteExterior();
            ProbarRectanguloParcialmenteVisible();
            ProbarTrianguloSobresaliente();
            ProbarPoligonoMayorQueVentana();
        }

        private static void ProbarPoligonoCompletamenteInterior()
        {
            RecortadorSutherlandHodgman objRecortador = new RecortadorSutherlandHodgman();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(0, 0, 100, 100);

            Poligono2D objTriangulo = new Poligono2D(Color.Cyan);
            objTriangulo.AgregarVertice(20, 20);
            objTriangulo.AgregarVertice(80, 20);
            objTriangulo.AgregarVertice(50, 70);

            Poligono2D objRecortado = objRecortador.RecortarPoligono(objTriangulo, objVentana);
            AsercionesGraficos2D.VerificarIgual(3, objRecortado.LstVertices.Count, "Polígono interior conserva 3 vértices");
        }

        private static void ProbarPoligonoCompletamenteExterior()
        {
            RecortadorSutherlandHodgman objRecortador = new RecortadorSutherlandHodgman();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(20, 20, 100, 100);

            Poligono2D objExterior = new Poligono2D(Color.Red);
            objExterior.AgregarVertice(0, 0);
            objExterior.AgregarVertice(15, 0);
            objExterior.AgregarVertice(15, 15);
            objExterior.AgregarVertice(0, 15);

            Poligono2D objRecortado = objRecortador.RecortarPoligono(objExterior, objVentana);
            AsercionesGraficos2D.VerificarIgual(0, objRecortado.LstVertices.Count, "Polígono exterior debe quedar vacío");
        }

        private static void ProbarRectanguloParcialmenteVisible()
        {
            RecortadorSutherlandHodgman objRecortador = new RecortadorSutherlandHodgman();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(20, 20, 100, 100);

            Poligono2D objRect = new Poligono2D(Color.Lime);
            objRect.AgregarVertice(0, 0);
            objRect.AgregarVertice(50, 0);
            objRect.AgregarVertice(50, 50);
            objRect.AgregarVertice(0, 50);

            Poligono2D objRecortado = objRecortador.RecortarPoligono(objRect, objVentana);
            AsercionesGraficos2D.VerificarIgual(4, objRecortado.LstVertices.Count, "Intersección de rectángulos produce 4 vértices");

            foreach (Punto2D ptoVertice in objRecortado.LstVertices)
            {
                AsercionesGraficos2D.VerificarVerdadero(
                    objVentana.ContienePunto(ptoVertice.FltX, ptoVertice.FltY),
                    $"Vértice recortado ({ptoVertice.FltX}, {ptoVertice.FltY}) debe quedar dentro de la ventana");
            }
        }

        private static void ProbarTrianguloSobresaliente()
        {
            RecortadorSutherlandHodgman objRecortador = new RecortadorSutherlandHodgman();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(10, 10, 90, 90);

            // Base dentro y pico sobresaliendo por arriba (y = -10) -> se convierte en trapecio de 4 vértices
            Poligono2D objTriangulo = new Poligono2D(Color.Yellow);
            objTriangulo.AgregarVertice(30, 50);
            objTriangulo.AgregarVertice(70, 50);
            objTriangulo.AgregarVertice(50, -10);

            Poligono2D objRecortado = objRecortador.RecortarPoligono(objTriangulo, objVentana);
            AsercionesGraficos2D.VerificarIgual(4, objRecortado.LstVertices.Count, "Triángulo recortado en borde superior debe tener 4 vértices");

            foreach (Punto2D ptoVertice in objRecortado.LstVertices)
            {
                AsercionesGraficos2D.VerificarVerdadero(
                    objVentana.ContienePunto(ptoVertice.FltX, ptoVertice.FltY),
                    "Todos los vértices del trapecio deben quedar dentro de la ventana");
            }
        }

        private static void ProbarPoligonoMayorQueVentana()
        {
            RecortadorSutherlandHodgman objRecortador = new RecortadorSutherlandHodgman();
            VentanaRecorte2D objVentana = new VentanaRecorte2D(25, 25, 75, 75);

            Poligono2D objGrande = new Poligono2D(Color.Orange);
            objGrande.AgregarVertice(0, 0);
            objGrande.AgregarVertice(150, 0);
            objGrande.AgregarVertice(150, 150);
            objGrande.AgregarVertice(0, 150);

            Poligono2D objRecortado = objRecortador.RecortarPoligono(objGrande, objVentana);
            AsercionesGraficos2D.VerificarIgual(4, objRecortado.LstVertices.Count, "Polígono mayor que ventana debe recortarse a 4 esquinas");

            foreach (Punto2D ptoVertice in objRecortado.LstVertices)
            {
                AsercionesGraficos2D.VerificarVerdadero(
                    objVentana.ContienePunto(ptoVertice.FltX, ptoVertice.FltY),
                    "Esquina recortada dentro de ventana");
            }
        }
    }
}
