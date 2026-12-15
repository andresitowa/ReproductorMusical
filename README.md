<div align="center">

# 🎵 AudioVision
### Reproductor Musical + Visualizador Gráfico 2D y 3D en Tiempo Real

<p>
  <img src="https://img.shields.io/badge/.NET-10_LTS-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10 LTS" />
  <img src="https://img.shields.io/badge/C%23-WinForms-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# WinForms" />
  <img src="https://img.shields.io/badge/Audio-NAudio_3.3-FF6F00?style=for-the-badge&logo=audiomack&logoColor=white" alt="NAudio" />
  <img src="https://img.shields.io/badge/Arquitectura-MVC_%2B_POO-0078D4?style=for-the-badge" alt="MVC + POO" />
  <img src="https://img.shields.io/badge/Plataforma-Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="Windows" />
</p>

<p>
  <a href="#-arquitectura-del-sistema">Arquitectura</a> •
  <a href="#-equipo-y-módulos">Equipo y Módulos</a> •
  <a href="#-inicio-rápido">Inicio Rápido</a> •
  <a href="#-estructura-del-proyecto">Estructura</a> •
  <a href="#-flujo-colaborativo">Flujo Git</a> •
  <a href="GUIA_COLABORADORES.md">Guía de Colaboradores</a>
</p>

</div>

---

## ✨ Acerca del Proyecto

**AudioVision** es un proyecto universitario grupal desarrollado en **C#** y **Windows Forms** sobre **.NET 10 LTS**. Integra reproducción musical, procesamiento y análisis espectral de audio en tiempo real con **NAudio**, y renderizado reactivo mediante algoritmos gráficos **2D** y **3D** construidos desde cero bajo **Programación Orientada a Objetos (POO)** y arquitectura **Modelo-Vista-Controlador (MVC)**.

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
| 🎧 **Andrés** | Reproductor musical, procesamiento de audio (NAudio) e interfaz | `IReproductorAudio`, `IAnalizadorAudio`, `IVistaPrincipal` | `feature/andres-audio` |
| 📐 **Joseph** | Algoritmos gráficos 2D reactivos al audio | `IVisualizador2D` | `feature/joseph-graficos2d` |
| 🧊 **Esteban** | Curvas, transformaciones geométricas y gráficos 3D | `IVisualizador3D`, `Vector3D` | `feature/esteban-graficos3d` |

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

# 3. Ejecutar la aplicación WinForms
dotnet run --project AudioVision/AudioVision.csproj
```

> [!TIP]
> También puedes abrir directamente **`AudioVision.sln`** en Visual Studio y presionar **F5** para compilar y ejecutar.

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
│   └── 📄 INFORME_AUDIOVISION.md          # Estructura inicial del informe técnico
└── 📁 AudioVision/
    ├── ⚙️ AudioVision.csproj              # WinForms (net10.0-windows) + NAudio 3.3.0
    ├── ▶️ Program.cs                      # Punto de entrada (inicia FrmPrincipal)
    ├── 📁 Modelo/                         # DTOs y modelos compartidos
    │   ├── DatosAudio.cs
    │   ├── EstadoReproduccion.cs
    │   ├── ParametrosRenderizado.cs
    │   ├── PistaAudio.cs
    │   └── Vector3D.cs
    ├── 📁 Interfaces/                     # Contratos entre los tres módulos
    │   ├── IReproductorAudio.cs
    │   ├── IAnalizadorAudio.cs
    │   ├── IVisualizador2D.cs
    │   ├── IVisualizador3D.cs
    │   └── IVistaPrincipal.cs
    ├── 📁 Controlador/                    # Coordinación MVC
    │   └── ControladorPrincipal.cs
    ├── 📁 Vista/                          # Formularios y controles retro Windows Forms
    │   ├── FrmPrincipal.cs
    │   ├── FrmPrincipal.Designer.cs
    │   ├── BotonRetro.cs
    │   ├── DeslizadorRetro.cs
    │   ├── RenderizadorBandasRetro.cs
    │   ├── ConversorNotaMusical.cs
    │   └── DOCUMENTACION_UX.md
    ├── 📁 Utilidades/                     # Constantes y paletas WCAG (incl. Retro Cromo)
    │   ├── ConstantesAudioVision.cs
    │   └── PaletaEstilos.cs
    └── 📁 Pruebas/                        # Escenarios y pruebas por módulo
        └── README.md
```

</details>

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
  <sub>Desarrollado por <b>Andrés</b>, <b>Joseph</b> y <b>Esteban</b> • Proyecto Universitario AudioVision</sub>
</div>
