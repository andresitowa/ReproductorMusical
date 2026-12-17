# Documentación de Diseño UI/UX y Accesibilidad — AudioVision

**Equipo:** Andrés, Joseph y Esteban  
**Arquitectura:** MVC (Vista: `FrmPrincipal` / `FrmPrincipal.Designer.cs`, Controlador: `ControladorPrincipal`)

---

## 1. Concepto Visual: Galería Editorial Minimalista + Dock Inferior

La interfaz sigue una disposición limpia de **Galería + Dock Inferior** con tarjeta principal redondeada, sombra suave multicapa y tema por defecto **`Editorial Claro`** (monocromático de tinta y grafito sobre lienzo técnico claro), además de **6 temas oscuros** seleccionables en tiempo real:

1. **Encabezado superior (`tlpHeader`):**
   - Marca tipográfica `AUDIOVISION` a la izquierda.
   - **Barra segmentada encapsulada (`flpModos`)** en el centro con acceso directo en 1 clic a los **7 modos visuales**: `Fusión`, `Espectro`, `Onda`, `Geometría`, `Bézier`, `B-Spline` y `3D`.
   - Indicadores compactos a la derecha: medidor en vivo de **3 bandas G/M/A** (`IndicadorBandasCompacto`), nota musical dominante + frecuencia (`ConversorNotaMusical`), contador `FPS`, botón de captura PNG (`btnCaptura`, `Ctrl+E`), HUD de telemetría matemática (`btnInfoMath`, `I`), botón del panel Estudio/Lista (`btnStudio`, `P`) y modo inmersivo a pantalla completa (`btnInmersivo`, `F11` / `Esc`).

2. **Galería central (`pnlCentroGaleria`):**
   - **Lienzo protagonista (`picVisualizador`):** área gráfica redondeada que escala limpiamente a cualquier resolución o maximizado de ventana, con retícula técnica opcional de 32 px, HUD matemático superpuesto y tarjeta editorial flotante de carátula ID3 (activable/ocultable haciendo clic sobre el vinilo del dock).
   - **Panel lateral colapsable (`pnlStudio`):** dividido en dos pestañas:
     - **Estudio (`pnlVistaEstudio`):** 4 **Presets rápidos** (*Editorial*, *Bass Club*, *Técnico*, *Noche Neón*), selector de paleta + colores personalizados, 5 deslizadores (`DeslizadorRetro`) con **píldoras de porcentaje en tiempo real** (*Sensibilidad*, *Escala figuras*, *Velocidad*, *Perspectiva 3D*, *Fluidez*), cantidad de barras FFT (`16/24/32/48`), selector de figura 3D (*Trío 3 Bandas*, *Cubo*, *Pirámide*, *Octaedro*, *Prisma Hexagonal*) e interruptores tipo píldora (`InterruptorMinimalista`).
     - **Mi lista (`pnlVistaCola`):** buscador redondeado en forma de cápsula estilo Spotify (`BuscadorCapsula`) con lupa vectorial y botón rápido `×`, filtro de pistas favoritas (`♥`), carga múltiple de archivos o carpetas completas por *drag & drop* y menú contextual (reproducir, alternar favorito, quitar con clic derecho o `Delete`).

3. **Dock inferior de reproducción (`tlpDockInferior`):**
   - **Izquierda (`tlpIzqConVinilo`):** funda cuadrada redondeada con la **carátula embebida ID3** (o monograma editorial de respaldo) y **disco de vinilo giratorio** asomando lateralmente (`RenderizadorVinilo`), acompañado de título (`lblPista`), subtítulo `Artista — Álbum` (`lblArtista`) y estado contextual (`lblEstado` + `lblMensajeContextual`).
   - **Centro (`tlpCentroDock`):** controles vectoriales simétricos (`Repetir` `L`, `Anterior`, `Detener`, `Reproducir`, `Pausar`, `Siguiente`, `Aleatorio` `S`) y barra de progreso interactiva (`trkProgreso`) con actualización de tiempo en vivo durante el arrastre y *tooltip* dinámico `Ir a MM:SS`.
   - **Derecha (`tlpDerDock`):** botón de pista favorita (`btnFavorito`, `F`), silencio (`btnSilencio`, `M`), deslizador de volumen con porcentaje en vivo y botón rápido para abrir/agregar audio (`+`, `Ctrl+O`).

