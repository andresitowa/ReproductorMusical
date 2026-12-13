# Curvas y gráficos 3D

## Clases y responsabilidades

- `Punto2D` (`AudioVision/Modelo/Entidades`): representa una coordenada bidimensional.
- `PuntoControl` (`AudioVision/Modelo/Entidades`): almacena la posición editable y selección de un punto de curva.
- `Arista` (`AudioVision/Modelo/Entidades`): conecta dos vértices 3D mediante sus índices.
- `CurvaBezier` (`AudioVision/Modelo/Curvas`): calcula puntos de una curva a partir de sus puntos de control y bases de Bernstein.
- `CurvaBSpline` (`AudioVision/Modelo/Curvas`): calcula una B-Spline usando un vector de nodos y funciones base recursivas.
- `Transformacion2D` (`AudioVision/Modelo/Graficos3D`): traslada, rota y escala puntos o figuras bidimensionales.
- `Modelo3D` (`AudioVision/Modelo/Graficos3D`): mantiene vértices y aristas y crea cubos y pirámides.
- `Transformacion3D` (`AudioVision/Modelo/Graficos3D`): traslada, rota en X/Y/Z y escala vértices o modelos.
- `Proyeccion3D` (`AudioVision/Modelo/Graficos3D`): determina visibilidad y proyecta vértices 3D en el plano 2D.
- `Visualizador3D` (`AudioVision/Modelo/Graficos3D`): anima y representa curvas y modelos wireframe en el lienzo.
- `PruebasCurvaBezier` (`AudioVision/Pruebas`): comprueba puntos, bases y muestreo de curvas Bézier.
- `PruebasCurvaBSpline` (`AudioVision/Pruebas`): comprueba nodos, funciones base, continuidad y edición de B-Splines.
- `PruebasTransformaciones2D` (`AudioVision/Pruebas`): verifica traslaciones, rotaciones y escalas 2D.
- `PruebasTransformaciones3D` (`AudioVision/Pruebas`): verifica modelos, traslaciones, rotaciones y escalas 3D.
- `PruebasPerspectivaAnimaciones` (`AudioVision/Pruebas`): verifica perspectiva, curvas, límites y animación ligada al audio.

## Ecuaciones

### Curvas

- **Bézier:** `B(t) = Σ[i=0..n] C(n,i) · t^i · (1−t)^(n−i) · P_i`, con `0 ≤ t ≤ 1`.
- **B-Spline:** se usa un vector de nodos uniforme abierto, con `grado + 1` ceros al inicio, `grado + 1` unos al final e interiores uniformemente espaciados.
- **Cox-de Boor, grado cero:** `N(i,0)(t) = 1` si `t_i ≤ t < t_(i+1)`; en otro caso, `0` (el extremo final se asigna a la última base).
- **Cox-de Boor, grado k:** `N(i,k)(t) = [(t−t_i)/(t_(i+k)−t_i)] · N(i,k−1)(t) + [(t_(i+k+1)−t)/(t_(i+k+1)−t_(i+1))] · N(i+1,k−1)(t)`. Cada término cuyo denominador es cero vale `0`.

### Transformaciones

- **Traslación 2D:** `x' = x + dx`, `y' = y + dy`.
- **Rotación 2D:** `x' = x cos θ − y sin θ`, `y' = x sin θ + y cos θ`.
- **Escala 2D:** `x' = sx · x`, `y' = sy · y`.
- **Respecto a un punto `(cx, cy)`:** se traslada el punto de referencia al origen, se aplica la transformación y se traslada de vuelta; para escala, `x' = cx + sx(x−cx)`, `y' = cy + sy(y−cy)`.
- **Rotación 3D:** el ángulo `θ` se recibe en grados y se convierte a radianes con `θ = grados · π / 180`.
- **Eje X:** `x' = x`; `y' = y cos θ − z sin θ`; `z' = y sin θ + z cos θ`.
- **Eje Y:** `x' = x cos θ + z sin θ`; `y' = y`; `z' = −x sin θ + z cos θ`.
- **Eje Z:** `x' = x cos θ − y sin θ`; `y' = x sin θ + y cos θ`; `z' = z`.
- **Escala 3D:** `x' = sx · x`, `y' = sy · y`, `z' = sz · z`.

### Proyección perspectiva

- `x' = x · d / (z + d) + centroX`; `y' = y · d / (z + d) + centroY`.
- Un vértice es visible solo si `z + d > 0.0001`; así se evita dividir cerca del plano de la cámara.

## Visualización y audio

- **Modo `CurvasBezier`:** genera una curva Bézier de 5 puntos de control; dibuja el polígono de control, la curva, un triángulo y un pentágono.
- **Modo `BSpline`:** genera una B-Spline de grado 3 con 8 puntos de control; dibuja el polígono de control, la curva, un triángulo y un pentágono.
- En ambos modos, el RMS y la amplitud pico controlan la intensidad del movimiento vertical; las energías de graves, medios y agudos modulan los puntos de control. El tiempo anima la onda.
- Los polígonos se escalan con amplitud pico/RMS, rotan con la frecuencia dominante (limitada a 2000 Hz) y se desplazan: graves modulan el desplazamiento horizontal y agudos el vertical.
- **Modo `Wireframe3D`:** genera un cubo y una pirámide. Graves escalan el cubo; medios escalan la pirámide y agudos su altura y oscilación en Z. RMS acerca ambos modelos y amplitud pico los desplaza verticalmente.
- La rotación del cubo depende del ángulo animado por RMS y graves; la pirámide gira en Y en sentido opuesto y oscila en Z con los agudos.
- El movimiento reducido usa un factor `0.5` en lugar de `1` para reducir la amplitud de las animaciones.
- Las curvas y figuras se rasterizan como polilíneas con `AlgoritmoDda`; las aristas visibles de los modelos se dibujan con `AlgoritmoBresenham`, ambos sobre `LienzoBitmap`.

## Integración en la vista

`AudioVision/Vista/FrmPrincipal.cs` crea `new Visualizador3D()` y lo registra en `ControladorPrincipal`, en lugar del `VisualizadorSimulado3D` temporal. El controlador lo usa en los modos `CurvasBezier` (tecla 4), `BSpline` (selector de efectos) y `Wireframe3D` (tecla 5); en los demás modos se mantiene el visualizador 2D.
