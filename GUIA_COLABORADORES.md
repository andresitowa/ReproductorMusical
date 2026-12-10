# Guía de Colaboradores — AudioVision

Esta guía explica paso a paso cómo trabajar en el repositorio **AudioVision** de forma sencilla, ordenada y sin configuraciones complicadas.

> **Nota importante para el administrador (Andrés):** Para que Joseph y Esteban puedan hacer `push` sin complicaciones ni contraseñas manuales, solo asegúrate de agregar sus cuentas de GitHub en el repositorio:  
> **GitHub → Settings → Collaborators → Add people** (con permiso de escritura / Write).  
> Cuando hagan su primer `git push`, Windows abrirá automáticamente la ventana de inicio de sesión de GitHub en el navegador (Git Credential Manager) y quedará guardado.

---

## 1. Cómo clonar el repositorio

Abre **PowerShell** o **Git Bash** en la carpeta donde guardas tus proyectos y ejecuta:

```powershell
git clone https://github.com/andresitowa/ReproductorMusical.git
cd ReproductorMusical
```

---

## 2. Cómo acceder a la rama correspondiente

Cada integrante trabaja en su propia rama para evitar conflictos con los demás:

- **Andrés (Audio e Interfaz):**
  ```powershell
  git checkout feature/andres-audio
  ```
- **Joseph (Gráficos 2D):**
  ```powershell
  git checkout feature/joseph-graficos2d
  ```
- **Esteban (Gráficos 3D):**
  ```powershell
  git checkout feature/esteban-graficos3d
  ```

Si la rama aún no aparece localmente, actualiza las referencias remotas primero:

```powershell
git fetch origin
git checkout -t origin/feature/tu-rama
```

Para verificar en qué rama estás parado actualmente:

```powershell
git branch
```

---

## 3. Cómo configurar tu identidad Git

Cada integrante **debe** hacer commits con su propio nombre y correo (el mismo correo de su cuenta de GitHub):

```powershell
git config user.name "Tu Nombre Apellido"
git config user.email "tu.correo@ejemplo.com"
```

Puedes verificar que quedó configurado correctamente con:

```powershell
git config user.name
git config user.email
```

> **Regla del equipo:** Nunca modifiques la identidad Git de otro integrante ni realices commits en nombre de otra persona.

---

## 4. Cómo descargar cambios

Antes de empezar a programar cada día, descarga las últimas actualizaciones del repositorio:

```powershell
git pull origin feature/tu-rama
```

Si quieres traer a tu rama los avances más recientes integrados por el equipo en `develop`:

```powershell
git fetch origin
git merge origin/develop
```

---

## 5. Cómo realizar commits

1. Revisa qué archivos modificaste:
   ```powershell
   git status
   ```
2. Agrega los archivos que deseas incluir en el commit:
   ```powershell
   git add .
   ```
   *(O archivo por archivo: `git add AudioVision/Modelo/MiClase.cs`)*
3. Crea el commit con un mensaje claro y descriptivo en español:
   ```powershell
   git commit -m "Implementar visualizador de espectro 2D con barras reactivas"
   ```

**Recomendaciones:**
- Haz commits pequeños y frecuentes.
- Verifica que el proyecto compile (`dotnet build AudioVision.sln`) antes de hacer commit.
- No subas archivos pesados de audio (`.mp3`, `.wav`), ni carpetas `bin/` u `obj/` (ya están ignoradas en `.gitignore`).

---

## 6. Cómo publicar cambios

1. **Primero, sube tus commits a tu rama en GitHub:**

```powershell
git push origin feature/tu-rama
```

La primera vez que ejecutes `git push`, Git Credential Manager abrirá una ventana para iniciar sesión con tu cuenta de GitHub en el navegador. Una vez autorizado, no te volverá a pedir credenciales.

2. **Luego, sube también tus avances a la rama `develop`** para que todo el equipo pueda ver y probar el progreso integrado:
   - **Opción recomendada (en GitHub):** crea un Pull Request de `feature/tu-rama` → `develop` (ver sección 7) y fusiónalo con **Create a merge commit**.
   - **Opción directa desde consola (cuando ya esté probado y compilando):**
     ```powershell
     git checkout develop
     git pull origin develop
     git merge --no-ff feature/tu-rama
     git push origin develop
     git checkout feature/tu-rama
     ```

> **Reglas obligatorias:**
> - **Nunca** uses `git push --force` (`-f`).
> - **Nunca** elimines ramas de otros integrantes.
> - **No** programes directamente sobre `main`; trabaja siempre en tu rama `feature/...` y sube tus avances integrados a `develop`.

---

## 7. Cómo crear Pull Requests (PR)

El flujo de integración del proyecto es: **`feature/...` → `develop` → `main`**.

Cuando tengas un avance probado y compilando en tu rama:

1. Entra al repositorio en GitHub: `https://github.com/andresitowa/ReproductorMusical`.
2. Ve a la pestaña **Pull requests** y haz clic en **New pull request**.
3. Configura:
   - **base:** `develop` *(para integrar y probar avances del equipo)*
   - **compare:** `feature/tu-rama`
4. Escribe un título claro y una breve descripción de lo que implementaste y cómo probarlo.
5. Haz clic en **Create pull request**.
6. Avisa al equipo para que revise los cambios antes de integrar.

Cuando los avances en `develop` estén probados y estables (por ejemplo, para una entrega), se crea un Pull Request de **`develop` → `main`**.

---

## 8. Cómo resolver conflictos

Si GitHub indica que hay conflictos al intentar integrar tu rama con `develop` (o `main`):

1. Asegúrate de estar en tu rama y guarda cualquier cambio pendiente:
   ```powershell
   git checkout feature/tu-rama
   git status
   ```
2. Trae los cambios de `develop` a tu rama:
   ```powershell
   git fetch origin
   git merge origin/develop
   ```
3. Git te indicará qué archivos tienen conflictos. Ábrelos en Visual Studio o VS Code; verás bloques como:
   ```text
   <<<<<<< HEAD
   (tu código)
   =======
   (código de develop)
   >>>>>>> origin/develop
   ```
4. Edita cada archivo conservando el código correcto y elimina las marcas `<<<<<<<`, `=======` y `>>>>>>>`.
5. Verifica que la solución compile sin errores:
   ```powershell
   dotnet build AudioVision.sln
   ```
6. Marca el conflicto como resuelto, haz commit y sube los cambios:
   ```powershell
   git add .
   git commit -m "Resolver conflictos con develop en feature/tu-rama"
   git push origin feature/tu-rama
   ```

---

## 9. Cómo integrar las ramas conservando el historial

Para que quede evidencia clara de los commits de cada integrante en el historial del repositorio:

- En GitHub, al aprobar un Pull Request (tanto `feature/... → develop` como `develop → main`), selecciona siempre la opción **"Create a merge commit"** (NO usar *Squash and merge* ni *Rebase and merge*).
- Si se integra localmente desde consola, usar siempre `--no-ff`:
  ```powershell
  git checkout develop
  git pull origin develop
  git merge --no-ff feature/tu-rama
  git push origin develop
  ```
- Y cuando `develop` esté listo para pasar a versión estable:
  ```powershell
  git checkout main
  git pull origin main
  git merge --no-ff develop
  git push origin main
  ```
- De esta forma se conserva intacto el historial de commits y la autoría individual de Andrés, Joseph y Esteban.
