# AudioVision

Proyecto universitario grupal desarrollado en **C#** con **Windows Forms (WinForms)** sobre **.NET 10 LTS**, orientado a la reproducción musical, análisis de audio en tiempo real y visualización gráfica 2D y 3D mediante arquitectura **Modelo-Vista-Controlador (MVC)** y **Programación Orientada a Objetos (POO)**.

---

## Tecnologías obligatorias

- **Lenguaje:** C#
- **Interfaz gráfica:** Windows Forms (WinForms) — *sin WPF, Unity, Blazor, web ni motores gráficos externos*
- **Plataforma:** .NET 10 LTS (`net10.0-windows`, `UseWindowsForms = true`)
- **Arquitectura:** MVC (Modelo, Vista, Controlador)
- **Paradigma:** Programación Orientada a Objetos (POO)
- **Audio:** [NAudio](https://github.com/naudio/NAudio) (instalado vía NuGet)
- **Control de versiones:** Git y GitHub
- **Estándar de nombres:** Notación húngara en español

---

## Estructura del proyecto

```text
ReproductorMusical/
├── AudioVision.sln                     # Solución principal
├── README.md                           # Documentación general del proyecto
├── GUIA_COLABORADORES.md               # Guía paso a paso de Git y GitHub para el equipo
├── .gitignore                          # Exclusiones de Visual Studio, .NET y archivos de audio
├── Informe/
│   └── INFORME_AUDIOVISION.md          # Estructura inicial del informe técnico
└── AudioVision/
    ├── AudioVision.csproj              # Proyecto WinForms (.NET 10 Windows + NAudio)
    ├── Program.cs                      # Punto de entrada (inicia FrmPrincipal)
    ├── Modelo/                         # Modelos y contratos de datos compartidos
    │   ├── DatosAudio.cs
    │   ├── EstadoReproduccion.cs
    │   ├── ParametrosRenderizado.cs
    │   ├── PistaAudio.cs
    │   └── Vector3D.cs
    ├── Vista/                          # Formularios y controles WinForms
    │   ├── FrmPrincipal.cs
    │   └── FrmPrincipal.Designer.cs
    ├── Controlador/                    # Coordinación MVC entre módulos
    │   └── ControladorPrincipal.cs
    ├── Interfaces/                     # Contratos compartidos entre los tres módulos
    │   ├── IAnalizadorAudio.cs
    │   ├── IReproductorAudio.cs
    │   ├── IVisualizador2D.cs
    │   ├── IVisualizador3D.cs
    │   └── IVistaPrincipal.cs
    ├── Utilidades/                     # Constantes y utilidades comunes
    │   └── ConstantesAudioVision.cs
    └── Pruebas/                        # Escenarios y pruebas por módulo
        └── README.md
```

---

## Requisitos previos e instalación

1. **Windows 10 / Windows 11**.
2. **SDK de .NET 10 LTS** ([descargar aquí](https://dotnet.microsoft.com/download/dotnet/10.0)).
   - Verificar en terminal:
     ```powershell
     dotnet --list-sdks
     ```
3. **Visual Studio 2022 / 2026** con la carga de trabajo *Desarrollo de escritorio de .NET* (o Visual Studio Code con C# Dev Kit).
4. **Git para Windows** ([descargar aquí](https://git-scm.com/download/win)).

### Clonar e instalar dependencias

```powershell
git clone https://github.com/andresitowa/ReproductorMusical.git
cd ReproductorMusical
dotnet restore AudioVision.sln
```

---

## Compilación y ejecución

### Desde la terminal (PowerShell)

```powershell
dotnet build AudioVision.sln
dotnet run --project AudioVision/AudioVision.csproj
```

### Desde Visual Studio

1. Abrir el archivo `AudioVision.sln`.
2. Esperar a que se restauren los paquetes NuGet (`NAudio`).
3. Presionar **F5** (o **Ctrl + F5**) para compilar y ejecutar.

---

## Convención de nombres (Notación húngara en español)

Todos los integrantes deben mantener consistencia usando prefijos de tipo en variables, parámetros, campos y controles:

| Tipo / Elemento | Prefijo | Ejemplo |
|---|---|---|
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

---

## Desarrollo colaborativo y ramas

El repositorio trabaja con las siguientes ramas oficiales:

| Rama | Responsable | Módulo |
|---|---|---|
| `main` | Equipo | Versión estable lista para entregas |
| `develop` | Equipo | Rama de integración para fusionar y probar avances del equipo |
| `feature/andres-audio` | Andrés | Reproductor musical, procesamiento de audio (NAudio) e interfaz |
| `feature/joseph-graficos2d` | Joseph | Algoritmos gráficos 2D (`IVisualizador2D`) |
| `feature/esteban-graficos3d` | Esteban | Curvas, transformaciones y gráficos 3D (`IVisualizador3D`) |

Para instrucciones detalladas paso a paso de Git, commits, pull requests y resolución de conflictos, consultar **[GUIA_COLABORADORES.md](GUIA_COLABORADORES.md)**.
