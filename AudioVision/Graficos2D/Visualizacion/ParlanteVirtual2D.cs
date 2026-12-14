using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Relleno;
using AudioVision.Modelo;

namespace AudioVision.Graficos2D.Visualizacion
{
    /// <summary>
    /// Define la banda de frecuencia asignada a cada parlante virtual.
    /// </summary>
    public enum RolFrecuenciaParlante
    {
        GravesIzquierdo = 0,
        MediosAgudosDerecho = 1
    }

    /// <summary>
    /// Representa un parlante virtual construido con algoritmos propios de polígonos, círculos, elipses, líneas y Flood Fill.
    /// </summary>
    public class ParlanteVirtual2D
    {
        private readonly RolFrecuenciaParlante _objRolFrecuencia;
        private int _intX;
        private int _intY;
        private int _intAncho;
        private int _intAlto;

        private int _intRadioConoBase;
        private int _intRadioElipseXBase;
        private int _intRadioElipseYBase;
        private float _fltEnergiaSuavizada;

        public int IntRadioConoActual { get; private set; }
        public int IntRadioElipseXActual { get; private set; }
        public int IntRadioElipseYActual { get; private set; }
        public float FltIntensidadActual { get; protected set; }

        public ParlanteVirtual2D(int intX, int intY, int intAncho, int intAlto, RolFrecuenciaParlante objRolFrecuencia = RolFrecuenciaParlante.GravesIzquierdo)
        {
            _objRolFrecuencia = objRolFrecuencia;
            ConfigurarDimensiones(intX, intY, intAncho, intAlto);
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            ArgumentNullException.ThrowIfNull(objDatosAudio);

            float fltFactorSuavizado = Math.Clamp((float)(dblTiempoDelta * 14.0), 0.15f, 1.0f);

            if (_objRolFrecuencia == RolFrecuenciaParlante.GravesIzquierdo)
            {
                float fltGraves = Math.Clamp(objDatosAudio.FltEnergiaGraves, 0f, 1.5f);
                _fltEnergiaSuavizada += (fltGraves - _fltEnergiaSuavizada) * fltFactorSuavizado;
                FltIntensidadActual = _fltEnergiaSuavizada;

                float fltEscalaCono = 1.0f + (_fltEnergiaSuavizada * 0.34f);
                float fltEscalaElipseX = 1.0f + (_fltEnergiaSuavizada * 0.28f);
                float fltEscalaElipseY = 1.0f - (_fltEnergiaSuavizada * 0.14f);
                AplicarDeformacionMembranas(fltEscalaCono, fltEscalaElipseX, fltEscalaElipseY);
            }
            else
            {
                float fltMedios = Math.Clamp(objDatosAudio.FltEnergiaMedios, 0f, 1.5f);
                float fltAgudos = Math.Clamp(objDatosAudio.FltEnergiaAgudos, 0f, 1.5f);
                float fltCombinado = (fltMedios * 0.5f) + (fltAgudos * 0.5f);
                _fltEnergiaSuavizada += (fltCombinado - _fltEnergiaSuavizada) * fltFactorSuavizado;
                FltIntensidadActual = _fltEnergiaSuavizada;

                float fltEscalaCono = 1.0f + (fltMedios * 0.26f);
                float fltEscalaElipseX = 1.0f - (fltAgudos * 0.12f);
                float fltEscalaElipseY = 1.0f + (fltAgudos * 0.42f);
                AplicarDeformacionMembranas(fltEscalaCono, fltEscalaElipseX, fltEscalaElipseY);
            }
        }

        public void ConfigurarDimensiones(int intX, int intY, int intAncho, int intAlto)
        {
            _intX = intX;
            _intY = intY;
            _intAncho = Math.Max(60, intAncho);
            _intAlto = Math.Max(100, intAlto);

            int intMenorDimension = Math.Min(_intAncho, _intAlto);
            _intRadioConoBase = Math.Max(16, (int)(intMenorDimension * 0.28f));
            _intRadioElipseXBase = Math.Max(14, (int)(_intAncho * 0.26f));
            _intRadioElipseYBase = Math.Max(8, (int)(_intAlto * 0.085f));

            IntRadioConoActual = _intRadioConoBase;
            IntRadioElipseXActual = _intRadioElipseXBase;
            IntRadioElipseYActual = _intRadioElipseYBase;
        }

        protected void AplicarDeformacionMembranas(float fltEscalaCono, float fltEscalaElipseX, float fltEscalaElipseY)
        {
            int intMaxRadioCono = Math.Max(16, (_intAncho / 2) - 14);
            int intMaxElipseX = Math.Max(12, (_intAncho / 2) - 18);
            int intMaxElipseY = Math.Max(8, (int)(_intAlto * 0.14f));

            IntRadioConoActual = Math.Clamp((int)MathF.Round(_intRadioConoBase * fltEscalaCono), 12, intMaxRadioCono);
            IntRadioElipseXActual = Math.Clamp((int)MathF.Round(_intRadioElipseXBase * fltEscalaElipseX), 10, intMaxElipseX);
            IntRadioElipseYActual = Math.Clamp((int)MathF.Round(_intRadioElipseYBase * fltEscalaElipseY), 6, intMaxElipseY);
        }

