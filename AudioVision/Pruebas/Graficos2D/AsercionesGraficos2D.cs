namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Utilidades simples de aserción para validar algoritmos y visualizaciones del módulo 2D.
    /// </summary>
    public static class AsercionesGraficos2D
    {
        public static void VerificarVerdadero(bool blnCondicion, string strMensaje)
        {
            if (!blnCondicion)
            {
                throw new InvalidOperationException($"Aserción fallida: {strMensaje}");
            }
        }

        public static void VerificarIgual<T>(T objEsperado, T objActual, string strMensaje)
        {
            if (!EqualityComparer<T>.Default.Equals(objEsperado, objActual))
            {
                throw new InvalidOperationException(
                    $"Aserción fallida ({strMensaje}): esperado '{objEsperado}', actual '{objActual}'.");
            }
        }

        public static void VerificarCercano(float fltEsperado, float fltActual, float fltTolerancia, string strMensaje)
        {
            if (MathF.Abs(fltEsperado - fltActual) > fltTolerancia)
            {
                throw new InvalidOperationException(
                    $"Aserción fallida ({strMensaje}): esperado {fltEsperado} ± {fltTolerancia}, actual {fltActual}.");
            }
        }
    }
}
