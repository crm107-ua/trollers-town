# Servidor de Trollers Town · 0.11.3

Un binario de Go sirve la [compilación WebGL](../docs/WEB.md) y mantiene **3 salas de hasta 5 jugadores cada una** compartidas por **Todos contra todos** y **Zombis**. Al crear una sala se fija su modo. Cada personaje solo puede estar reservado por un jugador en esa sala. Las salas viven en memoria y se liberan al salir el último jugador o, en Zombis, como máximo 50 segundos después de la derrota. Reiniciar el proceso corta las conexiones y pierde las partidas activas. Usa una sola instancia de PM2 para que todas las conexiones compartan las salas.

## Prueba local

El [módulo](go.mod) requiere Go 1.22 o posterior y Gorilla WebSocket 1.5.3. Ejecuta los comandos desde la raíz del repositorio. La primera descarga de la dependencia requiere acceso al registro de módulos si todavía no está en la caché.

```sh
cd server
go test -count=1 -v ./...
go test -race -count=1 ./...
go run .
```

La segunda prueba necesita un entorno de Go con soporte para el detector de carreras. El arranque predeterminado usa los datos del repositorio y escucha en `127.0.0.1:4644`. Prueba [el estado local](http://127.0.0.1:4644/health) desde otra terminal. Para jugar en [el navegador](http://127.0.0.1:4644/) también debe existir `Builds/Web/index.html` junto a los recursos de `Builds/Web/Build/`.

Las pruebas de [partidas](game_test.go), [entrega web y aforo](delivery_test.go), [cooperativo](zombies_test.go), [reanimación](zombies_aid_test.go) e [invitaciones](invitation_test.go) se ejecutan sin abrir Unity.

| Prueba | Qué comprueba |
|---|---|
| `TestRooms` | Límite de salas, duplicados, aforo, entrada, salida y liberación de una sala vacía. |
| `TestWorld` | Datos de Ibi, desplazamiento inválido, recogida simultánea del mismo objeto, reposición, disparo, cadencia, baja, recarga, reaparición y altura de los muros. |
| `TestSocket` | Dos clientes contra un servidor HTTP temporal. Reciben el saludo, crean una sala, se unen y liberan la sala al desconectar. |
| `TestWebGL` | Respuestas de portada y estado, tipos MIME, gzip, longitud comprimida y lecturas parciales de los recursos de Unity. Rechazo de archivos ajenos a la lista pública. |
| [`TestDetour`](cmd/revive/nav_test.go) | La sonda de reanimación alcanza los dos puntos de reunión desde las 87 posiciones centrales y desde una esquina junto a un obstáculo. Usa la geometría del servidor. |
| `TestAllSeats` | Ocupación de las 15 plazas, arma inicial, rechazo de nuevas entradas al llenarse las salas y liberación tras salir. |
| `TestReplenish` | Descarte de una orden de otra vida, recogida de munición, aumento de reserva y reposición en su momento. |
| `TestReservations` | Exclusividad en ambos modos, dos cambios simultáneos al mismo personaje, liberación y modo de la sala. |
| `TestWebRoomChat` | Aislamiento de salas, autor, longitud Unicode, límite de envío y desconexión. |
| `TestWebDynamicHorde` | Entradas y salidas durante la oleada, jugadores caídos y perímetro. |
| `TestSprint` | Consumo de energía al correr, límite de velocidad al agotarse y recuperación al caminar. |
| `TestCoop` | Cuenta atrás, suministros, paredes, ausencia de fuego amigo, daño, caída y reaparición de un compañero al comenzar la siguiente ronda. |
| `TestHordeDefeat` | Derrota con uno, dos y cinco jugadores quietos. Una partida terminada rechaza nuevas entradas. |
| `TestHordeNavigation` y `TestHordeDistricts` | Rodeo de un muro, acceso desde distintas calles y límites de la horda en rondas avanzadas. |
| `TestCoopAwayFromPlaza` | Reaparición del compañero e infectados cerca de quien sobrevive fuera de la plaza. Derrota al caer el último jugador tras una desconexión. |
| `TestHordeStyles` | Presencia de los seis estilos de infectado y límites de velocidad y salud en la primera ronda. |
| `TestKitDistribution` | Botiquines exclusivos de Zombis en la Palla y otros sectores, límite de dos por jugador, suministros de ronda y reposición. |
| `TestReviveRequirements` | Distancia, paredes, vida vigente, estado de los dos jugadores, consumo de un solo botiquín ante peticiones simultáneas, equipo y escudo al disparar. |
| `TestWaveRescueInventory` | Reaparición automática con 100 de salud y conservación de armas y botiquines. |
| `TestDefeatRelease` | Derrota inmediata, rechazo de rescates posteriores, liberación automática y nueva partida en la misma conexión. |
| `TestNickname` | Filtrado de etiquetas, espacios y caracteres no admitidos y límite de 16 caracteres Unicode. |
| `TestDifficultyLevels` | Cantidad inicial, salud, daño, límites y conservación de la dificultad al unirse o cambiar de personaje. |
| `TestClosedInvitation` | Rechazo de enlaces tras la derrota y tras liberar la sala, sin crear otra partida. |
| `TestInvitationSocket` | Dos clientes contra un servidor HTTP temporal mediante la misma [prueba de invitaciones](internal/invite/invite.go) que usa la línea de comandos. |

### Prueba de extremo a extremo con dos clientes

Deja el servidor de pruebas local en marcha y ejecuta estos comandos desde `server/` en otra terminal. Cada programa requiere una dirección local explícita, busca una sala vacía y comprueba que quede libre al salir. El servidor y los clientes deben usar los datos de la misma revisión. Puedes hacer esta prueba sin compilar WebGL.

```sh
go run -mod=readonly ./cmd/probe -url ws://127.0.0.1:4644/v1
go run -mod=readonly ./cmd/horde -url ws://127.0.0.1:4644/v1
go run -mod=readonly ./cmd/revive -url ws://127.0.0.1:4644/v1
go run -mod=readonly ./cmd/invite -url ws://127.0.0.1:4644/v1
```

- [probe](cmd/probe/main.go) coteja las vistas de ambos clientes en **Todos contra todos**. Comprueba daño, puntuación, reaparición con escudo y una recogida visible para ambos. Si el mobiliario corta la visual entre los puntos de aparición, el tirador da tres pasos laterales y espera la confirmación de ambos clientes antes de apuntar. El ensayo `TestFiringPosition` cubre las ocho combinaciones.
- [horde](cmd/horde/main.go) comprueba en **ambos modos** los rechazos por personaje ocupado al crear, unirse y cambiar de personaje. Verifica los cambios válidos y la liberación del personaje anterior. En **Zombis** supera la primera ronda, confirma la cuenta atrás y el inicio de la segunda y deja quietos a los dos jugadores hasta la derrota compartida. Usa `-idle 0` para omitir la espera de la derrota. El valor predeterminado es `35s`.
- [revive](cmd/revive/main.go) hace que ambos jugadores recojan un botiquín y se reúnan en la plaza. Cuando un infectado derriba a uno, el otro lo reanima. Los dos clientes comprueban el cambio de vida, los 65 puntos de salud, el escudo, la posición, el inventario conservado y el gasto de un solo botiquín.
- [invite](cmd/invite/main.go) requiere la **sala 3 libre**. Crea y cierra una partida competitiva y vuelve a usar la sala para Zombis en Extrema. Prueba que se rechace la invitación anterior y se acepte la nueva. Coteja dos apodos Unicode, los personajes, la dificultad, los nueve infectados previstos para la primera ronda con dos jugadores, los botiquines y la liberación de la sala. El [cliente de prueba](internal/invite/invite.go) tiene un límite de 12 segundos.

Los cuatro programas deben terminar con `OK`. Para probar en otro puerto, arranca el servidor con `go run . -listen 127.0.0.1:4699` y sustituye `4644` por `4699` en las cuatro direcciones. La comprobación de HTTPS y del proxy WebSocket se realiza después de publicar.

## Contrato de red

[main.go](main.go) implementa HTTP, WebSocket y el reparto de mensajes. [game.go](game.go) mantiene el estado de cada sala y valida las acciones. [zombies.go](zombies.go) administra las rondas, el daño y los suministros. [zombies_nav.go](zombies_nav.go) gestiona la persecución por las calles y [zombies_aid.go](zombies_aid.go) reparte los botiquines y valida las reanimaciones.

La tabla recoge las rutas previstas para la publicación. El cliente web intenta conectar a `wss://game.trollers.es/v1` salvo cuando se abre desde una dirección de bucle local en el puerto `4644`. En ese caso usa `ws://` con el mismo host y puerto. El cliente de escritorio permite elegir **Túnel local** para conectar a `ws://127.0.0.1:4644/v1`. Las pruebas locales son independientes de la disponibilidad del dominio público.

| Ruta pública configurada | Respuesta esperada |
|---|---|
| `https://game.trollers.es/` | Portada y recursos incluidos en la lista `mimeOf`. Los estáticos admiten GET y HEAD. |
| `https://game.trollers.es/health` | JSON sin caché. Por ejemplo, `{"version":"0.11.3","rooms":[2,0,1],"capacity":5,"limit":3}`. Cada posición de `rooms` cuenta jugadores conectados. |
| `wss://game.trollers.es/v1` | Mensajes JSON de texto. En desarrollo local usa `ws://127.0.0.1:4644/v1`. |

Al conectar se recibe `lobby` y, mientras se permanezca en la antesala, una actualización por segundo. Los mensajes `lobby`, `error` y `state` incluyen cinco listas de tres elementos. Para una sala `Room` de 1 a 3, usa el índice `i = Room - 1`.

- `Rooms[i]` indica el número de jugadores. Un cero significa que el número de sala está libre para cualquier modo.
- `Modes[i]` indica el modo de la sala ocupada. `0` corresponde a **Todos contra todos** y `1` a **Zombis**.
- `Difficulties[i]` identifica la dificultad de Zombis. Se usa 0 también al competir y en salas libres.
- `Seeds[i]` contiene el identificador público de la partida. Es cero cuando la sala está vacía o la partida ha terminado.
- `Taken[i]` indica qué personajes están reservados. Para un `Actor` de 0 a 17, la expresión `(Taken[i] & (1 << Actor)) != 0` indica que está ocupado.

El ejemplo crea una partida de **Zombis** en dificultad Difícil en la primera sala con el personaje 4 y un apodo.

```json
{"Op":"create","Room":1,"Actor":4,"Mode":1,"Difficulty":2,"Nick":"Brisa"}
```

| `Op` del cliente | Campos y comportamiento |
|---|---|
| `list` | Solicita `lobby` desde la antesala. |
| `create` | Envía `Room`, `Actor` y `Mode`. Puedes añadir `Nick` y, en Zombis, `Difficulty`. El servidor crea la partida en una sala libre y asigna `Seed`. El modo predeterminado es 0. |
| `join` | Envía `Room` y `Actor`. Admite `Nick` opcional y `Seed` al entrar por invitación. Conserva el modo y la dificultad originales. El primer `state` confirma la entrada o creación. |
| `actor` | Envía `Actor` durante una partida. El cambio a un personaje libre deja disponible el anterior. Se confirma en `Players`. |
| `chat` | Envía `Text` con hasta 96 caracteres. El servidor obtiene identidad y sala del socket. |
| `move` | Envía `Life`, `X`, `Y`, `Z`, `Yaw` y `Pitch`. Posición en metros y orientación en grados. Se ignora `Actor`. |
| `take` | Envía `Life` y `Site`. Se exige un objeto disponible a 2,65 m o menos y visibilidad hasta él. |
| `revive` | Solo en Zombis. Envía tu `Life` actual y en `Target` el `Id` del compañero caído. |
| `equip` / `reload` | Ambas requieren `Life`. Para equipar, añade `Gun` entre 0 y 4. |
| `fire` | Envía `Life`, `Gun` y una dirección unitaria `DX`, `DY`, `DZ`. El servidor comprueba la munición, la cadencia, la dirección, el alcance y las paredes. |
| `leave` | Sale de la sala y vuelve a `lobby` en la misma conexión. |

Un rechazo devuelve `Op: "error"` y el motivo en `Error`. Si otro jugador ya ocupa el personaje solicitado al crear, entrar o cambiar, el servidor devuelve `Ya elegido`. El cliente puede actualizar el selector con `Taken`. El servidor decide la reserva al procesar cada orden, incluso si dos clientes solicitan el mismo personaje a la vez.

### Apodos e invitaciones

`Nick` se fija al crear la partida o unirse. El servidor elimina las etiquetas, reúne los espacios consecutivos y admite letras, números, punto, guion y guion bajo, hasta 16 caracteres Unicode. Si queda vacío, Unity muestra el nombre del personaje. El jugador puede cambiar de personaje conservando su apodo. Para identificarlo se usa `Id`.

En una partida en línea, **Tab** muestra los jugadores mientras se mantiene pulsada. **I** o **Esc → Compartir sala** copian una dirección legible como `https://game.trollers.es/sala/1/123456789/zombis`. El último tramo usa `versus` en Todos contra todos. El cliente sigue aceptando el formato de consulta anterior para que no caduquen los enlaces ya compartidos. Si el navegador bloquea el portapapeles, [la página](../scripts/web/index.html) muestra el enlace seleccionado y admite **Ctrl+C** o **⌘C**. Para reproducir la invitación en un servidor local, sigue la [guía web](../docs/WEB.md#elegir-servidor).

[Invitar.cs](../Trollers%20Town/Assets/Trollers/Runtime/Invitar.cs) lee la ruta `/sala/{número}/{partida}/{zombis|versus}` y mantiene `sala`, `partida` y `modo` para enlaces antiguos. La aplicación de escritorio admite la URL pública completa entre comillas como argumento o con `--invite="URL"`. [El vestíbulo](../Trollers%20Town/Assets/Trollers/Runtime/Vestibulo.cs) contrasta el modo y la partida con `Modes` y `Seeds` y pide confirmar la entrada. Si el usuario pulsa **Unirse**, [el cliente](../Trollers%20Town/Assets/Trollers/Runtime/Salas.cs) envía `partida` como `Seed` en la orden de entrada.

```json
{"Op":"join","Room":1,"Actor":6,"Seed":123456789,"Nick":"Luna"}
```

El servidor rechaza con `La invitación ha caducado.` una petición con `Seed` distinto de cero cuando la partida ya terminó, la sala está libre o el identificador ha cambiado. Sin `Seed` o con valor cero se solicita la entrada ordinaria desde la lista. El identificador es público. La invitación no reserva una plaza y cualquier jugador puede solicitar entrar desde la lista.

### Estado de la partida

La simulación emite `state` hasta **16 veces por segundo**. Cada mensaje identifica al receptor mediante `Id` y contiene `Room`, `Mode`, `Difficulty`, `Seed`, `Age` en segundos, `Rev` y `Players`. Busca al jugador por su `Id`, independientemente del orden de la lista. Su `Life` aumenta al reaparecer. Las órdenes de movimiento, inventario, disparo y reanimación de vidas anteriores se descartan.

`Energy` va de 0 a 100. El servidor calcula el gasto al correr según la distancia recorrida y recupera energía al caminar o parar. `Shield` indica los segundos de protección restantes. Disparar cancela el escudo únicamente en **Todos contra todos**. `Reload` indica la fracción de recarga pendiente. En **Todos contra todos**, `Dead` cuenta los segundos hasta la reaparición.

Cuando cambia `Rev`, sustituye la lista de objetos por `Loot`. Entre revisiones conserva la anterior. Cada entrada asocia `Site`, índice desde cero en `spots`, con `Kind`. Los tipos 0 a 4 son armas, el 5 es munición y el 6 es un botiquín exclusivo de **Zombis**. El servidor programa la reposición ordinaria tras 18 a 30 segundos. En **Zombis**, los suministros adicionales se renuevan al comenzar cada ronda. Si el cliente se retrasa, puede saltarse fotogramas de estado.

### Mensajes y límites

[chat.go](chat.go) envía un mensaje a los miembros de la partida en curso. El emisor también recibe el mensaje confirmado. El campo `Op` vale `chat` y los campos de salida son `Room`, `Seed`, `Id`, `Actor`, `Nick` y `Text`. Hay un aviso `chatWait` si se supera un mensaje por segundo en una conexión. El servidor no almacena conversaciones.

El perímetro convexo de [termino.go](termino.go) y [Termino.cs](../Trollers%20Town/Assets/Trollers/Runtime/Termino.cs) usa los mismos ocho vértices en metros. Se conservan los índices de Armeros y se omiten los sitios con menos de dos metros de margen. El cliente desliza al jugador a lo largo del borde. El servidor rechaza salidas, filtra apariciones y valida los desplazamientos con tolerancia de red sobre 4,1 y 7,6 m/s.

### Relevo del anfitrión

El servidor ordena los identificadores por admisión y calcula `Host` como el menor `Id` aún presente en la sala. El campo se emite en cada estado. No depende del apodo, el personaje, la salud ni la persona que conserva la pestaña en primer plano. El cliente no puede enviar una orden para convertirse en anfitrión.

Tanto `leave` como el cierre del WebSocket liberan el personaje y transfieren la insignia sin cambiar semilla, dificultad, inventario ni oleada. Si la red se corta sin avisar, la comprobación de actividad puede tardar hasta 25 segundos. El último participante retira la sala. El servidor sigue siendo responsable de la simulación.

`TestHostSocketLoss` interrumpe conexiones reales y la sonda de invitación comprueba el relevo sucesivo en los dos modos.

### Clasificación y avisos en directo

[feed.go](feed.go) conserva en la sala los seis últimos sucesos durante seis segundos. Los clientes reciben el mismo campo opcional `Events` y deduplican por `Seq` dentro de la partida. El campo `At` usa el reloj `Age`. Tanto el apodo como el índice de personaje se copian al producirse el suceso para soportar cambios y desconexiones.

| Kind | Acción | Source | Target |
| --- | --- | --- | --- |
| 1 | Baja en competición | Tirador | Jugador abatido |
| 2 | Infectado abatido | Tirador | 0 |
| 3 | Mordedura mortal | 0 | Jugador caído |
| 4 | Reanimación con botiquín | Ayudante | Compañero reanimado |

`Score` cuenta las bajas. `Saves` cuenta los rescates que hizo el jugador y `Revives` las veces que volvió a la partida cooperativa. Los rechazos no puntúan. El cliente solo dibuja los últimos avisos y obtiene la clasificación de `Players`. `DX`, `DY` y `DZ` representan la dirección validada del último disparo y permiten reproducir efectos al aumentar `Shots`.

La sonda `go run ./cmd/invite -url ws://127.0.0.1:4644/v1` comprueba además en ambos modos que cinco jugadores pueden entrar, que el sexto recibe «Sala completa.» y que puede ocupar una plaza liberada sin reutilizar otra partida.

### Dificultad de Zombis

El valor de `Difficulty` se decide al crear una sala de Zombis. El valor predeterminado es **0, Normal**. Los porcentajes de [zombies.go](zombies.go) se aplican sobre las cifras de la ronda en Normal. El tamaño de la oleada se redondea hacia abajo y la salud y el daño al entero más cercano.

| Nivel | `Difficulty` | Cantidad | Salud | Daño | Velocidad | Tope de velocidad | Intervalo de aparición | Intervalo entre golpes |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Fácil | 1 | 75 % | 78 % | 72 % | 73 % | 4,10 m/s | 115 % | 1,34 s |
| Normal | 0 | 100 % | 100 % | 100 % | 100 % | 5,25 m/s | 79 % | 0,98 s |
| Difícil | 2 | 125 % | 118 % | 129 % | 114 % | 5,62 m/s | 68 % | 0,87 s |
| Extrema | 3 | 150 % | 141 % | 164 % | 127 % | 5,92 m/s | 57 % | 0,77 s |

En todos los niveles hay un máximo de 160 infectados por ronda y 24 simultáneos. El intervalo de aparición tiene un mínimo de 0,21 segundos. Cada vez que cambia la composición del grupo se recalculan las apariciones pendientes descontando bajas y enemigos visibles. Los caídos siguen contando mientras permanezcan en la sala. La cifra base es `jugadores × (4 + 2 × (ronda − 1))`. La velocidad base de los enemigos es 2,45–3,41 m/s más 0,135 m/s por ronda hasta el tope de cada nivel. Las reglas de reanimación y los límites de suministros se mantienen.

### Rondas de Zombis

- `Wave` indica la ronda anunciada y `Break` los segundos que faltan para que empiece. Al despejar una ronda, `Wave` ya muestra la siguiente durante la cuenta atrás.
- `Remaining` suma los infectados vivos y los que faltan por aparecer. `Zombies` contiene solo los vivos. Cada entrada incluye `Id`, `HP`, `MaxHP`, `Style` de 0 a 5, posición `X, Y, Z`, orientación `Yaw`, velocidad `Speed`, aturdimiento en segundos `Stun` y contador de ataques `Attack`.
- El fuego amigo está desactivado. Identifica a los caídos por `HP == 0`. Durante la ronda pueden tener `Dead == 0` aunque sigan en el suelo.
- Si cae todo el equipo, `Over` pasa a verdadero de inmediato, incluso si quedan botiquines. La sala rechaza nuevas entradas y reanimaciones. Al cabo de 50 segundos el servidor libera las plazas y personajes restantes y envía `lobby` por las conexiones WebSocket que sigan abiertas.

### Botiquines y reanimación

Cada jugador puede llevar hasta dos botiquines en `Kits`. **E** envía `take` con el `Site` del botiquín. Si ya hay dos, el objeto queda disponible en la calle. Los botiquines permanentes se reponen en su mismo sitio. Al comenzar cada ronda también pueden aparecer botiquines temporales cerca de los jugadores.

**F** solicita reanimar a un compañero a 3,2 m o menos con el camino despejado. El jugador que ayuda debe estar vivo y llevar al menos un botiquín. El ejemplo corresponde a un jugador en su primera vida que ayuda al compañero con identificador 7.

```json
{"Op":"revive","Life":1,"Target":7}
```

Comprueba el resultado en el siguiente `state`. Una reanimación válida consume un botiquín de quien ayuda. El compañero vuelve donde cayó con 65 de salud y 3 segundos de escudo. Dos solicitudes simultáneas sobre el mismo caído solo consumen un botiquín en total. Las solicitudes inválidas se descartan sin modificar el inventario.

Si alguien sobrevive, los jugadores que sigan caídos vuelven automáticamente con 100 de salud y 3 segundos de escudo al comenzar la siguiente ronda, sin gastar botiquines. En ambos casos aumentan `Life` y `Revives` del jugador recuperado, que conserva armas, munición y botiquines.

### Límites de conexión

Hay 42 conexiones simultáneas como máximo, incluida la antesala. El límite de entrada es de 1250 bytes por mensaje y 80 mensajes por segundo. El servidor envía un ping cada 8 segundos y espera respuesta dentro de 25 segundos. El cliente del navegador responde automáticamente. Se acepta el mismo host de origen, los orígenes locales de desarrollo en el puerto 8765 y clientes sin cabecera `Origin`. El protocolo carece de cuentas y de persistencia de partidas.

## Geometría compartida con Unity

[RoomBake.cs](../Trollers%20Town/Assets/Trollers/Editor/RoomBake.cs) exporta conjuntamente dos archivos. Si cambian las calles o los obstáculos, usa Unity 6000.7.1f1 en una copia de trabajo cerrada. Desde la raíz, define `UNITY` con la ruta del ejecutable del editor y ejecuta el método en modo lote.

```sh
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD/Trollers Town" \
  -executeMethod TT.RoomBake.Export -logFile -
```

- [Armeros.json](../Trollers%20Town/Assets/Trollers/Resources/Armeros.json) contiene 6416 puntos en la exportación actual. Los primeros 87 forman la zona central y los primeros 8 se reservan para aparecer. La exportación comprueba suelo, pendiente y espacio libre. Las posiciones 12 y 17 se desplazaron al acceso de la sede para que no quedaran tras la fachada noreste. Al volver a exportar comprueba las rutas con `go test ./cmd/revive` desde esta carpeta.
- [paredes.bin](paredes.bin) contiene 69 010 segmentos. Cada registro ocupa 24 bytes con seis enteros de 32 bits con signo en orden de bytes little-endian. Los valores son `x1, z1, x2, z2, altura mínima, altura máxima` en centímetros. El servidor los indexa en celdas de 24 m.

El exportador calcula los índices sobre el trazado original y luego aplica el mismo terreno y los volúmenes del templo que el cliente. La actualización del sector 1 conserva las 6416 posiciones en planta, modifica 22 alturas de reparto e incorpora 24 segmentos de colisión.

Después de exportar, repite las pruebas y reconstruye el cliente. Publica el cliente y ambos archivos de la misma revisión para que los índices de objetos coincidan.

## Despliegue Linux con PM2

Los comandos suponen una compilación nativa en Linux, PM2 disponible y permiso de escritura en la carpeta de publicación. Desde la raíz del proyecto, prepara la versión privada y copia únicamente la salida web y sus atribuciones al directorio público. El servidor lee los datos de geometría desde la versión privada.

```sh
release="$HOME/.local/share/trollers-town/0.11.3"
public="/var/www/html/trollers-town"
install -d -m 750 "$release"
(cd server && CGO_ENABLED=0 go build -mod=readonly -trimpath -o "$release/trollers-server" .)
install -m 640 server/paredes.bin "Trollers Town/Assets/Trollers/Resources/Armeros.json" "$release/"
install -d -m 755 "$public/Build"
(
  cd Builds/Web || exit 1
  install -m 644 index.html CREDITOS.txt Apache-2.0.txt Anton-OFL.txt \
    Senales.json Callejero-Ibi.geojson LEEME.md "$public/"
  install -m 644 Build/Web.loader.js Build/Web.data.gz Build/Web.framework.js.gz \
    Build/Web.wasm.gz "$public/Build/"
)
```

Inicia el proceso una sola vez. `--interpreter none` ejecuta el binario directamente. [Go](https://pkg.go.dev/runtime) aplica `GOMEMLIMIT` como objetivo flexible de memoria y `GOMAXPROCS` limita el paralelismo. [PM2](https://pm2.keymetrics.io/docs/usage/restart-strategies/) comprueba periódicamente el umbral de reinicio de 150 MB.

```sh
GOMEMLIMIT=64MiB GOMAXPROCS=1 pm2 start "$release/trollers-server" \
  --name trollers-town --interpreter none --cwd "$release" --max-memory-restart 150M -- \
  -listen 127.0.0.1:4644 -web "$public" \
  -sites "$release/Armeros.json" -walls "$release/paredes.bin"
pm2 describe trollers-town
curl -fsS http://127.0.0.1:4644/health
```

Para actualizar el mismo directorio, espera a que las tres salas estén vacías y ejecuta `pm2 restart trollers-town` tras instalar los archivos. Si cambia la ruta de versión, actualiza también el ejecutable, el directorio de trabajo y los argumentos del proceso. Conserva la versión anterior con su cliente para poder regresar a una combinación compatible.

### Proxy HTTPS y WebSocket

Configura el proxy de `game.trollers.es` para terminar TLS y reenviar al puerto local 4644. Conserva el nombre público en `Host`, la ruta exacta `/v1` y las cabeceras de [actualización a WebSocket](https://nginx.org/en/docs/http/websocket.html). Ejemplo para el bloque HTTPS existente de Nginx.

```nginx
location = /v1 {
    proxy_pass http://127.0.0.1:4644;
    proxy_http_version 1.1;
    proxy_set_header Host $http_host;
    proxy_set_header Upgrade $http_upgrade;
    proxy_set_header Connection "upgrade";
    proxy_read_timeout 60s;
}

location / {
    proxy_pass http://127.0.0.1:4644;
    proxy_set_header Host $http_host;
    gzip off;
}
```

### Verificación de la publicación

1. Comprueba con `pm2 describe trollers-town` que hay un proceso en modo `fork` y que la versión de `/health` coincide tanto en el puerto local como en HTTPS.
2. Ejecuta `curl -fsSI https://game.trollers.es/Build/Web.wasm.gz`. Espera `Content-Type: application/wasm` y `Content-Encoding: gzip`. El servidor ya entrega los tres archivos precomprimidos.
3. En dos sesiones del navegador, verifica el cambio de protocolo HTTP 101 en `/v1`. Crea una sala en la primera, únete desde la segunda y comprueba la ocupación de dos jugadores en `/health`. Cierra ambas y confirma que la sala vuelve a cero.
4. Si falla la conexión, revisa `pm2 logs trollers-town --lines 60`. Un HTTP 403 en `/v1` puede indicar una discrepancia entre `Host` y `Origin`. Un HTTP 503 puede indicar que se alcanzó el límite de conexiones o se agotó la espera para descargar archivos.
