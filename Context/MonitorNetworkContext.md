# Contexto: protocolo del visualizador (Monitor)

> Ámbito: el hub `Connection` (clase parcial repartida entre `Connection.cs`,
> `Connection.Players.cs`, `Connection.Eggs.cs`, `Connection.System.cs` y
> `Connection.Timeline.cs`), el transporte `ServerTransport` y su alternativa `MockServer`, el
> enrutado `MessageDispatcher`, `PlayerSpawnState`, el historial (`EventLog`, `LogEntry`, `TimeBand`
> y `TimelineController`), la selección por click `SelectionController` y la escena
> `network/connection.tscn`.
> No cubre las entidades que crean los handlers (ver [`PlayersContext.md`](PlayersContext.md)), los
> paneles de UI y la cámara (ver [`UIContext.md`](UIContext.md)) ni el protocolo del lado del
> servidor (ver [`NetworkContext.md`](NetworkContext.md)).
> **Archivos que cubre**: `Monitor/network/**`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. `Connection` — qué es

Es el hub central: conecta transporte, dispatcher, managers y UI, y guarda el estado que comparten
los handlers del protocolo. `_Ready()` monta las piezas en este orden:

1. `SetupNodeReferences`: `PlayerManager` y `EggManager` son hijos; `Terrain`, `Camera` y `CanvasLayer/UI` cuelgan del padre.
2. `SetupCameraAndSelection`: crea `SelectionController`, lo engancha a `Camera.OnLeftClick` y añade `CameraFollowBehavior` a la cámara.
3. `SetupCrowdSystem`
4. `SetupPanels`
5. `SetupTransport`
6. `SetupDispatcherAndTimeline`

`[Export] UseMockServer` vale `true` por defecto.

Para el puente de automatización (ver [`Automation.md`](Automation.md)), `Connection` expone accesos
de solo lectura a sus paneles, `Transport`, `Timeline`, `Players` y `TeamNames`, además de
`SelectPlayer(id)` (lo mismo que pulsar la fila del jugador), `SelectTile(x, y)` y `ClearSelection()`.

## 2. Transporte y enrutado

`ServerTransport`, tanto con socket real como con `MockServer`, emite `LineReceived(line)` por cada
línea completa del protocolo. `Connection` la pasa a `MessageDispatcher`, que la enruta por comando
a los handlers de las clases parciales.

En modo mock, `ServerTransport.HoldMock = true` detiene la entrega por temporizador.
`TakeMockScript()` retiene el mock y devuelve lo que queda de su guion (`MockServer.TakeRemainingScript`),
y `EmitMockLine(line)` entrega cada línea por el mismo `LineReceived`. El puente de automatización
arranca con el mock retenido; ver [`Automation.md`](Automation.md) §3 y §5.

<Tabla comando → handler → archivo parcial.>

## 3. Timeline: `EventLog`, `TimeBand` y `TimelineController`

<>

## 4. Cómo añadir un comando nuevo del protocolo

1. <registrar en `MessageDispatcher`>
2. <handler en la `Connection.*.cs` que corresponda>
3. <emitirlo desde `MockServer` para poder probarlo sin servidor>

## 5. Trampas confirmadas específicas de este flujo

- <trampa>

## 6. Cómo verificarlo

- Sin servidor: `<godot-mono> --path ./Monitor --mock`.
- Contra un servidor real: `<godot-mono> --path ./Monitor -h 127.0.0.1 -p 4242`.

Ver [`ARCHITECTURE.md`](../ARCHITECTURE.md) §3 para compilar antes.
