# Juego - Unity | Endless Runner 2D

Videojuego de plataformas 2D del género Endless Runner, desarrollado con Unity y C#. Presenta una estética pixel art con escenarios de islas flotantes, enemigos, monedas y plataformas generadas aleatoriamente.

## Descripción

El jugador controla un personaje que avanza automáticamente por un escenario de desplazamiento horizontal continuo. Durante la partida, debe saltar entre plataformas, evitar obstáculos, recolectar monedas y eliminar enemigos mediante disparos.

El objetivo consiste en sobrevivir durante el mayor tiempo posible y conseguir la mayor puntuación. Al morir, la partida se reinicia automáticamente.

## Características principales

- Movimiento horizontal automático del personaje.
- Sistema de salto mediante físicas 2D.
- Sistema de disparo mediante proyectiles.
- Generación aleatoria de plataformas y objetos.
- Recolección de monedas.
- Sistema de puntuación en tiempo real.
- Enemigos y obstáculos distribuidos por el escenario.
- Animación del personaje mediante sprites.
- Cámara con seguimiento automático del jugador.
- Detección de colisiones.
- Eliminación automática de objetos fuera del área de juego.
- Reinicio automático de la partida.
- Diseño visual con estética pixel art.
- Integración de recursos gráficos y audio.

## Controles

| Control | Acción |
|---|---|
| Barra espaciadora | Saltar |
| Tecla E | Disparar |
| Movimiento automático | Avanzar |

## Demostración

El videojuego presenta escenarios de plataformas e islas flotantes, en los que el jugador debe reaccionar ante los obstáculos y enemigos mientras recolecta monedas.

La demostración del videojuego se encuentra disponible en mi portafolio personal:

[Ver demostración del videojuego](https://maxrivasl.github.io/proyectos/juego-unity/)

## Tecnologías utilizadas

| Tecnología | Aplicación |
|---|---|
| Unity 6.2 (6000.2.13f1) | Motor de desarrollo de videojuegos. |
| C# | Programación de la lógica y mecánicas. |
| URP 2D | Renderizado gráfico. |
| Rigidbody2D | Movimiento y físicas del personaje. |
| Collider2D | Detección de colisiones. |
| SpriteRenderer | Representación gráfica y animaciones. |
| Unity UI | Visualización de la puntuación. |
| Git y GitHub | Control de versiones. |

## Arquitectura del código

El código está organizado mediante scripts independientes que permiten separar las responsabilidades de los componentes del videojuego.

| Script | Responsabilidad |
|---|---|
| `PlayerController.cs` | Movimiento, salto, disparo, animación y muerte del personaje. |
| `BulletController.cs` | Movimiento y colisiones de los proyectiles. |
| `Camera2D.cs` | Seguimiento automático del jugador. |
| `GameManager.cs` | Administración del sistema de puntuación. |
| `SpawnManager.cs` | Generación aleatoria de elementos del escenario. |
| `GarbageCollector.cs` | Eliminación de objetos mediante zonas de limpieza. |
| `ScoreUIController.cs` | Posicionamiento del marcador de puntuación. |

## Estructura del repositorio

- `Scripts/`: código fuente desarrollado en C#.
- `Scenes/`: escena principal del videojuego.
- `Prefabs/`: componentes y objetos reutilizables.
- `Sprites/`: recursos gráficos y animaciones.
- `Audio/`: recursos de sonido.
- `Settings/`: configuraciones de renderizado.
- `TextMesh Pro/`: recursos y componentes de texto.

## Instalación y ejecución

### Requisitos

- Unity Hub.
- Unity Editor 6.2 (6000.2.13f1).
- Universal Render Pipeline 2D.
- Git (opcional).

### Pasos

1. Clonar el repositorio:

   `git clone https://github.com/maxrivasl/Proyecto-Unity.git`

2. Crear un proyecto 2D URP desde Unity Hub.
3. Incorporar los archivos del repositorio dentro de la carpeta `Assets` del proyecto.
4. Abrir la escena `Scenes/SampleScene.unity`.
5. Verificar las referencias, etiquetas y configuraciones de los componentes.
6. Agregar la escena a la configuración de compilación.
7. Presionar el botón **Play** para ejecutar el videojuego.

## Mi participación

Desarrollo del videojuego como proyecto académico, aplicando conocimientos de programación en C# y herramientas de Unity para implementar las mecánicas del personaje, el sistema de disparo, las físicas, las colisiones, la generación de elementos, la puntuación y la integración de recursos gráficos.

## Aprendizajes adquiridos

- Programación orientada a objetos en C#.
- Desarrollo de videojuegos de plataformas 2D.
- Implementación de físicas y detección de colisiones.
- Programación de movimientos e interacciones.
- Generación aleatoria de elementos.
- Gestión de escenas, prefabs y GameObjects.
- Animación mediante sprites.
- Desarrollo de interfaces gráficas.
- Separación de responsabilidades entre componentes.
- Organización y control de versiones de proyectos de software.
