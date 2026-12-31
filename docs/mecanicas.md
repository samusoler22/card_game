# Mecánicas

Cómo funciona una partida. Robots en [personajes.md](personajes.md); cartas y piezas en [cartas.md](cartas.md).

**[D]** = decidido por vos. **[P]** = propuesta a revisar. **[N]** = propuesta nueva, agregada al escribir este
documento porque faltaba definirla. Todos los números son un punto de partida.

## Nombre

[D] El juego se llama **Scrap: Battle Arena**. [N] En Unity el nombre interno sigue siendo "Duelo de Mechas": los mazos, colores
y avance guardados dependen de él, y cambiarlo los borraría.

## Resumen

[D] Duelo táctico de 1 contra 1, de 10 a 20 minutos. Ambos planean a la vez y en secreto; después se resuelve todo por
fases. El mazo pelea y el hangar adapta tu robot al del rival.

## Victoria

- [D] Gana quien destruye al robot principal rival.
- [P] Si caen los dos en el mismo turno, gana el que quedó con menos daño sobrante; si es igual, empate.
- [P] Desde el turno 11, al cierre ambos principales pierden 2 de vida, luego 4, luego 6, y así.

## Arena

[D] Grilla cuadrada de 7x7 con obstáculos. [D] Hay cuatro arenas. [N] Esta es la **Central**, la del tutorial y la portada:

```
     A  B  C  D  E  F  G
 7   .  .  .  R  .  .  .     R  principal rival
 6   .  .  .  .  .  .  .     V  tu principal
 5   .  #  .  .  .  #  .     #  obstáculo
 4   $  .  #  $  #  .  $     $  depósito de chatarra
 3   .  #  .  .  .  #  .
 2   .  .  .  .  .  .  .
 1   .  .  .  V  .  .  .
```

[P] Las otras tres, en este orden: Desguace, Reactor y Glaciar.

```
     A  B  C  D  E  F  G          A  B  C  D  E  F  G          A  B  C  D  E  F  G
 7   .  .  .  R  .  .  .          .  .  .  R  .  .  .          .  .  .  R  .  .  .
 6   .  #  .  .  .  #  .          .  .  .  .  .  .  .          $  .  .  .  .  .  .
 5   .  .  #  .  #  .  $          .  $  .  #  .  $  .          .  .  #  .  .  #  .
 4   #  .  .  $  .  .  #          #  .  .  #  .  .  #          .  .  .  $  .  .  .
 3   $  .  #  .  #  .  .          .  $  .  #  .  $  .          .  #  .  .  #  .  .
 2   .  #  .  .  .  #  .          .  .  .  .  .  .  .          .  .  .  .  .  .  $
 1   .  .  .  V  .  .  .          .  .  .  V  .  .  .          .  .  .  V  .  .  .
```

| Arena | Obstáculos | Depósitos | Cómo se juega | Rivales del torneo |
|---|---|---|---|---|
| Central | 6 | 3 | Equilibrada | Cizalla y Relevo |
| Desguace | 10 | 3 | Poca vista: pelea de cerca y emboscadas | Óxido y Telar |
| Reactor | 5 | 4 | Un muro separa dos carriles; hay más chatarra | Voltaje |
| Glaciar | 4 | 3 | Abierta: conviene el alcance | Ceniza |

- [N] Todas son iguales al girarlas media vuelta, así que nadie arranca con ventaja. Solo cambian la forma y el aspecto, no las reglas.
- [N] En el modo libre se elige la arena, o una al azar en cada partida. En el torneo la define el rival (`Arena`, en
  `Game/Assets/Data/Contenido.asset`).
- [N] La forma de cada una está en `Game/Assets/Scripts/Core/Board.cs`; los colores y modelos, en `Game/Assets/Scripts/View/ArenaLook.cs`.
- [P] Movimiento y alcance se cuentan en casillas ortogonales, sin diagonales.
- [P] Hay una sola unidad por casilla. Los obstáculos no se destruyen.
- [N] Hay línea de tiro si la recta entre los centros de dos casillas no atraviesa un obstáculo. Rozar una esquina no
  la corta. Las unidades tampoco.

## Recursos

| | Energía | Chatarra |
|---|---|---|
| Paga | Cartas | Piezas del hangar |
| Ingreso | 2 en el turno 1, +1 por turno, máximo 8 | 2 por turno, +1 por depósito, +1 por tropa rival destruida |
| ¿Se acumula? | No | Sí |
| Al empezar | 2 | 0 [N] |

- [P] Controlás un depósito si una unidad tuya, principal o tropa, está sobre él al cierre.

## Mano y mazo

- [D] Mazo de 20 cartas, hasta 2 copias.
- [P] Mano inicial de 4 cartas; podés cambiarla entera una vez. Robás 1 por turno, máximo 8 en mano.
- [N] Con la mano llena no robás. Con el mazo vacío tampoco, sin otro castigo.

