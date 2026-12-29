# Cartas y piezas

Las 25 cartas del mazo y las 9 piezas del hangar de la primera versión.
Reglas en [mecanicas.md](mecanicas.md); robots y tropas en [personajes.md](personajes.md).

**[D]** = decidido por vos. **[P]** = propuesta a revisar. Nombres y números son todos [P].

## Mazo y hangar

- [D] Mazo de 20 cartas, hasta 2 copias de cada una. Se pagan con **energía**.
- [D] Hangar elegido antes de la partida y siempre disponible. Se paga con **chatarra**.
- [P] Hangar de **6 piezas**, no 8 como habíamos hablado: con 9 piezas en el juego, elegir 8 casi no es una decisión.
  Vuelve a 8 cuando haya más contenido.
- [P] Las cartas dan efectos inmediatos; las piezas cambian qué robot tenés. Por eso adaptarse no depende del robo.
- [P] Todo ataque tiene una respuesta barata: armadura, escudo, moverse o cortar la línea de tiro.

**Puntería:** *guiada* sigue a la unidad; *fija* pega en las casillas elegidas. Ver
[puntería](mecanicas.md#puntería).

## Cartas

### Tropas

Se juegan en la fase **Desplegar**. Estadísticas y conducta en [personajes.md](personajes.md#tropas).

| Carta | Energía | Función | Se contrarresta con |
|---|---|---|---|
| Colibrí | 2 | Hostigar | Área |
| Lince | 4 | Amenazar al principal | Escudo, ataques a distancia |
| Muralla | 3 | Cerrar una casilla | Saltadoras, rodearla |
| Chatarrero | 3 | Ocupar depósitos | Cualquier ataque de alcance |
| Nodriza | 3 | Reparar | Eliminarla primero |
| Faro | 3 | Aumentar el daño aliado | Área |
| Torreta | 3 | Atacar por encima de los obstáculos | Cualquier disparo: tiene 3 de vida |

### Ataques

Se resuelven en la fase **Atacar**, salvo Mina. Salen desde tu principal.

| Carta | Energía | Puntería | Efecto | Intención | Se contrarresta con |
|---|---|---|---|---|---|
| Ráfaga | 1 | Guiada | 3 balístico, alcance 3 | Gastar la energía sobrante | Armadura |
| Mina | 1 | Casilla | Fase Desplegar. 4 energía a la primera unidad rival que la pise | Castigar rutas obvias | Es visible: rodearla o destruirla de un disparo |
| Granada | 2 | Fija, cruz | 4 balístico, alcance 3 | Pegarle a grupos | Moverse, armadura |
| Golpe de Pistón | 2 | Guiada | 5 balístico, alcance 1, empuja 1 | Premiar el riesgo de acercarse | Distancia, Orugas |
| Misil Cazador | 3 | Guiada | 5 balístico, alcance 5 | Alcanzar a quien huye | Obstáculos, Señuelo |
| Lanza Térmica | 3 | Fija, línea | 6 energía, alcance 4 | Anticipar al rival | Salir de la línea |
| Sobrecarga | 5 | Fija, casilla | 9 energía, alcance 3 | Golpe decisivo si acertás | Moverse, escudo |

### Defensas

Se resuelven en la fase **Soporte**, sobre tu principal.

| Carta | Energía | Efecto | Intención | Se contrarresta con |
|---|---|---|---|---|
| Impulso | 1 | +2 movimiento este turno | Esquivar o sorprender | Murallas, Pulso EMP |
| Placas de Emergencia | 2 | +3 armadura este turno | Aguantar daño balístico | Energía, penetración |
| Barrera | 2 | +3 escudo este turno | Aguantar daño de energía | Balístico, penetración |
| Señuelo | 2 | Los ataques guiados contra tu principal fallan este turno | Anular misiles | Ataques fijos |
| Reparación | 3 | Repara 6, sin superar la vida máxima | Alargar la partida | Daño sostenido |

### Buffs

Se resuelven en la fase **Soporte**.

| Carta | Energía | Efecto | Intención | Se contrarresta con |
|---|---|---|---|---|
| Munición Perforante | 2 | Tu principal tiene +2 penetración este turno | Responder antes de comprar un arma | No depender de defensas |
| Sobremarcha | 2 | +2 al ataque básico, este turno y el siguiente | Premiar buenas posiciones | Alejarse |
| Módulo de Combate | 2 | Una tropa aliada: +3 vida y +1 daño, permanente | Invertir en una tropa | Destruirla |

El Módulo de Combate solo suma daño a las tropas que atacan.

### Debuffs

Se resuelven en la fase **Soporte**. El alcance se mide desde las posiciones de inicio del turno.

| Carta | Energía | Efecto | Intención | Se contrarresta con |
|---|---|---|---|---|
| Corrosión | 2 | Una unidad a 3: -2 armadura y -2 escudo, este turno y el siguiente | Abrir a robots defensivos | Movilidad en vez de defensas |
| Interferencia | 2 | Los ataques guiados rivales tienen -2 alcance este turno | Acercar o alejar la pelea | Ataques fijos |
| Pulso EMP | 3 | Una unidad a 3: -2 movimiento este turno | Preparar un ataque fijo | Orugas |

## Piezas del hangar

Se equipan en la fase **Equipar**. [D] Tres ranuras: arma, armadura y piernas.

### Equipo inicial

| Ranura | Pieza | Efecto |
|---|---|---|
| Arma | Arma de serie | 3 balístico, guiada, alcance 3 |
| Armadura | Ninguna | Sin defensas |
| Piernas | De serie | Sin bonos |

No ocupa lugar en el hangar ni devuelve chatarra al reemplazarla.

### Armas

Reemplazan el ataque básico, que es gratis todos los turnos.

| Pieza | Chatarra | Puntería | Efecto | Cuándo comprarla |
|---|---|---|---|---|
| Cañón Riel | 6 | Fija, línea | 5 balístico, alcance 5, penetración 2 | El rival tiene armadura o se queda quieto |
| Enjambre de Plasma | 5 | Guiada | 4 energía, alcance 4 | El rival compró armadura o se mueve mucho |
| Mortero Nova | 6 | Fija, cruz | 4 balístico, alcance 4, ignora obstáculos | El rival se cubre o agrupa tropas |

La penetración del Cañón Riel vale solo para el ataque básico.

### Armaduras

| Pieza | Chatarra | Efecto | Cuándo comprarla |
|---|---|---|---|
| Blindaje Compuesto | 5 | +2 armadura | El rival hace daño balístico |
| Escudo de Fase | 5 | +2 escudo | El rival hace daño de energía |
| Placa Mixta | 6 | +1 armadura, +1 escudo, repara 1 por turno | El rival mezcla daños o la partida se alarga |

### Piernas

| Pieza | Chatarra | Efecto | Cuándo comprarla |
|---|---|---|---|
| Propulsores | 4 | +1 movimiento | Necesitás esquivar o disputar depósitos |
| Orugas | 4 | +1 armadura, inmune a empujes y a perder movimiento | Querés sostener una posición |
| Saltadoras | 5 | Atraviesa obstáculos y unidades; no puede terminar sobre ellos | El rival cierra zonas |

## Desbloqueos

[D] Se ganan cartas y piezas en el torneo. [P] Reparto:

| Momento | Cartas | Piezas |
|---|---|---|
| Inicio (16 y 6) | Colibrí, Muralla, Torreta, Chatarrero, Nodriza, Ráfaga, Granada, Golpe de Pistón, Misil Cazador, Lanza Térmica, Impulso, Placas de Emergencia, Barrera, Reparación, Munición Perforante, Sobremarcha | Cañón Riel, Enjambre de Plasma, Blindaje Compuesto, Escudo de Fase, Propulsores, Orugas |
| Vencer a Óxido | Mina, Módulo de Combate, Corrosión | Placa Mixta |
| Vencer a Voltaje | Lince, Señuelo, Interferencia | Saltadoras |
| Vencer a Relevo | Faro, Sobrecarga, Pulso EMP | Mortero Nova |

- [N] En el torneo, el Hangar muestra lo bloqueado atenuado y con el rival que lo guarda.
- [D] El modo libre ofrece todas las cartas y piezas. Sus mazos se guardan aparte de los del torneo.

## Mazos iniciales de ejemplo

Usan solo cartas disponibles desde el inicio.

| Carta | Vanta: Asalto veloz | Bastión: Línea firme | Aguja: Tiro largo | Ariete: Choque frontal | Colmena: Colonia | Forja: Taller móvil |
|---|---|---|---|---|---|---|
| Colibrí | 2 | 1 | 0 | 2 | 2 | 1 |
| Muralla | 0 | 2 | 2 | 0 | 2 | 1 |
| Torreta | 0 | 2 | 2 | 1 | 2 | 1 |
| Chatarrero | 2 | 1 | 1 | 2 | 2 | 2 |
| Nodriza | 0 | 1 | 0 | 1 | 2 | 1 |
| Ráfaga | 2 | 2 | 2 | 2 | 2 | 2 |
| Granada | 1 | 2 | 1 | 1 | 1 | 1 |
| Golpe de Pistón | 2 | 0 | 0 | 2 | 0 | 0 |
| Misil Cazador | 2 | 1 | 2 | 0 | 1 | 2 |
| Lanza Térmica | 1 | 2 | 2 | 1 | 1 | 2 |
| Impulso | 2 | 0 | 1 | 2 | 1 | 1 |
| Placas de Emergencia | 1 | 2 | 1 | 1 | 1 | 1 |
| Barrera | 1 | 2 | 1 | 1 | 1 | 1 |
| Reparación | 1 | 2 | 1 | 2 | 2 | 2 |
| Munición Perforante | 1 | 0 | 2 | 0 | 0 | 1 |
| Sobremarcha | 2 | 0 | 2 | 2 | 0 | 1 |
| **Total** | **20** | **20** | **20** | **20** | **20** | **20** |

- **Asalto veloz:** Chatarreros a los flancos, presión con Colibríes y Sobremarcha cuando encontrás una buena posición.
- **Línea firme:** Murallas en los accesos, Torretas y una Nodriza detrás y ataques fijos sobre quien intente entrar.
- **Tiro largo:** Murallas y Torretas adelante, y Misil, Lanza o Cañón Riel desde el fondo.
- **Choque frontal:** Impulso para llegar, y Pistón con Ráfaga en el turno en que quedás pegado.
- **Colonia:** todas las tropas posibles, con Nodrizas que las sostienen.
- **Taller móvil:** Chatarreros primero, dos piezas en los primeros turnos y un poco de todo para adaptarse.

## Aspecto de las cartas

- [D] Ilustración: render de Blender con el modelo real. [P] Ataques, defensas y buffs muestran al principal usándolos.
- [N] Las tropas y la mina muestran su modelo. Las otras 17 se rehacen con `Art/Blender/cartas.py`; después, en Unity,
  menú **CardGame > Actualizar catálogo de arte**.
- [N] El fondo de cada ilustración repite el color del tipo de carta.
- [P] Costo arriba a la izquierda, ilustración al centro, efecto abajo y banda de color según el tipo.
- [P] Balístico y energía se distinguen por color **e** ícono; guiada y fija también llevan ícono propio.
