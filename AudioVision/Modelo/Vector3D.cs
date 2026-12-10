namespace AudioVision.Modelo
{
    /// <summary>
    /// Representa un punto o vector en el espacio tridimensional.
    /// </summary>
    public struct Vector3D
    {
        public float FltX { get; set; }
        public float FltY { get; set; }
        public float FltZ { get; set; }

        public Vector3D(float fltX, float fltY, float fltZ)
        {
            FltX = fltX;
            FltY = fltY;
            FltZ = fltZ;
        }
    }
}
