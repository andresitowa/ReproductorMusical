namespace AudioVision.Modelo.Entidades
{
    /// <summary>
    /// Representa la conexión entre dos vértices de un modelo 3D mediante sus índices.
    /// </summary>
    public struct Arista
    {
        public int IntIndiceInicio { get; set; }
        public int IntIndiceFin { get; set; }

        public Arista(int intIndiceInicio, int intIndiceFin)
        {
            IntIndiceInicio = intIndiceInicio;
            IntIndiceFin = intIndiceFin;
        }
    }
}
