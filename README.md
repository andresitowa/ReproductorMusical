<div align="center">

# 🎵 AudioVision
### Reproductor Musical + Visualizador Gráfico 2D y 3D en Tiempo Real

<p>
  <img src="https://img.shields.io/badge/.NET-10_LTS-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10 LTS" />
  <img src="https://img.shields.io/badge/C%23-WinForms-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# WinForms" />
  <img src="https://img.shields.io/badge/Audio-NAudio_3.3-FF6F00?style=for-the-badge&logo=audiomack&logoColor=white" alt="NAudio" />
  <img src="https://img.shields.io/badge/Arquitectura-MVC_%2B_POO-0078D4?style=for-the-badge" alt="MVC + POO" />
  <img src="https://img.shields.io/badge/Pruebas_xUnit-17%2F17_Aprobadas-2E7D32?style=for-the-badge" alt="17/17 Pruebas xUnit" />
  <img src="https://img.shields.io/badge/Plataforma-Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="Windows" />
</p>

<p>
  <a href="#-arquitectura-del-sistema">Arquitectura</a> •
  <a href="#-equipo-y-módulos">Equipo y Módulos</a> •
  <a href="#-inicio-rápido">Inicio Rápido</a> •
  <a href="#-atajos-de-teclado">Atajos</a> •
  <a href="#-estructura-del-proyecto">Estructura</a> •
  <a href="#-documentación-técnica">Documentación</a> •
  <a href="#-flujo-colaborativo">Flujo Git</a>
</p>

</div>

---

## ✨ Acerca del Proyecto

**AudioVision** es un proyecto universitario grupal desarrollado en **C#** y **Windows Forms** sobre **.NET 10 LTS**. Integra reproducción musical, lectura propia de metadatos/carátulas ID3, procesamiento y análisis espectral de audio en tiempo real con **NAudio**, y renderizado reactivo de **3 bandas (Graves, Medios y Agudos)** mediante algoritmos gráficos **2D** y **3D** construidos desde cero bajo **Programación Orientada a Objetos (POO)** y arquitectura **Modelo-Vista-Controlador (MVC)**.

### Características Principales
- **7 modos visuales sincronizados por bandas (Graves / Medios / Agudos):** Fusión 2D+3D, Espectro FFT logarítmico (35 Hz – 16 kHz, modo clásico o simétrico), Forma de Onda triple con *trigger* de cruce por cero (DDA), Geometría 2D (*Núcleo Orbital* con Punto Medio, Flood Fill y recorte Sutherland-Hodgman), Curvas Bézier, Curvas B-Spline cúbicas y Wireframe 3D con *depth cueing* (Trío 3 Bandas, Cubo, Pirámide, Octaedro y Prisma Hexagonal).
- **Interfaz Editorial Minimalista + 7 paletas WCAG 2.1:** Diseño tipo Galería + Dock Inferior (`Editorial Claro` por defecto + 6 temas oscuros de alto contraste), modo inmersivo (`F11`), retícula técnica opcional y HUD de telemetría matemática (`I`).
- **Estudio Visual en tiempo real y Presets:** 4 perfiles de 1 clic (*Editorial*, *Bass Club*, *Técnico*, *Noche Neón*), deslizadores con píldoras de porcentaje en vivo y persistencia automática de preferencias en JSON.
- **Experiencia de reproductor completo:** Lector propio en C# de etiquetas ID3v2/ID3v1/RIFF con **carátula embebida** en funda + disco de vinilo giratorio, `Mi lista` con buscador cápsula estilo Spotify, filtro de favoritas (`♥`), reproducción aleatoria (`S`), repetición (`L`), arrastre de archivos o carpetas completas y exportación de capturas PNG (`Ctrl+E`).

> [!IMPORTANT]
> **Reglas tecnológicas del proyecto:** Desarrollo 100% nativo en **C# + Windows Forms + NAudio** con **notación húngara en español**. No se utilizan WPF, Unity, Blazor, aplicaciones web ni motores gráficos externos.

---

## 🧩 Arquitectura del Sistema

Los tres módulos trabajan de forma independiente comunicándose únicamente a través de **contratos e interfaces compartidas** (`AudioVision/Interfaces` y `AudioVision/Modelo`):