## Hangar

- [D] Antes de la partida, la pantalla **Hangar** te deja elegir las 8 piezas y las 20 cartas de cada robot. [N] El
  armado se guarda solo y siempre se puede volver al original.
- [D] Tres ranuras: arma, armadura y piernas. [P] Una compra o mejora por turno. [D] Forja puede hacer
  dos, [P] en ranuras distintas: por ejemplo, un arma y unas piernas, o comprar una pieza y mejorar otra.
- [D] La pestaña **Colores** pinta cada robot con un color primario (carrocería), uno secundario (metal y articulaciones) y
  uno terciario (detalles y luces). [N] Hay 21 colores listos y ajuste fino de tono, saturación y brillo. [D] El robot
  gira con la rueda del mouse, [N] arrastrándolo o con las flechas. [N] Los colores valen para el
  torneo y el modo libre, las piezas puestas toman los mismos, y no cambian al rival, a las tropas ni a las reglas.
- [D] La pieza reemplazada vuelve al hangar y devuelve la mitad de su costo, [P] redondeada hacia abajo.
- [D] Mejoras: una pieza puesta se puede subir de nivel con chatarra. [P] Ocupa la compra del turno, el primer nivel
  cuesta 4 y el segundo 6. Cada nivel suma 1 a lo que la pieza ya da: daño del ataque básico, armadura, escudo o movimiento.
- [P] Se llega al nivel 2 si la pieza mejora una sola cosa. Al nivel 1, si mejora armadura y escudo a la vez, si mejora
  movimiento o si ya da 3 o más de una defensa.
- [P] El nivel queda en la pieza aunque la cambies, pero no aumenta lo que devuelve. Taller de Forja también descuenta 1 acá.
- [N] Esa devolución se puede usar para pagar la pieza nueva. Ejemplo: pasar de Blindaje Compuesto a Escudo de Fase
  cuesta 5 - 2 = 3.

## Turno

[D] Ambos planean todo en secreto y se resuelve por fases. [P] 60 segundos en online, sin límite contra la IA.

| Fase | Qué pasa |
|---|---|
| 1. Equipar | Se revelan y aplican las piezas |
| 2. Soporte | Reparaciones, defensas, buffs y debuffs, desde las posiciones de inicio del turno |
| 3. Desplegar | Aparecen tropas y minas |
| 4. Mover | Primero los principales, paso a paso y a la vez; después las tropas |
| 5. Atacar | Todo el daño es simultáneo; después, los empujes |
| 6. Cierre | Se retiran los destruidos, se controlan depósitos, se cobra chatarra y se roba |

- [D] Tu principal se mueve y usa su ataque básico gratis todos los turnos.
- [N] Podés jugar todas las cartas que la energía permita.
- [N] Nada se destruye hasta el cierre: una unidad sin vida todavía actúa ese turno, y no se la puede reparar.

### Despliegue

- [P] A 2 casillas o menos de donde tu principal empezó el turno. Máximo 4 tropas por jugador; las minas no cuentan.
- [N] No se puede desplegar sobre obstáculos, unidades, minas ni depósitos.
- [N] Una tropa recién desplegada ocupa su casilla, pero actúa y aplica sus efectos desde el turno siguiente.
- [P] Si ambos despliegan en la misma casilla, se anulan: vuelve la energía y [N] las cartas a la mano.

### Movimiento y choques

- [P] Al planear marcás el recorrido casilla por casilla. Si algo lo bloquea, la unidad frena antes.
- [P] Dos principales, o dos tropas rivales, que van a la misma casilla o se cruzan: ambos frenan antes.
- [P] Como los principales se mueven primero, le ganan la casilla a cualquier tropa que quisiera entrar.
- [N] Si dos tropas del mismo jugador van a la misma casilla, pasa la más antigua y la otra espera.
- [N] Las minas son visibles. Dañan a la primera unidad rival que las pisa, no la frenan (salvo el Cepo) y se gastan. También se activan
  si la unidad llega empujada, pero no si las Saltadoras le pasan por encima.
- [D] Las minas rivales se pueden destruir de un disparo, sin que dañen a nadie. Sirve cualquier ataque de tu principal
  con alcance y línea de tiro, incluso los guiados. [N] Como se ataca después de mover, el paso queda libre el turno
  siguiente. Tus ataques no rompen tus propias minas, y las tropas no les disparan.
- [N] Si algo interrumpe un salto en el aire, la unidad vuelve a la última casilla libre de su recorrido.

### Conducta de las tropas

- [D] Son automáticas y su conducta se muestra antes de confirmar.
- [N] Toman el camino más corto. Si ya tienen a su objetivo en alcance y a la vista, no se mueven.
- [N] Rodean a las demás unidades. Si no hay camino libre, se quedan quietas. No esquivan minas.
- [N] Desempate de objetivo: el principal, luego la unidad con menos vida, luego la de más a la izquierda.