---

## 2. Decisiones de UI/UX y Heurísticas de Nielsen

| Principio / Heurística | Implementación en AudioVision |
| :--- | :--- |
| **Visibilidad del estado del sistema** | 7 estados explícitos (`SinArchivo`, `Cargado`, `Reproduciendo`, `Pausado`, `Detenido`, `Finalizado`, `Error`), giro activo del vinilo, píldoras de porcentaje en vivo, tiempo `MM:SS`, bandas G/M/A y medidor de FPS. |
| **Control y libertad del usuario** | Cambio instantáneo entre los 7 modos, 7 temas, 4 presets y parámetros de Estudio sin interrumpir la reproducción; arrastre de archivos MP3/WAV o carpetas completas; persistencia automática en `%LocalAppData%\AudioVision\preferencias.json` (`GestorPreferencias`). |
| **Consistencia y diseño minimalista** | Jerarquía visual limpia donde las figuras de 3 bandas son protagonistas; controles propios libres de bordes nativos bruscos (`BotonRetro`, `DeslizadorRetro`, `InterruptorMinimalista`, `BuscadorCapsula`). |
| **Prevención y recuperación de errores** | Habilitación contextual de botones según el estado; validación de extensiones y decodificación defensiva de etiquetas ID3; mensajes no intrusivos en `lblMensajeContextual`. |
| **Flexibilidad y eficiencia de uso** | Atajos completos: `Ctrl+O` abrir, `Espacio` play/pausa, `Ctrl+S` detener, `M` silencio, `L` repetir, `S` aleatorio, `F` favorito, `I` telemetría, `P` Estudio/Lista, `Ctrl+E` exportar PNG, `F11`/`Esc` inmersivo, `↑/↓` volumen, `←/→` ±5 s, `1`–`7` modos visuales. |

---

## 3. Accesibilidad, Contraste y Adaptabilidad

- **Contraste WCAG 2.1:** Las **7 paletas** (`Editorial Claro`, `Midnight Mint`, `Neón Violeta`, `Solar Ámbar`, `Esmeralda Matrix`, `Cobalto Futurista` y `Alto Contraste` en `PaletaEstilos.cs`) cumplen razón de contraste verificada por pruebas unitarias: **≥ 4.5:1** en texto principal y secundario sobre paneles y controles, y **≥ 3.0:1** en acentos primarios.
- **Lectores de pantalla y teclado:** Todos los botones, deslizadores, selectores, interruptores y buscador cuentan con `AccessibleName` y `ToolTip` (con retardo calibrado de 650 ms y ocultamiento automático al arrastrar sliders).
- **Movimiento reducido:** `chkMovimientoReducido` adapta el temporizador a ~30 FPS (`33 ms`) y atenúa la amplitud cinética en visualizadores 2D y 3D.
- **Adaptabilidad Multi-DPI y Resoluciones:** Configurado con `AutoScaleMode.Dpi`, `PerMonitorV2`, filas `AutoSize` anti-recorte en escalados 125%/150% y verificación automática sin superposición de controles en **`1024x768`**, **`1280x720`** y **`1920x1080`**.

---

## 4. Pruebas Automatizadas (`AudioVision.Pruebas`)

- **17 pruebas automatizadas aprobadas** (`dotnet test AudioVision.sln` en `Debug` y `Release`), cubriendo:
  - Procesamiento DSP/FFT, ventana Hann, silencio y clasificación de bandas Graves/Medios/Agudos.
  - Contraste WCAG 2.1 en los 7 temas, `AccessibleName` en todos los controles interactivos y diseño libre de solapamientos en `1024x768`, `1280x720` y `1920x1080`.
  - Flujo completo UX, atajos de teclado (`1`–`7`, `M`, `I`, `P`, `S`, `F`, `F11`/`Esc`, `Ctrl+S`), renderizado de las 3 bandas en los 7 modos, persistencia JSON (`GestorPreferencias`) y extracción/renderizado de metadatos y carátula embebida ID3 (`LectorMetadatosId3` + `RenderizadorVinilo`).
