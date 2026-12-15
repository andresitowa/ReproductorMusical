# Documentación de Diseño UI/UX y Accesibilidad — AudioVision

**Responsable:** Andrés  
**Rama:** `feature/andres-audio`  
**Arquitectura:** MVC (Vista: `FrmPrincipal` / `FrmPrincipal.Designer.cs`, Controlador: `ControladorPrincipal`)

---

## 1. Concepto Visual: Reproductor Retro de Consola

La interfaz adopta un estilo retro de reproductor digital de tema oscuro organizado en tres zonas claras con marcos redondeados:
1. **Pantalla LCD superior (`pnlEncabezado`):** contenedor de fondo casi negro con borde primario y tipografía monoespaciada (`Consolas`) que muestra `AUDIOVISION`, el nombre de pista cargada con truncado automático (`AutoEllipsis`), el tiempo en formato `00:00 / 00:00`, la nota musical dominante y su frecuencia (`lblNotaDominante` mediante `ConversorNotaMusical`) y el indicador real de rendimiento (`FPS`).
2. **Zona central (`tlpEquipoSonido`):**
   - **Panel izquierdo (`pnlParlanteIzquierdo`):** medidor VU/LED vertical independiente de **GRAVES** (20–250 Hz) renderizado a mano en `int[]` + `LockBits` mediante `RenderizadorBandasRetro` (24 segmentos LED, marca de pico y mini espectro de banda).
   - **Unidad central (`pnlUnidadCentral` + `picVisualizador`):** lienzo `Bitmap` principal (64%–72% del ancho) para los módulos gráficos 2D y 3D.
   - **Panel derecho (`pnlParlanteDerecho`):** dos medidores VU/LED verticales independientes lado a lado para **MEDIOS** (250–2000 Hz) y **AGUDOS** (2–20 kHz), sin promediar sus energías.
3. **Consola inferior (`pnlBarraInferior`):** deslizador retro de progreso a todo lo ancho (`DeslizadorRetro`), botones redondos con acabado cromo/vidrio (`BotonRetro`, con botón central grande de Reproducir e iconos vectoriales), control de volumen retro, selectores desplegables oscuros (`OwnerDrawFixed`) de efecto y paleta en tiempo real, casilla plana de movimiento reducido y barra de estado con píldora LED (`lblEstado`) y mensajes contextuales.

---

## 2. Decisiones de UI/UX y Heurísticas de Nielsen

| Principio / Heurística | Implementación en AudioVision |
| :--- | :--- |
| **Visibilidad del estado del sistema** | 7 estados explícitos (`SinArchivo`, `Cargado`, `Reproduciendo`, `Pausado`, `Detenido`, `Finalizado`, `Error`) con icono + texto + color, tiempo actual/total y medidor de FPS. |
| **Control y libertad del usuario** | Cambio de efecto visual y paleta en tiempo real sin interrumpir la música; arrastrar/soltar archivos MP3/WAV; búsqueda interactiva en la barra de progreso. |
| **Prevención de errores** | Habilitación/deshabilitación contextual de botones según estado; validación de extensiones antes de cargar. |
| **Ayuda para reconocer y recuperarse de errores** | Mensajes claros en `lblMensajeContextual` sin diálogos `MessageBox` intrusivos. |
| **Flexibilidad y eficiencia de uso** | Atajos de teclado completos: `Ctrl+O` abrir, `Espacio` reproducir/pausar, `Ctrl+S` detener, `M` silencio, `↑/↓` volumen, `←/→` posición (±5 s), `1`–`5` modos principales. |

---

## 3. Accesibilidad, Contraste y Adaptabilidad

- **Contraste WCAG 2.1:** Las 5 paletas (`Retro Cromo` por defecto, `Neón Cian`, `Ámbar Estudio`, `Esmeralda Pulso` y `Alto Contraste` en `PaletaEstilos.cs`) son verificadas automáticamente mediante `CalcularRazonContraste`: ≥ 4.5:1 para texto normal y ≥ 3.0:1 para encabezados/acentos.
- **No dependencia exclusiva del color:** Todos los estados combinan punto LED, icono/texto descriptivo y color; los botones vectoriales retro incluyen `ToolTip` y `AccessibleName` completos.
- **Navegación por teclado y lectores de pantalla:** `TabIndex` secuencial (`0` a `9`), resaltado de borde en `Enter`/`Leave`, `ToolTip` y `AccessibleName`/`AccessibleDescription` en todos los controles interactivos.
- **Movimiento reducido:** `chkMovimientoReducido` reduce la frecuencia de actualización a ~30 FPS (`33 ms`), aplica suavizado exponencial en los indicadores y envía `BlnMovimientoReducido = true` en `ParametrosRenderizado`.
- **Resoluciones y DPI:** Configurado con `AutoScaleMode.Dpi`, `<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>`, `MinimumSize = (960, 640)`, `TableLayoutPanel` y `FlowLayoutPanel`. Verificado sin superposiciones en `1024x768`, `1280x720` y `1920x1080`.

---

## 4. Rendimiento y Optimización

- Reutilización de un único `Bitmap` (`Format32bppPArgb`) redimensionado solo cuando cambia el tamaño de `picVisualizador`.
- Reutilización de la instancia `ParametrosRenderizado` para evitar asignaciones en cada fotograma.
- Protección contra reentrada en el ciclo de temporizador (`_blnRenderizando`), doble búfer habilitado y adaptación automática del intervalo si los FPS bajan de 24 sin interrumpir el audio.

---

## 5. Pruebas Ejecutadas y Limitaciones Conocidas

- **Pruebas automatizadas (`AudioVision.Pruebas`):** 13 pruebas aprobadas cubriendo procesamiento de audio, flujos de usuario UX, contraste WCAG de los 5 temas, `AccessibleName` y resoluciones `1024x768`, `1280x720` y `1920x1080`.
- **Integración visual verificada:** Conectados los visualizadores finales de Joseph (2D con aros por banda, onda y espectro a ancho completo) y Esteban (3D con Bézier, B-Spline y Wireframe).
