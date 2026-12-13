# Documentación de Diseño UI/UX y Accesibilidad — AudioVision

**Responsable:** Andrés  
**Rama:** `feature/andres-audio`  
**Arquitectura:** MVC (Vista: `FrmPrincipal` / `FrmPrincipal.Designer.cs`, Controlador: `ControladorPrincipal`)

---

## 1. Concepto Visual: Equipo de Sonido Digital

La interfaz simula un equipo de sonido digital original de tema oscuro organizado en tres zonas claras:
1. **Encabezado superior (`pnlEncabezado`):** marca `AUDIOVISION`, nombre de pista cargada con truncado automático (`AutoEllipsis`) e indicador real de rendimiento (`FPS`).
2. **Zona central (`tlpEquipoSonido`):**
   - **Parlante izquierdo (`pnlParlanteIzquierdo`):** reacciona a energía de graves (20–250 Hz).
   - **Unidad central (`pnlUnidadCentral` + `picVisualizador`):** lienzo `Bitmap` mostrado en un `PictureBox` para los módulos gráficos 2D y 3D.
   - **Parlante derecho (`pnlParlanteDerecho`):** reacciona a energía de medios y agudos.
3. **Consola inferior (`pnlBarraInferior`):** barra de progreso interactiva con tiempo actual/total, controles multimedia con iconografía y texto, selectores de efecto y paleta en tiempo real, modo de movimiento reducido y barra de estado contextual.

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

- **Contraste WCAG 2.1:** Las 4 paletas (`Neón Cian`, `Ámbar Estudio`, `Esmeralda Pulso` y `Alto Contraste` en `PaletaEstilos.cs`) son verificadas automáticamente mediante `CalcularRazonContraste`: ≥ 4.5:1 para texto normal y ≥ 3.0:1 para encabezados/acentos.
- **No dependencia exclusiva del color:** Todos los estados y botones combinan iconos Unicode y etiquetas descriptivas.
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

- **Pruebas automatizadas (`AudioVision.Pruebas`):** 13 pruebas aprobadas cubriendo procesamiento de audio, flujos de usuario UX, contraste WCAG, `AccessibleName` y resoluciones `1024x768`, `1280x720` y `1920x1080`.
- **Pendiente de prueba manual:** Escucha auditiva en tarjeta de sonido física con archivos MP3 reales y validación visual integrada con los visualizadores finales de Joseph (2D) y Esteban (3D).
