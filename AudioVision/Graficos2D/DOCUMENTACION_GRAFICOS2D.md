# Documentación Técnica — Módulo de Computación Gráfica 2D (`AudioVision.Graficos2D`)

**Autor:** Joseph Adriano Gallardo Yupa (`jagallardo9@espe.edu.ec`)  
**Institución:** Universidad de las Fuerzas Armadas ESPE  
**Rama de desarrollo:** `feature/joseph-graficos2d`  
**Estándares:** C# (.NET 10 WinForms), Arquitectura MVC, POO, Notación Húngara en Español y rasterización manual mediante manipulación directa de píxeles en `Bitmap`.

---

## 1. Arquitectura y Organización de Clases

El módulo está organizado en cinco subespacios de nombres desacoplados del módulo de audio (Andrés) y del módulo 3D (Esteban):

| Carpeta / Namespace | Clases | Responsabilidad |
| :--- | :--- | :--- |
| `AudioVision.Graficos2D.Entidades` | `Punto2D`, `Linea2D`, `Circulo2D`, `Elipse2D`, `Poligono2D`, `VentanaRecorte2D` | Entidades geométricas bidimensionales propias del módulo 2D. |
| `AudioVision.Graficos2D.Rasterizacion` | `LienzoBitmap`, `AlgoritmoDda`, `AlgoritmoBresenham`, `AlgoritmoCirculoPuntoMedio`, `AlgoritmoElipsePuntoMedio`, `ConstructorPoligonos2D` | Buffer de píxeles en `Bitmap` (`LockBits` + `Marshal.Copy`) y algoritmos de rasterización de primitivas. |
| `AudioVision.Graficos2D.Relleno` | `AlgoritmoFloodFill` | Relleno iterativo por inundación (4-conexo) usando `Stack<(int, int)>`. |
| `AudioVision.Graficos2D.Recorte` | `RecortadorCohenSutherland`, `RecortadorSutherlandHodgman` | Recorte de segmentos de recta y recorte de polígonos contra ventanas rectangulares. |
| `AudioVision.Graficos2D.Visualizacion` | `RenderizadorOndaDda`, `RenderizadorEspectro2D`, `VisualizadorGraficos2D` | Forma de onda a ancho completo, espectro FFT, aros de pulso concéntricos por banda y efectos geométricos recortados (`IVisualizador2D`). |
| `AudioVision.Pruebas.Graficos2D` | `AsercionesGraficos2D`, `SimuladorDatosAudio2D`, `PruebasDda`, `PruebasBresenham`, `PruebasCirculosElipses`, `PruebasFloodFill`, `PruebasCohenSutherland`, `PruebasSutherlandHodgman`, `PruebasVisualizacion2D`, `EjecutorPruebasGraficos2D` | Validación unitaria e integral con datos simulados. |

---

## 2. Manipulación Directa de Píxeles (`LienzoBitmap`)

`LienzoBitmap` mantiene un arreglo unidimensional `int[] _arrPixeles` (`Format32bppArgb`) de tamaño `IntAncho * IntAlto`.

- **`EstablecerPixel(intX, intY, clrColor)`**: valida `0 <= intX < IntAncho` y `0 <= intY < IntAlto`, y escribe en `_arrPixeles[(intY * IntAncho) + intX]`.
- **`ObtenerPixel(intX, intY)`**: valida límites y retorna el color almacenado en el arreglo.
- **`AtenuarHaciaFondo(clrFondo, fltFactor)`**: interpola directamente el búfer de píxeles hacia el color de fondo activo (claro u oscuro) para generar estelas suaves opcionales sin residuos grises.
- **`ObtenerBitmapActualizado()`**: sincroniza el arreglo con el `Bitmap` de GDI+ mediante `LockBits` y `Marshal.Copy`.
- El único punto donde se usa `System.Drawing.Graphics` es `grpLienzo.DrawImageUnscaled(_objLienzo.ObtenerBitmapActualizado(), 0, 0)` dentro de `VisualizadorGraficos2D.Dibujar(...)` para mostrar el `Bitmap` ya rasterizado en el panel de Windows Forms.