```mermaid
flowchart LR
    subgraph Audio["🎧 Módulo Audio (Andrés)"]
        A1["IReproductorAudio\n(NAudio)"] --> A2["IAnalizadorAudio\n(FFT / RMS / Bandas)"]
    end

    subgraph Core["🧠 Núcleo MVC"]
        M["DatosAudio\n(Modelo Compartido)"]
        C["ControladorPrincipal\n(Controlador)"]
        V["FrmPrincipal\n(IVistaPrincipal - WinForms)"]
    end

    subgraph Graficos["🎨 Módulos Gráficos"]
        G2["📐 IVisualizador2D\n(Joseph)"]
        G3["🧊 IVisualizador3D\n(Esteban)"]
    end

    A2 --> M
    M --> C
    C --> G2
    C --> G3
    G2 --> V
    G3 --> V
```

---

## 👥 Equipo y Módulos

| Integrante | Rol / Módulo | Contrato Principal | Rama de Trabajo |
| :--- | :--- | :--- | :--- |
| 🎧 **Andrés Hinojosa** | Reproductor musical, procesamiento de audio (NAudio) e interfaz | `IReproductorAudio`, `IAnalizadorAudio`, `IVistaPrincipal` | `feature/andres-audio` |
| 📐 **Joseph Gallardo** | Algoritmos gráficos 2D reactivos al audio | `IVisualizador2D` | `feature/joseph-graficos2d` |
| 🧊 **Esteban Recalde** | Curvas, transformaciones geométricas y gráficos 3D | `IVisualizador3D`, `Vector3D` | `feature/esteban-graficos3d` |

---

## 🚀 Inicio Rápido

