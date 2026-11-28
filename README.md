# ¡Bienvenido a Horror! 🎮👻 - Guía para Abrir y Jugar el Proyecto

¡Hola, futuro desarrollador de videojuegos! Bienvenido al repositorio oficial de **Horror**, un divertido y emocionante juego de terror y supervivencia en primera persona hecho en **Unity**.

En este documento encontrarás todo lo necesario para descargar, abrir y jugar el proyecto en tu computadora, explicado de forma súper sencilla para que cualquiera de 10 años en adelante pueda entenderlo y probarlo.

---

## 🎯 ¿De qué trata el juego?

En **Horror**, estás atrapado en un oscuro laberinto y tu misión principal es sobrevivir y escapar:

* **Tu Objetivo:** Encontrar **3 objetos coleccionables** escondidos por el mapa, llevarlos a la zona de entrega y escapar sano y salvo.
* **Tu Linterna:** Te ayuda a iluminar el camino en medio de la oscuridad.
* **Tu Estamina (Energía):** Te permite correr rápido cuando el peligro está cerca, ¡pero ten cuidado de no cansarte!
* **El Monstruo:** Un villano controlado por Inteligencia Artificial (IA) que camina por los pasillos buscando atraparte. Si te ve, ¡saldrá corriendo tras de ti!

---

## 🛠️ ¿Qué necesitas para abrir el juego?

Para abrir y explorar el proyecto en tu computadora necesitas lo siguiente:

1. **Una computadora con Windows.**
2. **Unity Hub** instalado.
3. **Unity versión 6000.4.3f1** (o cualquier versión reciente de Unity 6).

---

## 🚀 Paso a Paso: ¿Cómo abrir el proyecto en Unity?

Sigue estos 4 sencillos pasos para tener el juego listo en tu pantalla:

### Paso 1: Descargar el proyecto

Haz clic en el botón verde de GitHub que dice **Code** arriba a la derecha y selecciona **Download ZIP**. Cuando se descargue, descomprime la carpeta en tu equipo.

### Paso 2: Abrir Unity Hub

Abre la aplicación **Unity Hub** en tu computadora.

### Paso 3: Agregar el proyecto

Haz clic en el botón **Add** (o *Agregar*) en Unity Hub, navega hasta la carpeta que acabas de descomprimir y selecciónala.

### Paso 4: ¡Iniciar y Jugar!

Haz doble clic sobre el proyecto en la lista de Unity Hub para que se abra el editor. Una vez dentro de Unity:

1. En la ventana del proyecto (abajo), busca la carpeta `Scenes` (Escenas).
2. Abre la escena principal haciendo doble clic.
3. ¡Presiona el botón gigante de **Play (▶️)** arriba al centro para empezar a jugar!

---

## 🎮 Controles del Juego

| Acción                | Tecla / Control                                              | ¿Para qué sirve?                                             |
| --------------------- | ------------------------------------------------------------ | ------------------------------------------------------------ |
| **Moverse**           | Teclas `W`, `A`, `S`, `D`                                    | Camina por los pasillos del laberinto.                       |
| **Mirar alrededor**   | Mover el Ratón (Mouse)                                       | Mueve la cámara para ver a dónde vas.                        |
| **Correr**            | Mantener presionada la tecla `Shift`                         | Corre más rápido para escapar del monstruo (gasta estamina). |
| **Encender Linterna** | Tecla `F`                                                    | Enciende o apaga tu linterna interactiva.                    |
| **Recoger objetos**   | Apuntar con la vista y presionar tecla de interacción `F`    | Agarra los 3 objetos para poder escapar.                     |

---

## 🧠 ¿Cómo funciona el Monstruo? (Inteligencia Artificial para Niños)

El enemigo no es una persona real jugando contigo, sino un robot de código inteligente. Funciona como un semáforo de 3 estados:

1. **Patrulla (Modo Explorador):** El monstruo camina de un punto a otro siguiendo un camino marcado, como un guardia de seguridad en su ronda.
2. **Persecución (¡Modo Alerta!):** El monstruo tiene ojos invisibles (rayos llamados *Raycasts*) y un cono de visión. Si entras en su campo de visión sin obstáculos de por medio, ¡el semáforo se pone en rojo y empieza a perseguirte!
3. **Búsqueda (Modo Detective):** Si logras esconderte detrás de una pared y te pierde de vista, el monstruo va al último lugar donde te vio y busca a tu alrededor girando antes de volver a su ronda.

---

## 🛠️ Herramientas de Desarrollo Utilizadas

* **Motor de juego:** Unity (versión 6000.4.3f1).
* **Lenguaje de programación:** C# (C Sharp).
* **Control de versiones:** Git y GitHub para compartir avances entre el equipo.
* **Inteligencia Artificial:** Máquina de Estados Finita (FSM) y NavMeshAgent para la navegación en el mapa.

---

## 👥 Créditos del Equipo

Este proyecto fue desarrollado para la asignatura de **Gestión de Proyecto** en la carrera de *Ingeniería en Realidad Virtual y Diseño de Juegos Digitales* de la **Universidad Bernardo O'Higgins**:

* **Bernardo U. Rebolledo:** Programación de Gameplay, Inteligencia Artificial del Monstruo, Modelado 3D del enemigo y del escenario, y ShaderGraph.
* **Jorge G. Leiva:** Co-creador y desarrollo de assets / diseño.

---

¡Esperamos que te diviertas explorando el código y jugando **Horror**! 🧟‍♂️🔦
