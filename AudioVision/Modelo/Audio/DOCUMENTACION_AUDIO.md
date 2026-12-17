# Documentación del Módulo de Audio — AudioVision

**Responsable:** Andrés  
**Rama:** `feature/andres-audio`  
**Tecnologías:** C# (.NET 10 LTS), Windows Forms, NAudio 3.3.0

---

## 1. Arquitectura y Clases Principales

| Clase / Contrato | Ubicación | Responsabilidad |
| :--- | :--- | :--- |
| `IReproductorAudio` | `AudioVision/Interfaces/IReproductorAudio.cs` | Contrato de carga, reproducción, pausa, detención, volumen, búsqueda y snapshots. |
| `IAnalizadorAudio` | `AudioVision/Interfaces/IAnalizadorAudio.cs` | Contrato de procesamiento de muestras PCM hacia `DatosAudio`. |
| `ReproductorAudio` | `AudioVision/Modelo/Audio/ReproductorAudio.cs` | Decodificación MP3/WAV con `AudioFileReader` y salida `WaveOut`, gestión de estados, volumen, silencio, progreso y liberación segura (`IDisposable`). |
| `ProveedorMuestrasCaptura` | `AudioVision/Modelo/Audio/ProveedorMuestrasCaptura.cs` | Implementa `ISampleProvider` para interceptar muestras en tiempo real, mezclar canales a mono y almacenarlas en un búfer circular seguro entre hilos. |
| `ProcesadorAudio` | `AudioVision/Modelo/Audio/ProcesadorAudio.cs` | Calcula amplitud pico, RMS digital normalizado, ventana Hann, FFT y energía por bandas de frecuencia. |
| `LectorMetadatosId3` | `AudioVision/Modelo/Audio/LectorMetadatosId3.cs` | Lector propio en C# puro para etiquetas ID3v2 (v2.2/v2.3/v2.4), respaldo ID3v1 y bloques RIFF `INFO` (WAV), incluyendo extracción de carátula embebida JPEG/PNG (`APIC`/`PIC`). |
| `PistaAudio` | `AudioVision/Modelo/PistaAudio.cs` | Modelo de metadatos de la pista activa (ruta, título, artista, álbum, duración y bytes de carátula embebida). |
| `DatosAudio` | `AudioVision/Modelo/DatosAudio.cs` | Snapshot compartido consumido por los módulos 2D (Joseph) y 3D (Esteban). |

---

## 2. Fundamentos Matemáticos y Fórmulas Implementadas

### 2.1 Amplitud Pico
$$A_{\text{pico}} = \max_{0 \le n < N} |x[n]|, \quad A_{\text{pico}} \in [0, 1]$$

### 2.2 Intensidad RMS Digital Normalizada
$$\text{RMS} = \sqrt{\frac{1}{N} \sum_{n=0}^{N-1} x[n]^2}, \quad \text{RMS} \in [0, 1]$$
> **Nota técnica:** Este valor representa la magnitud cuadrática media de la señal digital PCM normalizada (no equivale a decibeles de presión sonora dB SPL).

### 2.3 Ventana Hann
Para reducir fugas espectrales antes de la FFT en bloques de tamaño $N = 1024$ (potencia de dos):
$$w[n] = 0.5 \left(1 - \cos\left(\frac{2\pi n}{N - 1}\right)\right), \quad 0 \le n < N$$

### 2.4 Transformada Rápida de Fourier (FFT) y Frecuencia de Bins
Se utiliza `NAudio.Dsp.FastFourierTransform.FFT` sobre la señal enventanada. La frecuencia asociada a cada bin $k \in [0, N/2 - 1]$ depende de la frecuencia real de muestreo $f_s$:
$$f_k = \frac{k \cdot f_s}{N}$$
Con $f_s = 44100\text{ Hz}$ y $N = 1024$, la resolución espectral es $\Delta f \approx 43.07\text{ Hz}$ y el límite superior es la frecuencia de Nyquist $f_{\text{Nyquist}} = f_s / 2 = 22050\text{ Hz}$.

### 2.5 Clasificación de Bandas de Frecuencia
Todas las bandas se acotan automáticamente por la frecuencia de Nyquist ($f_s / 2$):
- **Graves (Parlante Izquierdo):** $20\text{ Hz} \le f_k \le 250\text{ Hz}$
- **Medios:** $250\text{ Hz} \le f_k \le 2000\text{ Hz}$
- **Agudos:** $2000\text{ Hz} \le f_k \le \min(20000\text{ Hz}, f_s / 2)$

Para cada banda se calcula la raíz cuadrática media de las magnitudes de los bins incluidos, normalizada en $[0, 1]$.

---

## 3. Concurrencia y Propiedad de Recursos

- El hilo de callback de audio (`ProveedorMuestrasCaptura.Read`) escribe en un búfer circular protegido por `lock` y procesa las muestras sin interactuar con controles WinForms.
- El hilo de interfaz solicita un snapshot seguro mediante `ReproductorAudio.ObtenerDatosAudioActuales()`, que clona los arreglos `ArrMuestrasOnda` y `ArrEspectroFrecuencia` evitando condiciones de carrera.
- Al detener, finalizar o cerrar la aplicación, `ReproductorAudio.Dispose()` libera `IWavePlayer` y `AudioFileReader` y reinicia los búferes del analizador.

---

## 4. Verificación y Pruebas Automatizadas

Ejecutar desde la raíz del repositorio:
```powershell
dotnet test AudioVision.sln
```
Cobertura verificada en `AudioVision.Pruebas/PruebasProcesamientoAudio.cs`:
1. Señal de silencio (pico, RMS y bandas en cero).
2. Senoidal conocida (validación de pico, RMS teórico $A/\sqrt{2}$ y frecuencia dominante FFT).
3. Coeficientes de ventana Hann (extremos nulos y máximo unitario en el centro).
4. Separación de bandas Graves (100 Hz), Medios (1000 Hz) y Agudos (6000 Hz).
5. Carga WAV, transiciones de estado, volumen, silencio/restauración y búsqueda de posición.
6. Rechazo de formatos no admitidos y archivos inexistentes.
