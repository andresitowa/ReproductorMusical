using AudioVision.Graficos2D.Rasterizacion;

namespace AudioVision.Graficos2D.Relleno
{
    /// <summary>
    /// Implementa el algoritmo de relleno por inundación (Flood Fill) de forma iterativa usando una pila explícita.
    /// </summary>
    public class AlgoritmoFloodFill
    {
        public int Rellenar(LienzoBitmap objLienzo, int intSemillaX, int intSemillaY, Color clrRelleno)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);

            if (!objLienzo.EstaDentroLimites(intSemillaX, intSemillaY))
            {
                return 0;
            }

            int intColorObjetivo = objLienzo.ObtenerColorArgb(intSemillaX, intSemillaY);
            int intColorNuevo = clrRelleno.ToArgb();

            if (intColorObjetivo == intColorNuevo)
            {
                return 0;
            }

            Stack<(int IntX, int IntY)> objPila = new Stack<(int IntX, int IntY)>();
            objLienzo.EstablecerColorArgb(intSemillaX, intSemillaY, intColorNuevo);
            objPila.Push((intSemillaX, intSemillaY));

            int intPixelesRellenados = 0;

            while (objPila.Count > 0)
            {
                (int intX, int intY) = objPila.Pop();
                intPixelesRellenados++;

                IntentarApilarVecino(objLienzo, objPila, intX + 1, intY, intColorObjetivo, intColorNuevo);
                IntentarApilarVecino(objLienzo, objPila, intX - 1, intY, intColorObjetivo, intColorNuevo);
                IntentarApilarVecino(objLienzo, objPila, intX, intY + 1, intColorObjetivo, intColorNuevo);
                IntentarApilarVecino(objLienzo, objPila, intX, intY - 1, intColorObjetivo, intColorNuevo);
            }

            return intPixelesRellenados;
        }

        public int RellenarFiguraCerrada(
            LienzoBitmap objLienzo,
            int intSemillaX,
            int intSemillaY,
            Color clrRelleno,
            Color clrBorde)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);

            if (!objLienzo.EstaDentroLimites(intSemillaX, intSemillaY))
            {
                return 0;
            }

            int intColorSemilla = objLienzo.ObtenerColorArgb(intSemillaX, intSemillaY);
            if (intColorSemilla == clrBorde.ToArgb() || intColorSemilla == clrRelleno.ToArgb())
            {
                return 0;
            }

            return Rellenar(objLienzo, intSemillaX, intSemillaY, clrRelleno);
        }

        private static void IntentarApilarVecino(
            LienzoBitmap objLienzo,
            Stack<(int IntX, int IntY)> objPila,
            int intX,
            int intY,
            int intColorObjetivo,
            int intColorNuevo)
        {
            if (!objLienzo.EstaDentroLimites(intX, intY))
            {
                return;
            }

            if (objLienzo.ObtenerColorArgb(intX, intY) != intColorObjetivo)
            {
                return;
            }

            // Se pinta antes de apilar para evitar insertar el mismo píxel varias veces.
            objLienzo.EstablecerColorArgb(intX, intY, intColorNuevo);
            objPila.Push((intX, intY));
        }
    }
}