---

## 3. Fórmulas y Procedimientos de los Algoritmos Implementados

### 3.1. Algoritmo DDA (`AlgoritmoDda`)
1. Calcular desplazamientos:
   - $\Delta x = x_1 - x_0$
   - $\Delta y = y_1 - y_0$
2. Determinar pasos: $\text{pasos} = \max(|\Delta x|, |\Delta y|)$. Si $\text{pasos} = 0$, se pinta únicamente $(x_0, y_0)$.
3. Calcular incrementos:
   - $\text{inc}_x = \frac{\Delta x}{\text{pasos}}$
   - $\text{inc}_y = \frac{\Delta y}{\text{pasos}}$
4. Iterar $k = 0 \dots \text{pasos}$, redondeando $(x, y)$ con `MathF.Round` y avanzando $x \leftarrow x + \text{inc}_x$, $y \leftarrow y + \text{inc}_y$.

### 3.2. Algoritmo de Bresenham (`AlgoritmoBresenham`)
Implementado con aritmética 100% entera para los 8 octantes:
1. $\Delta x = |x_1 - x_0|$, $\Delta y = |y_1 - y_0|$.
2. Direcciones de paso: $s_x = \text{signo}(x_1 - x_0)$, $s_y = \text{signo}(y_1 - y_0)$.
3. Error inicial: $e = \Delta x - \Delta y$.
4. En cada paso se pinta $(x, y)$ y se evalúa $e_2 = 2e$:
   - Si $e_2 > -\Delta y$: $e \leftarrow e - \Delta y$, $x \leftarrow x + s_x$.
   - Si $e_2 < \Delta x$: $e \leftarrow e + \Delta x$, $y \leftarrow y + s_y$.

### 3.3. Punto Medio para Círculos (`AlgoritmoCirculoPuntoMedio`)
1. Inicia en $(x, y) = (0, r)$ con parámetro de decisión entero $p_0 = 1 - r$.
2. Mientras $x < y$:
   - $x \leftarrow x + 1$.
   - Si $p < 0$: $p \leftarrow p + 2x + 1$.
   - En caso contrario: $y \leftarrow y - 1$ y $p \leftarrow p + 2(x - y) + 1$.
3. En cada iteración se trazan los 8 puntos simétricos respecto al centro $(c_x, c_y)$:
   $(c_x \pm x, c_y \pm y)$ y $(c_x \pm y, c_y \pm x)$.

### 3.4. Punto Medio para Elipses (`AlgoritmoElipsePuntoMedio`)
Se divide el primer cuadrante en dos regiones usando parámetros de decisión en punto flotante (`double`) para evitar desbordamiento entero en $r_x^2$ y $r_y^2$:
- **Región 1** ($2r_y^2 x < 2r_x^2 y$): inicia en $(0, r_y)$ con $p_1 = r_y^2 - r_x^2 r_y + \frac{1}{4}r_x^2$.
- **Región 2** ($y \ge 0$): continúa con $p_2 = r_y^2(x + 0.5)^2 + r_x^2(y - 1)^2 - r_x^2 r_y^2$.
- En cada punto $(x, y)$ se aplica simetría de 4 puntos: $(c_x \pm x, c_y \pm y)$.

### 3.5. Flood Fill Iterativo (`AlgoritmoFloodFill`)
- Evita recursión (sin riesgo de `StackOverflowException`) utilizando `Stack<(int IntX, int IntY)>`.
- Si la semilla está fuera de límites o su color ya coincide con el color de relleno (o el de borde en `RellenarFiguraCerrada`), retorna `0` inmediatamente.
- Pinta el píxel en el instante previo a apilarlo, garantizando que cada píxel sea procesado como máximo una vez.

### 3.6. Recorte de Líneas Cohen-Sutherland (`RecortadorCohenSutherland`)
Codifica cada extremo con 4 bits de región respecto a $[X_{\min}, X_{\max}] \times [Y_{\min}, Y_{\max}]$:
- Bit 0 (`1`): Izquierda ($x < X_{\min}$)
- Bit 1 (`2`): Derecha ($x > X_{\max}$)
- Bit 2 (`4`): Inferior ($y > Y_{\max}$)
- Bit 3 (`8`): Superior ($y < Y_{\min}$)

