# Contexto: automatización del Monitor y capturas de UI

> Ámbito: el puente de automatización dentro del Monitor (`Monitor/automation/`), el cliente Python
> que lo usa (servidor MCP `zappy` y CLI `capture.py`), los journeys guardados y la skill local
> `ui-journey`. Explica cómo se lanza el Monitor, cómo se invocan acciones, cómo se hace click y cómo
> se capturan pantallas de forma reproducible.
> No cubre la lógica de los paneles sobre los que actúan las acciones (ver
> [`UIContext.md`](UIContext.md)), ni el transporte y el mock en sí (ver
> [`MonitorNetworkContext.md`](MonitorNetworkContext.md)), ni la matriz de controles (ver
> [`Controls.md`](Controls.md)).
> **Archivos que cubre**: `Monitor/automation/**`, `Tools/zappy-mcp/**` (excepto `.venv/`, que no se
> versiona), `Journeys/**`, `.claude/skills/ui-journey/**`, `.mcp.json`
> Verificado contra el código el 2026-09-14. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §8/§10 solo resume.

## 1. Resumen de una frase

`capture.py` o `server.py` lanzan Godot con `-- --mock --zappy-automation-port=N` y se conectan por
TCP a `127.0.0.1` con `AutomationBridge` (un nodo de `game.tscn`). Por ese socket, con líneas JSON,
leen el estado, invocan acciones del catálogo y capturan el viewport. Es un port del sistema de XV
(`XV/Automation/`, `XV/Tools/xv-mcp/`, `XV/Journeys/`).

## 2. Piezas

| Archivo | Rol |
|---|---|
| `Monitor/automation/AutomationBridge.cs` | Nodo hijo de `Game` en `game.tscn`, con `process_mode = Always` (el mensaje `seg` pausa el árbol). **Sin el flag** se hace `QueueFree()` en `_Ready`. Con el flag, retiene el transporte mock (`HoldMock`) y escucha en loopback. Sondea el socket en `_Process`, sin hilos. |
| `Monitor/automation/AutomationCommands.cs` | Despachador de `ping/state/tree/invoke/click/type/key/wait/screenshot/quit`. `state` se deriva siempre del Monitor vivo. |
| `Monitor/automation/AutomationActions.cs` | Catálogo cerrado de acciones (§3). Sustituye al `ActionRegistry` de XV. |
| `Monitor/automation/UiSnapshot.cs` | Árbol de controles bajo `CanvasLayer/UI` con rutas estables (tipo + índice entre hermanos del mismo tipo). |
| `Tools/zappy-mcp/bridge.py` | Lanza el proceso (1600×900, `--position 0,0`) y habla el protocolo. |
| `Tools/zappy-mcp/journey.py` | Carga, valida y ejecuta journeys. |
| `Tools/zappy-mcp/server.py` | Servidor MCP `zappy` (registrado en `/.mcp.json`). |
| `Tools/zappy-mcp/capture.py` | CLI de sesión de capturas; escribe `NN-<slug>.png` directamente en `--out`. |
| `Journeys/*.json` | Secuencias guardadas; formato en [`Journeys/README.md`](../Journeys/README.md). |
| `.claude/skills/ui-journey/SKILL.md` | Ruta de captura que usa la skill global `ui-state`. |

API de producción que usa el catálogo, añadida para él:

- `Connection`: accesos de solo lectura (`MessageLog`, `TeamPanel`, `Settings`, `Help`,
  `InventoryView`, `Transport`, `Timeline`, `Players`, `TeamNames`) y los métodos `SelectPlayer`,
  `SelectTile` y `ClearSelection`.
- `ServerTransport`: `HoldMock`, `MockScriptFinished`, `TakeMockScript` y `EmitMockLine`.
- `MockServer`: `ScriptFinished` y `TakeRemainingScript`.
- `CollapsiblePanel`: `IsExpanded`.
- `Terrain`: `WaterEnabled`, `DecorationsEnabled` y `AnimalsEnabled`. Leen la visibilidad real de
  cada sistema y `state` las publica en `world`; los journeys las comprueban con
  `water_visible`/`decorations_visible`/`animals_visible`.
- `TeamProgressPanel`: `WinnerVisible`.

## 3. Catálogo de acciones