### Requisitos previos
- **Windows 10 / 11**
- **SDK de .NET 10 LTS** → [Descargar .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Visual Studio 2022 / 2026** (carga de trabajo *Desarrollo de escritorio de .NET*) o **VS Code**
- **Git para Windows** → [Descargar Git](https://git-scm.com/download/win)

### Clonar, compilar y ejecutar

```powershell
# 1. Clonar el repositorio
git clone https://github.com/andresitowa/ReproductorMusical.git
cd ReproductorMusical

# 2. Restaurar paquetes NuGet (NAudio) y compilar
dotnet restore AudioVision.sln
dotnet build AudioVision.sln

# 3. Ejecutar pruebas automatizadas (17 pruebas xUnit)
dotnet test AudioVision.sln

# 4. Ejecutar la aplicación WinForms
dotnet run --project AudioVision/AudioVision.csproj
```

> [!TIP]
> También puedes abrir directamente **`AudioVision.sln`** en Visual Studio y presionar **F5** para compilar y ejecutar.

---

## ⌨️ Atajos de Teclado

| Atajo | Acción | Atajo | Acción |
| :--- | :--- | :--- | :--- |
| `1` – `7` | Cambiar modo visual (*Espectro, Onda, Geometría, Bézier, B-Spline, 3D, Fusión*) | `Ctrl + O` | Abrir / agregar archivos MP3 o WAV |
| `Espacio` | Reproducir / Pausar | `Ctrl + S` | Detener reproducción |
| `M` | Silenciar / Restaurar audio | `↑` / `↓` | Subir / Bajar volumen |
| `←` / `→` | Retroceder / Avanzar 5 segundos | `L` / `S` / `F` | Repetir / Aleatorio / Favorita |
| `P` | Mostrar / ocultar panel **Estudio / Mi lista** | `I` | Mostrar / ocultar **HUD matemático** |
| `Ctrl + E` | Exportar captura PNG del lienzo | `F11` / `Esc` | Modo inmersivo (pantalla completa) |

---

## 📁 Estructura del Proyecto

<details open>
<summary><b>Ver árbol completo de carpetas y contratos</b></summary>

```text
ReproductorMusical/
├── 📄 AudioVision.sln                     # Solución principal (.NET 10)
├── 📄 README.md                           # Portada y documentación general
├── 📄 GUIA_COLABORADORES.md               # Manual paso a paso de Git para el equipo
├── 📄 .gitignore                          # Exclusiones de VS, .NET y archivos de audio
├── 📁 Informe/
│   ├── 📄 Informe_Final_AudioVision.tex   # Informe técnico grupal unificado (LaTeX)
│   ├── 📄 Informe_Final_AudioVision.pdf   # Informe final compilado
│   ├── 📄 Informe_Final_AudioVision.docx  # Versión Word editable del informe
│   ├── 📄 joseph.tex                      # Sección LaTeX individual del módulo 2D
│   ├── 📄 INFORME_AUDIOVISION.md          # Estructura base del informe técnico
│   └── 📁 evidencias/                     # Capturas reales de la app y diagramas PNG
├── 📁 AudioVision.Pruebas/                # Suite automatizada xUnit (17 pruebas: Audio, WCAG, DPI, UX, ID3)
│   ├── PruebasAccesibilidadYAdaptabilidad.cs
│   ├── PruebasProcesamientoAudio.cs
│   └── PruebasUsabilidadInterfaz.cs
└── 📁 AudioVision/
    ├── ⚙️ AudioVision.csproj              # WinForms (net10.0-windows) + NAudio 3.3.0
    ├── ▶️ Program.cs                      # Punto de entrada (inicia FrmPrincipal)
    ├── 📁 Graficos2D/                     # Algoritmos 2D propios sobre LienzoBitmap (Joseph)
    │   ├── Entidades/                     # Punto2D, Linea2D, Circulo2D, Elipse2D, Poligono2D, VentanaRecorte2D
    │   ├── Rasterizacion/                 # LienzoBitmap, DDA, Bresenham, Punto Medio Círculo/Elipse, Polígonos
    │   ├── Recorte/                       # Cohen-Sutherland y Sutherland-Hodgman
    │   ├── Relleno/                       # Flood Fill iterativo
    │   ├── Visualizacion/                 # RenderizadorOndaDda, RenderizadorEspectro2D, VisualizadorGraficos2D
    │   └── DOCUMENTACION_GRAFICOS2D.md
    ├── 📁 Modelo/                         # DTOs, Audio, Curvas y Gráficos 3D
    │   ├── Audio/                         # ReproductorAudio, ProcesadorAudio, ProveedorMuestrasCaptura, LectorMetadatosId3
    │   ├── Curvas/                        # CurvaBezier y CurvaBSpline
    │   ├── Entidades/                     # Punto2D, PuntoControl, Arista
    │   ├── Graficos3D/                    # Modelo3D, Transformacion2D/3D, Proyeccion3D, Visualizador3D
    │   ├── DatosAudio.cs
    │   ├── EstadoReproduccion.cs
    │   ├── ModoVisualizacion.cs
    │   ├── ParametrosRenderizado.cs
    │   ├── PistaAudio.cs
    │   └── Vector3D.cs
    ├── 📁 Interfaces/                     # Contratos entre los tres módulos
    │   ├── IReproductorAudio.cs
    │   ├── IAnalizadorAudio.cs
    │   ├── IVisualizador2D.cs
    │   ├── IVisualizador3D.cs
    │   └── IVistaPrincipal.cs
    ├── 📁 Controlador/                    # Coordinación MVC y fusión 2D+3D
    │   └── ControladorPrincipal.cs
    ├── 📁 Vista/                          # Interfaz Editorial Minimalista y controles propios WinForms
    │   ├── FrmPrincipal.cs
    │   ├── FrmPrincipal.Designer.cs
    │   ├── BotonRetro.cs
    │   ├── DeslizadorRetro.cs
    │   ├── InterruptorMinimalista.cs
    │   ├── BuscadorCapsula.cs
    │   ├── IndicadorBandasCompacto.cs
    │   ├── RenderizadorBandasRetro.cs
    │   ├── RenderizadorVinilo.cs
    │   ├── ConversorNotaMusical.cs
    │   └── DOCUMENTACION_UX.md
    ├── 📁 Utilidades/                     # Constantes, paletas WCAG y persistencia JSON
    │   ├── ConstantesAudioVision.cs
    │   ├── GestorPreferencias.cs
    │   └── PaletaEstilos.cs
    └── 📁 Pruebas/                        # Pruebas unitarias internas por algoritmo 2D/3D
        └── README.md
```

</details>

---

## 📚 Documentación Técnica

| Documento | Descripción |
| :--- | :--- |
| [📄 Informe Final (PDF)](Informe/Informe_Final_AudioVision.pdf) / [LaTeX](Informe/Informe_Final_AudioVision.tex) / [Word](Informe/Informe_Final_AudioVision.docx) | Informe técnico grupal integrado (arquitectura, matemáticas, código, pruebas y evidencias) |
| [🎧 Documentación de Audio](AudioVision/Modelo/Audio/DOCUMENTACION_AUDIO.md) | Reproductor NAudio, lectura ID3, ventana Hann, FFT y bandas de frecuencia |
| [📐 Documentación Gráficos 2D](AudioVision/Graficos2D/DOCUMENTACION_GRAFICOS2D.md) | `LienzoBitmap`, DDA, Bresenham, Punto Medio, Flood Fill y recortes |
| [🧊 Documentación Gráficos 3D](AudioVision/Modelo/Graficos3D/DOCUMENTACION_GRAFICOS3D.md) | Curvas Bézier/B-Spline, transformaciones 2D/3D, perspectiva y *Depth Cueing* |
| [🎨 Documentación UI/UX](AudioVision/Vista/DOCUMENTACION_UX.md) | Diseño editorial minimalista, heurísticas de Nielsen, WCAG 2.1 y adaptabilidad |
| [📘 Guía de Colaboradores](GUIA_COLABORADORES.md) | Flujo de ramas Git y buenas prácticas del equipo |

---

## 🏷️ Estándar de Código (Notación Húngara en Español)

<details>
<summary><b>Ver tabla de prefijos obligatorios</b></summary>

| Tipo / Elemento | Prefijo | Ejemplo |
| :--- | :---: | :--- |
| `int` | `int` | `intAncho`, `intFrecuenciaMuestreo` |
| `float` | `flt` | `fltVolumen`, `fltNivelRms` |
| `double` | `dbl` | `dblTiempoDelta`, `dblDuracionSegundos` |
| `bool` | `bln` | `blnModo3D`, `blnReproduciendo` |
| `string` | `str` | `strRutaArchivo`, `strTitulo` |
| `Color` | `clr` | `clrColorFondo`, `clrColorPrimario` |
| `Graphics` | `grp` | `grpLienzo` |
| `Point` / `PointF` | `pto` | `ptoCentro`, `ptoOrigen` |
| Arreglos (`T[]`) | `arr` | `arrMuestrasOnda`, `arrEspectroFrecuencia` |
| Listas (`List<T>`) | `lst` | `lstPistas`, `lstVertices` |
| Objetos / Interfaces | `obj` | `objDatosAudio`, `objReproductor` |
| Formularios / Controles | `frm`, `pnl`, `btn`, `lbl`, `tmr` | `FrmPrincipal`, `pnlLienzo`, `lblEstado` |

</details>

---

## 🌿 Flujo Colaborativo

Trabajamos con un flujo limpio basado en ramas por módulo, una rama intermedia **`develop`** para integrar y probar avances juntos, y **`main`** reservada para versiones estables:

```mermaid
flowchart LR
    F1["🎧 feature/andres-audio"] --> DEV["🧪 develop\n(Integración de avances)"]
    F2["📐 feature/joseph-graficos2d"] --> DEV
    F3["🧊 feature/esteban-graficos3d"] --> DEV
    DEV --> MAIN["🚀 main\n(Versión estable)"]
```

| Rama | Propósito |
| :--- | :--- |
| `main` | Versión estable lista para entregas |
| `develop` | Rama de integración para fusionar y probar avances del equipo |
| `feature/andres-audio` | Desarrollo del módulo de audio e interfaz |
| `feature/joseph-graficos2d` | Desarrollo del módulo de gráficos 2D |
| `feature/esteban-graficos3d` | Desarrollo del módulo de gráficos 3D |

📘 **¿Primera vez clonando o subiendo cambios?** Revisa paso a paso la **[Guía de Colaboradores](GUIA_COLABORADORES.md)**.

---

<div align="center">
  <sub>Desarrollado por <b>Andrés Hinojosa</b>, <b>Joseph Gallardo</b> y <b>Esteban Recalde</b> • Universidad de las Fuerzas Armadas ESPE (NRC 36867) • Proyecto AudioVision</sub>
</div>