        public void Dibujar(
            LienzoBitmap objLienzo,
            ConstructorPoligonos2D objPoligonos,
            AlgoritmoBresenham objBresenham,
            AlgoritmoCirculoPuntoMedio objCirculos,
            AlgoritmoElipsePuntoMedio objElipses,
            AlgoritmoFloodFill objRelleno,
            Color clrColorPrimario,
            Color clrColorSecundario)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objPoligonos);
            ArgumentNullException.ThrowIfNull(objBresenham);
            ArgumentNullException.ThrowIfNull(objCirculos);
            ArgumentNullException.ThrowIfNull(objElipses);
            ArgumentNullException.ThrowIfNull(objRelleno);

            Color clrBordeGabinete = clrColorPrimario;
            Color clrFondoGabinete = Color.FromArgb(30, 32, 44);
            Color clrSuspension = Color.FromArgb(46, 50, 68);
            Color clrCono = Color.FromArgb(22, 24, 34);
            Color clrDomo = clrColorSecundario;

            // 1. Gabinete octagonal biselado (capa exterior)
            int intBisel = Math.Max(8, Math.Min(_intAncho, _intAlto) / 10);
            int intDer = _intX + _intAncho - 1;
            int intInf = _intY + _intAlto - 1;

            Poligono2D objGabinete = new Poligono2D(clrBordeGabinete, clrFondoGabinete, blnCerrado: true);
            objGabinete.AgregarVertice(_intX + intBisel, _intY);
            objGabinete.AgregarVertice(intDer - intBisel, _intY);
            objGabinete.AgregarVertice(intDer, _intY + intBisel);
            objGabinete.AgregarVertice(intDer, intInf - intBisel);
            objGabinete.AgregarVertice(intDer - intBisel, intInf);
            objGabinete.AgregarVertice(_intX + intBisel, intInf);
            objGabinete.AgregarVertice(_intX, intInf - intBisel);
            objGabinete.AgregarVertice(_intX, _intY + intBisel);

            objPoligonos.DibujarPoligono(objLienzo, objGabinete);

            int intCentroX = _intX + (_intAncho / 2);
            int intCentroGabineteY = _intY + (_intAlto / 2);
            objRelleno.RellenarFiguraCerrada(objLienzo, intCentroX, intCentroGabineteY, clrFondoGabinete, clrBordeGabinete);

            // 2. Membrana elíptica superior (tweeter / radiador pasivo)
            int intCentroElipseY = _intY + (int)(_intAlto * 0.25f);
            objElipses.DibujarElipse(
                objLienzo,
                intCentroX,
                intCentroElipseY,
                IntRadioElipseXActual + 4,
                IntRadioElipseYActual + 3,
                clrColorPrimario);
            objRelleno.RellenarFiguraCerrada(objLienzo, intCentroX, intCentroElipseY, clrSuspension, clrColorPrimario);

            objElipses.DibujarElipse(
                objLienzo,
                intCentroX,
                intCentroElipseY,
                IntRadioElipseXActual,
                IntRadioElipseYActual,
                clrColorSecundario);
            objRelleno.RellenarFiguraCerrada(objLienzo, intCentroX, intCentroElipseY, clrCono, clrColorSecundario);

            // 3. Membrana circular inferior (woofer principal: anillo -> cono -> domo)
            int intCentroWooferY = _intY + (int)(_intAlto * 0.66f);
            int intRadioAnillo = IntRadioConoActual + 6;
            int intRadioDomo = Math.Max(6, IntRadioConoActual / 3);

            objCirculos.DibujarCirculo(objLienzo, intCentroX, intCentroWooferY, intRadioAnillo, clrColorPrimario);
            objRelleno.RellenarFiguraCerrada(objLienzo, intCentroX, intCentroWooferY, clrSuspension, clrColorPrimario);

            objCirculos.DibujarCirculo(objLienzo, intCentroX, intCentroWooferY, IntRadioConoActual, clrColorSecundario);
            objRelleno.RellenarFiguraCerrada(objLienzo, intCentroX, intCentroWooferY, clrCono, clrColorSecundario);

            objCirculos.DibujarCirculo(objLienzo, intCentroX, intCentroWooferY, intRadioDomo, clrColorPrimario);
            objRelleno.RellenarFiguraCerrada(objLienzo, intCentroX, intCentroWooferY, clrDomo, clrColorPrimario);

            // 4. Detalles posteriores al relleno (tornillos y líneas acústicas con Bresenham)
            int intMargenTornillo = intBisel + 6;
            int intRadioTornillo = 3;
            objCirculos.DibujarCirculo(objLienzo, _intX + intMargenTornillo, _intY + intMargenTornillo, intRadioTornillo, clrColorPrimario);
            objCirculos.DibujarCirculo(objLienzo, intDer - intMargenTornillo, _intY + intMargenTornillo, intRadioTornillo, clrColorPrimario);
            objCirculos.DibujarCirculo(objLienzo, _intX + intMargenTornillo, intInf - intMargenTornillo, intRadioTornillo, clrColorPrimario);
            objCirculos.DibujarCirculo(objLienzo, intDer - intMargenTornillo, intInf - intMargenTornillo, intRadioTornillo, clrColorPrimario);

            int intYLineaDivisoria = _intY + (int)(_intAlto * 0.41f);
            objBresenham.DibujarLinea(objLienzo, _intX + 12, intYLineaDivisoria, intDer - 12, intYLineaDivisoria, clrColorPrimario);
        }
    }
}
