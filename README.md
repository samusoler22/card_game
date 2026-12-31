<div align="center">

# Scrap: Battle Arena

**Combate táctico de cartas entre robots, en una arena holográfica.**

Planeás en secreto, tu rival también, y después todo se resuelve a la vez.

![Un turno completo: los robots se equipan, se mueven y se cruzan disparos de plasma](docs/imagenes/turno.gif)

![Unity 6](https://img.shields.io/badge/Unity-6000.7-35C9E8?style=flat-square&logo=unity&logoColor=white)
![Blender](https://img.shields.io/badge/Blender-5.3-FF8A3D?style=flat-square&logo=blender&logoColor=white)
![Estado: en desarrollo](https://img.shields.io/badge/estado-en%20desarrollo-F2C94C?style=flat-square)

</div>

## La idea

Es un duelo de 1 contra 1 sobre una grilla de 7x7. Cada jugador maneja un robot principal y gana quien destruye al otro.

- **Anticipate.** Los dos planean al mismo tiempo. Un ataque fijo pega en la casilla que elegiste, esté quien esté: hay que adivinar adónde va a ir el rival.
- **El mazo pelea.** 20 cartas de ataques, defensas, trampas y tropas que actúan solas. Se pagan con energía.
- **El hangar adapta.** Con la chatarra que juntás comprás armas, armaduras y piernas en plena partida. ¿Te atacan con energía? Poné escudo. ¿Se cubre detrás de los obstáculos? Comprá el mortero. Y con lo que sobra, mejorá las piezas que ya tenés puestas.
- **Tu robot, tus colores.** Elegí un color primario, uno secundario y uno terciario para cada robot. Las piezas que compres también los toman.

![Menú principal: Vanta y Bastión pelean de fondo](docs/imagenes/portada.gif)

## Elegí tu robot

![Modo libre: las ilustraciones de los dieciséis robots y los seis rivales](docs/imagenes/menu.png)

| Robot | Vida | Movimiento | Pasiva | Cómo se juega |
|---|---|---|---|---|
| **Vanta** | 30 | 3 | Si recorre 3 o más casillas, el golpe más fuerte le hace 2 menos | Flanquear, esquivar y no quedarse quieto |
| **Bastión** | 36 | 2 | Si no se mueve, suma 1 de armadura y 1 de escudo | Plantarse en una zona y sostenerla |
| **Aguja** | 32 | 2 | Sus ataques a 4 casillas o más hacen 2 más de daño | Disparar de lejos, detrás de sus tropas |
| **Ariete** | 33 | 2 | Si recorre 2 o más casillas, pega 2 más fuerte a rivales pegados | Correr hasta el rival y descargar todo |
| **Colmena** | 34 | 2 | Despliega 1 casilla más lejos y sus tropas tienen 2 más de vida | Llenar la arena de tropas |
| **Forja** | 32 | 2 | Cada pieza le cuesta 1 menos de chatarra y puede comprar 2 por turno | Equiparse antes y adaptarse todo el tiempo |
| **Jano** | 27 | 2 | Alterna: un turno en Defensa, el siguiente en Ataque | Aguantar cerrado y pegar abierto |
| **Azor** | 28 | 3 | Alterna: un turno vuela sobre todo, el siguiente dispara de lejos | Buscar el ángulo y después tirar |
| **Náutilo** | 28 | 2 | Si no ataca, se sumerge y los ataques guiados fallan; al salir, torpedo | Elegir cuándo desaparecer |
| **Parca** | 29 | 2 | Remata lo que deja con 3 de vida o menos y se repara con cada caído | Muchos golpes chicos, muchas tropas |
| **Piraña** | 33 | 3 | Muerde a los rivales por los que pasa al lado | Trazar bien el recorrido |
| **Brasa** | 25 | 2 | La primera vez que cae, renace y quema alrededor | Arriesgarse cerca del rival |
| **Nemea** | 35 | 3 | Salta sobre lo que golpea y lo frena | Pegar a media distancia y terminar encima |
| **Tejedora** | 39 | 2 | Deja trampas por donde camina | Cerrar pasillos con solo moverse |
| **Órbita** | 38 | 2 | Atrae a los rivales antes de atacar | Juntarlos y pegarles en área |
| **Eco** | 32 | 2 | En los turnos pares, su primera carta de ataque sale dos veces | Guardar la mejor carta para ese turno |

Del otro lado esperan **Óxido**, **Cizalla**, **Telar**, **Ceniza**, **Voltaje** y **Relevo**, cada uno con su estilo, sus colores y tres niveles de dificultad.
En el **torneo** los enfrentás en orden y cada victoria desbloquea 4 cartas y 1 o 2 piezas; en el **modo libre** está todo disponible.

## Elegí la arena

![Las arenas Desguace, Reactor y Glaciar](docs/imagenes/arenas.png)

Son cuatro, y cada una cambia la pelea:

- **Central:** equilibrada, con tres depósitos en la fila del medio.
- **Desguace:** llena de chatarra apilada; hay poca vista y se pelea de cerca.
- **Reactor:** un muro la parte en dos carriles, con cuatro depósitos para disputar.
- **Glaciar:** abierta y casi sin refugio, para disparar de lejos.

En el modo libre elegís cuál, o una al azar. En el torneo, cada rival te espera en la suya.

## Armá tu mazo

![Hangar con las piezas ordenadas por categoría](docs/imagenes/hangar.png)

Hay 55 cartas, 17 de ellas tropas, y 63 piezas: 21 armas, 21 armaduras y 21 piernas, con una ideal de cada tipo para cada robot. Las ilustraciones son renders de Blender hechos con los mismos modelos del juego:

![Doce ilustraciones de cartas](docs/imagenes/cartas.png)

## Cómo se resuelve un turno

| Fase | Qué pasa |
|---|---|
| **1. Equipar** | Se revelan las piezas compradas |
| **2. Soporte** | Reparaciones, defensas, mejoras y debilitamientos |
| **3. Desplegar** | Aparecen tropas y minas |
| **4. Mover** | Primero los robots principales, a la vez; después las tropas |
| **5. Atacar** | Todo el daño es simultáneo |
| **6. Cierre** | Se controlan los depósitos, se cobra chatarra y se roba una carta |

Al terminar, el juego te cuenta cómo se definió y qué podrías cambiar:

![Pantalla de victoria con la comparación entre los dos robots](docs/imagenes/victoria.png)

## Cómo probarlo

Todavía no hay una versión para descargar: se juega desde Unity.

1. Instalá [Git LFS](https://git-lfs.com) y **Unity 6000.7.1f1** desde Unity Hub.
2. Cloná el repositorio:
   ```bash
   git lfs install
   git clone https://github.com/samusoler22/card_game.git
   ```
3. En Unity Hub elegí **Add project from disk** y seleccioná la carpeta `Game`.
4. Abrí la escena `Assets/Scenes/Partida.unity` y apretá ▶.

Para jugar sin Unity, armá tu propia versión con **CardGame > Armar versión para Mac** o **para Windows**. Queda en `Game/Build`.
La de Windows necesita el módulo **Windows Build Support (Mono)**, que se agrega desde Unity Hub.

### Controles

| Tecla | Acción |
|---|---|
| Mouse | Moverse, elegir cartas y objetivos |
| `1` a `8` | Elegir una carta de la mano |
| `Q` | Ataque básico |
| `E` | Ver las casillas que amenaza el rival |
| `C` | Limpiar el plan |
| `Espacio` | Resolver el turno |
| `Esc` | Cancelar |

En **Opciones** se ajustan los volúmenes y se puede reducir el movimiento de la interfaz y la cámara.

## Cómo está hecho

| Carpeta | Contenido |
|---|---|
| `Game/Assets/Scripts/Core` | Las reglas, en C# puro: con el mismo plan, siempre el mismo resultado |
| `Game/Assets/Scripts/AI` | El rival. No ve tu plan: simula los suyos contra tus respuestas probables |
| `Game/Assets/Scripts/View` | Tablero, animaciones e interfaz. Muestra lo que pasó, no decide reglas |
| `Game/Assets/Tests` | Pruebas de reglas y partidas completas en la escena real |
| `Art/Blender` | Los modelos y las ilustraciones, generados con scripts de Python |
| `docs` | El diseño: [mecánicas](docs/mecanicas.md), [personajes](docs/personajes.md) y [cartas](docs/cartas.md) |

## Estado

- [x] Reglas completas, IA y seis rivales
- [x] Modelos, ilustraciones, interfaz y animaciones
- [x] Torneo con desbloqueos y modo libre
- [x] Sonido y música
- [x] Cámara de acción
- [x] Tutorial breve y opcional
- [x] Versión para Mac
- [ ] Versión para Windows: se arma, falta probarla en una PC
- [ ] Partidas online

## Créditos

Inspirado en *Custom Robo*, con nombres, robots y diseños originales. Tipografía
[Chakra Petch](https://fonts.google.com/specimen/Chakra+Petch), con licencia OFL. Efectos de Kenney y hc, y música de
SRG774 y MintoDog, todo con licencia CC0: ver el [detalle](Game/Assets/Audio/CREDITOS.md).