| Id | Qué hace | Bloqueada si |
|---|---|---|
| `mock.drain` | Entrega el resto del guion en tandas de 5 líneas separadas 150 ms y termina con `Timeline.GoLive()` | No es mock, o el guion ya se entregó |
| `world.freeze` | Detiene el ciclo día/noche en 0.5 (y sincroniza el slider de Settings) y silencia la música | — |
| `ui.help.toggle` / `ui.log.toggle` / `ui.teams.toggle` / `ui.settings.toggle` | `CollapsiblePanel.Toggle()` del panel | — |
| `ui.winner.show` / `ui.winner.hide` | `TeamProgressPanel.ShowWinner(primer equipo)` / `HideWinner()` | `show`: no hay equipos |
| `select.player.first` | `Connection.SelectPlayer(id menor)`: inventario y cámara siguiendo al jugador | No hay jugadores |
| `select.tile.richest` | `Connection.SelectTile` sobre la casilla con más recursos (en empate, la primera recorriendo por filas) | Ninguna casilla tiene recursos |
| `selection.clear` | `Connection.ClearSelection()` | — |
| `timeline.jump_middle` | `TimelineController.JumpTo(Bands.Count / 2)` | Menos de dos franjas |
| `timeline.live` | `TimelineController.GoLive()` | — |

Regla: una acción nueva llama a código real del Monitor. Si ese código no existe, se añade al
Monitor; no se simula dentro del puente.

## 4. Reglas al usarlo

- **Primero `invoke`, luego `click`.** Las rutas de `tree` son estables entre arranques, pero dependen
  del layout.
- **`key` usa keycodes de Godot**: F1 `4194332`, F2 `4194333`, F3 `4194334`, Escape `4194305`. Una
  tecla equivocada no da error.
- **Nunca `--headless`**: `FramePostDraw` no llega y `screenshot` se queda esperando.
- **Resolución fija**: `MessageLogPanel` y `TeamProgressPanel` calculan su posición inicial con el
  tamaño del viewport en `_Ready`.

## 5. Trampas confirmadas específicas de este flujo

- **`EventLog` agrupa las franjas por tiempo real** (`BandGapMs` = 100 ms). Si se entrega el guion de
  golpe, todo cae en una sola franja y el timeline deja de tener pasado; por eso `mock.drain` espera
  150 ms entre tandas.
- **El mock arranca a 1 mensaje por segundo** y se acelera con `sgt 5`. Sin retener el transporte,
  la captura del arranque dependía de cuánto tardaba Godot en abrir la ventana.
- **`ScreenshotService` hace auto-captura cada 2 s** a `res://.captures/latest.png`. Con el puente
  encendido se desactiva: si no, compite por `FramePostDraw` en mitad de un journey.
- **No reproducible**: la hora de reloj de `MessageLogPanel`, el steering fino de `CrowdSystem` y la
  fauna (desactivada por defecto; si se activa desde Settings, `AnimalSystem` usa `GD.RandRange` sin
  semilla).
- **La rejilla de casillas amplifica las variaciones de cámara.** `CameraFollowBehavior` persigue a
  un jugador que `CrowdSystem` sigue moviendo, así que la cámara nunca queda exactamente en el mismo
  sitio. Un `07-inventory-tile` capturado tras seguir a un jugador difería un 4 % entre sesiones,
  aunque se esperasen 240 frames. Por eso las capturas con rejilla van antes de cualquier
  `select.player.*`.
- **Determinismo medido** (dos sesiones seguidas, píxeles con diferencia RGB > 24): `01` 0 %, `02`–`05`
  ≤ 0,15 %, `06`/`08`/`09` ≤ 0,8 % y `07` ~1,6 % (la rejilla sigue amplificando el steering de los
  jugadores). Lo que cambia es la hora del log y el movimiento de `CrowdSystem`; la UI es la misma.
- **No hay estado de error visible**: una conexión real fallida solo escribe `Log.Error`.

## 6. Cómo verificarlo

- Compilar: `dotnet build Monitor/zappy.csproj`.
- Sin flag, el Monitor se comporta como antes: `<godot-mono> --path ./Monitor -- --mock` no abre el
  puerto 7777 y `ScreenshotService` sigue haciendo su auto-captura.
- Sesión completa:
  `Tools/zappy-mcp/.venv/Scripts/python.exe Tools/zappy-mcp/capture.py --out <carpeta>`. Los cuatro
  journeys dan `passed: true` y salen 9 PNG de 1600×900.
- Interactivo: en una sesión de Claude Code abierta en el repo (el MCP `zappy` se carga desde
  `.mcp.json`), `zappy_launch()` → `zappy_state()` → `zappy_journey("ui-review-startup")`.