## Puntería

[D] Depende del arma.

| Tipo | A qué apunta | Acierta si... |
|---|---|---|
| Guiada | Una unidad o una mina rival | Tras moverse, sigue en alcance y a la vista |
| Fija, casilla | Una casilla | Hay una unidad rival ahí |
| Fija, línea | Una dirección recta | Hay rivales en ella; los daña a todos y se corta en un obstáculo |
| Fija, cruz | Una casilla y sus 4 vecinas | Hay rivales en esas casillas |

- [N] El alcance se mide desde donde terminó el atacante. Si la casilla elegida quedó fuera de alcance o de vista, el
  disparo se pierde. En las líneas, la dirección se conserva y sale desde la posición final.
- [N] Los ataques no dañan a los propios. La energía de un ataque fallado no se devuelve.
- [N] El empuje aleja en línea recta desde el atacante. Si la casilla está ocupada o fuera de la arena, no pasa nada.
  El arrastre hace lo mismo, pero hacia el atacante.
- [P] Algunas armas debilitan al objetivo durante el turno siguiente: el Rociador Ácido le baja las defensas y el
  Criocañón, el movimiento. Las Orugas resisten el freno.
- [N] Las Espinas devuelven daño por cada ataque recibido, aunque el robot caiga ese turno. Ninguna defensa lo reduce.
- [N] Una tropa que explota se destruye en el cierre y no le da chatarra al rival.

### Habilidades de los robots

