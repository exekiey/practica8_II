# Ejercicio 1: Sonidos
**VÍDEO**: https://youtu.be/8cvCXS_LKW0
## PlayAudioOnCollisionWithPlayer.cs

Script que reproduce un AudioClip asignado cuando el objeto al que está adjunto colisiona con otro GameObject que tiene una etiqueta específica.

### Requisitos

* Debe estar adjunto a un GameObject con un componente **AudioSource** y un **Collider**.

### Configuración en el Inspector

* **Audio Clip**: El clip de audio que se reproducirá una vez (PlayOneShot) al detectarse la colisión.

### Lógica de Colisión

El audio se reproduce solo si el objeto colisionado tiene la etiqueta (tag) **"cubo"**.

# Ejercicio 2: Micrófono y cámara
**VÍDEO**: https://youtu.be/AvgB5ELaEfo

## MicCaptureAndPlay.cs

Script para la captura y reproducción de audio desde el micrófono en Unity, controlado mediante la entrada de teclado.

### Requisitos

* Debe estar adjunto a un GameObject con un componente **AudioSource**.

### Uso (Entrada de Teclado)

| Tecla | Acción |
| :---: | :--- |
| **R** | Inicia la grabación del micrófono (duración máxima de 5 segundos). |
| **S** | Detiene la grabación del micrófono sin reproducir el audio. |
| **Espacio** | Detiene la grabación y reproduce inmediatamente el clip de audio capturado. |

### Eventos Públicos

Otros scripts pueden suscribirse a estos eventos:

* **SoundStarted**: Se dispara al comenzar la reproducción del audio (tras presionar **Espacio**).
* **SoundStopped**: Se dispara un frame después de que el AudioSource haya terminado de reproducir el clip.

---



## VibrateOnSound.cs

Script que genera un efecto de vibración o temblor en el GameObject al que está adjunto, activado por los eventos de inicio y fin de reproducción de sonido del script MicCaptureAndPlay.

### Requisitos

* Requiere una referencia al script **MicCaptureAndPlay** en la escena.

### Configuración en el Inspector

* **Event Caller**: Referencia al componente MicCaptureAndPlay que emite los eventos SoundStarted y SoundStopped. **(Asignación obligatoria)**

### Funcionamiento

1. Se suscribe a SoundStarted para establecer doVibration = true.
2. Se suscribe a SoundStopped para establecer doVibration = false.
3. Mientras doVibration es true, actualiza los ángulos de Euler del transform con un vector aleatorio dentro del rango de [-1°, 1°] aproximadamente cada 0.01 segundos, creando el efecto de temblor.

---

## WebCamTexturePicker.cs

Script simple para inicializar la cámara web del sistema y aplicar el feed de video en vivo como textura principal de un material en Unity.

### Requisitos

* Debe estar adjunto a cualquier GameObject en la escena.

### Configuración en el Inspector

* **Material**: El Material en el proyecto o la escena que recibirá el feed de la cámara web como su mainTexture. **(Asignación obligatoria)**

### Funcionamiento

En Start(), se crea una instancia de WebCamTexture, se asigna al mainTexture del material y se llama a webCamTexture.Play() para iniciar la transmisión.