Aceptación trivial si $(c_0 \mid c_1) = 0$; rechazo trivial si $(c_0 \land c_1) \neq 0$; en otro caso calcula la intersección con el borde violado y repite.

### 3.7. Recorte de Polígonos Sutherland-Hodgman (`RecortadorSutherlandHodgman`)
Procesa secuencialmente la lista de vértices contra los 4 bordes (`Izquierdo`, `Derecho`, `Superior`, `Inferior`), aplicando las cuatro transiciones de cada arista (`Dentro→Dentro`, `Dentro→Fuera`, `Fuera→Dentro`, `Fuera→Fuera`) y calculando la intersección lineal exacta con el borde activo.

---

## 4. Mapa de Aplicación Reactiva por 3 Bandas (Graves, Medios y Agudos)

| Elemento Visual | Algoritmos Aplicados y Separación por Bandas |
| :--- | :--- |
| **Geometría 2D — Núcleo Orbital de 3 Bandas (`ModoVisualizacion.Figuras`)** | **Graves:** núcleo interior con `AlgoritmoCirculoPuntoMedio` + `AlgoritmoFloodFill` y anillo de onda expansiva por detección de *beat*. **Medios:** anillo intermedio, espectro radial de 24 rayos (`AlgoritmoBresenham` + `RecortadorCohenSutherland`) y hexágono rotatorio (`RecortadorSutherlandHodgman`). **Agudos:** elipse envolvente (`AlgoritmoElipsePuntoMedio`), diamante interior contra-rotatorio y 12 destellos radiales exteriores. |
| **Forma de onda triple estabilizada (`ModoVisualizacion.Onda`)** | Estabilización por cruce ascendente por cero (*oscilloscope trigger*) y **3 trazos simultáneos** con `AlgoritmoDda` + `RecortadorCohenSutherland`: envolvente paso-bajos (**Graves**), señal principal estabilizada (**Medios**) y componente de detalle de alta frecuencia (**Agudos**). |
| **Espectro FFT logarítmico musical (`ModoVisualizacion.Espectro`)** | Agrupación logarítmica por octavas ($35\text{ Hz} \to 16\text{ kHz}$), envolvente *Attack/Release*, `16/24/32/48` barras dinámicas en modo clásico o espejo simétrico, separación cromática en **3 zonas (Graves \| Medios \| Agudos)** con `ConstructorPoligonos2D`, `RecortadorSutherlandHodgman`, `AlgoritmoFloodFill` e indicadores de pico con `AlgoritmoBresenham` + `RecortadorCohenSutherland`. |
| **Fusión 2D + 3D (`ModoVisualizacion.Combinado`)** | Combina la onda triple superior y el espectro logarítmico inferior en `VisualizadorGraficos2D` con la superposición transparente en perspectiva del `Visualizador3D`. |

---

## 5. Métodos Reutilizables para Integración con el Equipo

### Para Esteban (Módulo 3D y Curvas)
La clase `VisualizadorGraficos2D` expone métodos públicos listos para dibujar curvas paramétricas y mallas 3D proyectadas sobre `LienzoBitmap` con recorte opcional:
- `DibujarSegmentoCurvaDda(objLienzo, ptoInicio, ptoFin, clrColor, objVentana)`
- `DibujarPolilineaCurvaDda(objLienzo, lstPuntosCurva, clrColor, objVentana)`
- `DibujarAristasObjeto3D(objLienzo, lstVerticesProyectados, lstAristas, clrColor, objVentana)` (con sobrecarga para `IReadOnlyList<PointF>`).

### Para Andrés (Controlador MVC)
Para activar este visualizador en `ControladorPrincipal`, basta con registrar una instancia de `VisualizadorGraficos2D`:
```csharp
_objControlador.RegistrarVisualizador2D(new VisualizadorGraficos2D());
```