Qué hace cada una está en [personajes.md](personajes.md#principales). Cuándo actúan:

- [N] **Dos formas** (Jano, Azor): cambian solas, por turno impar o par. El panel muestra la forma actual y la siguiente.
- [N] **Inmersión** (Náutilo): se decide en Soporte. Cuenta como atacar el ataque básico y toda carta de ataque; las minas y las
  tropas no. Bajo el agua lo alcanzan los ataques fijos, las minas y los rivales que lo rozan.
- [N] **Dentellada** (Piraña) y **Telaraña** (Tejedora): actúan al moverse. Los empujes no cuentan.
- [N] **Gravedad** (Órbita): actúa cuando ya se movieron principales y tropas. Dos que irían a la misma casilla se frenan entre sí.
- [N] **Cosecha** (Parca) y **Zarpazo** (Nemea): actúan después del daño y las reparaciones del turno. Si dos Nemeas se saltan
  a la vez, chocan y ninguna avanza.
- [N] **Renacer** (Brasa): actúa en el cierre, también contra la sobrecarga de la arena. Si dos renacen a la vez, se queman las dos.
- [N] **Repetición** (Eco): los dos disparos son del mismo turno y cuestan una sola vez.

## Daño

[D] Balístico contra **armadura**; energía contra **escudo**. La penetración ignora parte de la defensa.

> Daño final = daño - (defensa - penetración). La resta entre paréntesis no baja de 0 y el daño final no baja de 1.

- [N] Las reducciones que no son defensa, como la pasiva de Vanta, se aplican al final, también con mínimo 1.
- [N] Los bonos se suman entre sí. Defensa y movimiento nunca bajan de 0.

| Ejemplo | Cuenta | Daño |
|---|---|---|
| Arma de serie contra 2 de armadura | 3 - 2 | 1 |
| Cañón Riel contra 2 de armadura | 5 - (2 - 2) | 5 |
| Enjambre de Plasma contra 2 de armadura y 0 de escudo | 4 - 0 | 4 |

## Información visible

- [D] Del rival ves las piezas puestas, la chatarra y la energía; no ves su mano ni su hangar.
- [P] También ves la cantidad de cartas en mano, la vida y los efectos activos de cada unidad.

## Ejemplo de turno

Turno 5: ambos tienen 6 de energía. No hay más unidades que estas:

| | Vos | Rival |
|---|---|---|
| Principal | Vanta en C2, 30 de vida | Bastión en D6, 34 de vida |
| Piezas | Equipo inicial | Blindaje Compuesto (2 de armadura) |
| Chatarra | 5 | 3 |
| Tropas | Ninguna | Colibrí en E5 |

**Planes secretos**
- **Vos:** comprás Enjambre de Plasma, jugás Sobremarcha (2), Colibrí en B2 (2) y Ráfaga a Bastión (1). Recorrido:
  C2, D2, D3, D4. Ataque básico a Bastión.
- **Rival:** no compra ni se mueve. Juega Muralla en D5 (3) y Granada fija con centro en D3 (2). Ataque básico a Vanta.

**Resolución**
1. **Equipar:** tu arma pasa a energía y te quedan 0 de chatarra.
2. **Soporte:** tu ataque básico sube de 4 a 6.
3. **Desplegar:** aparecen tu Colibrí en B2 y la Muralla en D5. Actúan desde el turno siguiente.
4. **Mover:** Vanta recorre 3 casillas, llega al depósito D4 y activa Estela. Bastión no se movió: tiene 3 de armadura y
   1 de escudo. El Colibrí rival ya te tiene a 2 casillas y no se mueve.
5. **Atacar:**
   - A Bastión: Enjambre 6 - 1 = **5**, Ráfaga 3 - 3 = 0, que sube al mínimo **1**. Pasa de 34 a **28**.
   - A Vanta: Granada 4 (D4 está en la cruz), reducida a **2** por Estela; arma de serie **3**; Colibrí **2**.
     Pasa de 30 a **23**.
6. **Cierre:** controlás D4 y cobrás 2 + 1: quedás con **3** de chatarra. El rival cobra 2 y queda con **5**.

**Qué muestra:** con el arma de serie, tu básico habría hecho 5 - 3 = 2 en vez de 5. Cambiar de pieza valió la pena, pero
terminar en el depósito te dejó dentro de la Granada.

## IA

- [D] Primero se juega contra la IA; el online llega después.
- [P] No ve tu plan, tu mano ni tu hangar. Prueba varios planes propios contra respuestas probables tuyas y elige el mejor.
- [P] La dificultad regula cuántos planes evalúa, no le da ventajas ocultas.

## Torneo

- [D] Serie de rivales con estilos propios; vencerlos desbloquea cartas y piezas.
- [P] Son 6, en orden, y cada uno entrega 4 cartas y 1 o 2 piezas. Si perdés, reintentás sin penalidad.
- [D] Es un modo aparte: en el **modo libre** está todo desbloqueado y se elige cualquier rival.
- [D] Detrás del menú principal, Vanta y Bastión pelean en la arena. Con **Reducir movimiento** quedan frente a frente.
- [D] Para elegir robot y rival se muestran ilustraciones: primer plano en pose de combate, con su arma y un fondo propio.
  [N] Se dibujan con el modelo real, así que muestran los colores elegidos en el Hangar.
  [D] Al pasar el mouse, el robot cobra vida y hace su gesto de guerra: [N] rugido, golpe, disparo, aleteo o embestida según
  cuál sea. Después vuelve a la pose. Con **Reducir movimiento** queda quieto.
- [D] El menú principal lleva a cada modo, y cada uno tiene su propia pantalla para elegir robot, mazo y rival.
- [N] A los rivales vencidos se los puede volver a enfrentar, sin repetir el premio.
- [N] La dificultad se elige en cada partida. Se puede reiniciar el torneo: se pierden los premios y sus mazos.
- Ver [rivales](personajes.md#rivales-del-torneo) y [desbloqueos](cartas.md#desbloqueos).

## Tutorial

- [D] Es breve y opcional: tiene su propia entrada en el menú, nunca se abre solo y se puede saltar en cualquier momento.
- [N] Es una pelea de 3 turnos con Vanta contra un Bastión de 14 de vida que siempre hace lo mismo. Cada paso explica una
  cosa, señala qué tocar y solo deja hacer eso.
- [N] Enseña a moverse y ocupar un depósito, el ataque básico, las cartas, comprar armadura contra un arma balística,
  desplegar una tropa, ver las amenazas y tirar la Granada adonde va a estar el rival.
- [N] No cuenta para el torneo ni cambia tus mazos. Usa los números originales aunque edites `Contenido.asset`.

## Cómo se ve una partida

- [D] Mesa que proyecta la arena holográfica; cámara diagonal con acercamientos en golpes fuertes, desactivables en Opciones.
- [N] La cámara se acerca una vez por turno como mucho: al golpe más fuerte contra un robot principal, si hace 5 o más de
  daño, o a su destrucción. Ese disparo se muestra último; el daño sigue siendo simultáneo.
- [D] Al pasar el mouse por una carta o pieza aparece una explicación completa, en la partida y en el Hangar.
- [D] El registro dice por qué falló cada ataque: lejos, tapado, Señuelo, sumergido, Interferencia o casilla vacía.
- [P] Abajo, tu mano y energía. A la izquierda, tu robot y hangar. A la derecha, el rival, sus piezas y chatarra.
- [P] Al planear se ven tu destino, las casillas amenazadas y lo que hará cada tropa.
- [P] Al resolver hay una barra con las 6 fases, velocidad x1 o x2 y un registro de lo ocurrido.

## Dudas para probar en gris

- ¿Vanta tiene demasiada ventaja por llegar al depósito central en el turno 1?
- ¿Señuelo es muy fuerte al anular todos los ataques guiados por 2 de energía?
- ¿Bastión se vuelve pasivo por premiarse quedarse quieto?
- ¿Alcanza la chatarra para dos o tres cambios de estrategia por partida?
