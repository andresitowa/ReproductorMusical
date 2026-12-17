# Curvas y gráficos 3D

## Clases y responsabilidades

- `Punto2D` (`AudioVision/Modelo/Entidades`): representa una coordenada bidimensional.
- `PuntoControl` (`AudioVision/Modelo/Entidades`): almacena la posición editable y selección de un punto de curva.
- `Arista` (`AudioVision/Modelo/Entidades`): conecta dos vértices 3D mediante sus índices.
- `CurvaBezier` (`AudioVision/Modelo/Curvas`): calcula puntos de una curva a partir de sus puntos de control y bases de Bernstein.
- `CurvaBSpline` (`AudioVision/Modelo/Curvas`): calcula una B-Spline usando un vector de nodos y funciones base recursivas.
- `Transformacion2D` (`AudioVision/Modelo/Graficos3D`): traslada, rota y escala puntos o figuras bidimensionales.
- `Modelo3D` (`AudioVision/Modelo/Graficos3D`): mantiene vértices y aristas y construye modelos de cubo, pirámide, octaedro y prisma hexagonal.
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

## Visualización reactiva de 3 bandas y profundidad (*Depth Cueing*)

- **Envolvente *Attack/Release* y detector de *beat*:** `Visualizador3D.Actualizar(...)` aplica ataque rápido y caída suave independiente para Graves, Medios y Agudos, además de detección de golpe de graves (*onset*).
- **Modos `CurvasBezier` y `BSpline` (3 cintas reales por banda):** generan hasta 3 curvas simultáneas (controlado por `IntCapasCurva`, de 1 a 3; Bézier de 6 puntos de control o B-Spline cúbica de grado 3 con 9 puntos de control) cuyos nodos leen directamente los rangos reales del espectro FFT: **Graves** (35–250 Hz, cinta primaria amplia con pulso de *beat*), **Medios** (250–2500 Hz, cinta central melódica) y **Agudos** (2.5–16 kHz, cinta superior ágil). Cuando `BlnMostrarPoligonoControl` está activo, dibuja el polígono guía de la cinta central (Medios) con `AlgoritmoDda` y sus nodos con `AlgoritmoCirculoPuntoMedio`.
- **Modo `Wireframe3D`:**
  - **Trío 3 Bandas (`TipoFigura3D.DobleSolido`, mostrado como «Trío 3 Bandas» en la UI):** `CrearModelosWireframe` compone tres sólidos independientes sincronizados por banda (reemplazando el esquema anterior de solo dos figuras): **Cubo** a la izquierda (escala y pulso con **Graves**), **Octaedro** al centro (rotación fluida con **Medios**) y **Pirámide** a la derecha (estiramiento vertical e inclinación en Z con **Agudos**). Los tres comparten salto vertical por `FltAmplitudPico` y acercamiento en Z por `FltNivelRms`.
  - **Figura individual (`Cubo`, `Piramide`, `Octaedro`, `PrismaHexagonal`):** renderiza **3 envolventes concéntricas** de la figura elegida (núcleo interior = Graves, capa media contra-rotatoria = Medios, halo exterior = Agudos).
  - ***Depth Cueing* con Bresenham:** cada arista visible interpola su intensidad hacia el color de fondo (hasta un 48%) según su profundidad promedio $Z$ cuando el fondo es opaco, aportando sensación tridimensional limpia sin perder el trazado 100% entero de `AlgoritmoBresenham` sobre `LienzoBitmap`.
  - **Fusión 2D + 3D (`RenderizarSuperpuesto`):** renderiza el modelo 3D sobre fondo transparente para integrarse en tiempo real sobre la escena 2D en el modo `Combinado`.

## Integración en la vista

`AudioVision/Vista/FrmPrincipal.cs` crea `new Visualizador3D()` y lo registra en `ControladorPrincipal`, en lugar del `VisualizadorSimulado3D` temporal. El controlador lo usa en los modos `CurvasBezier` (tecla `4`), `BSpline` (tecla `5`), `Wireframe3D` (tecla `6`) y en la capa superpuesta de `Combinado` (tecla `7`, mediante `RenderizarSuperpuesto`); en los demás modos se mantiene el visualizador 2D. Desde el panel **Estudio** se puede elegir la figura 3D (`Trío 3 Bandas`, `Cubo`, `Piramide`, `Octaedro` o `PrismaHexagonal`) y ajustar `FltFactorPerspectiva`, `FltEscalaVisual`, `FltVelocidadAnimacion` y `BlnMostrarPoligonoControl`.
