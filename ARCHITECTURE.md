# Zappy42 — Arquitectura

> Este documento es el **mapa** del proyecto: sus piezas, sus capas y qué documento tiene el detalle
> de cada flujo. Léelo entero para orientarte sin abrir código. Para trabajar *dentro* de un flujo,
> ve directo a su documento en [`Context/`](Context/) (tabla abajo): esas son las fuentes de verdad
> y esto es solo el índice. Convenciones obligatorias y flujo de trabajo →
> [`CLAUDE.md`](CLAUDE.md). Tareas pendientes → [`ROADMAP.md`](ROADMAP.md). Instrucciones de
> compilación paso a paso → [`README.md`](README.md).

## Mapa de flujos → `Context/`

| Flujo | Documento |
|---|---|
| Parseo y validación de argumentos (C++) | [`ArgsContext.md`](Context/ArgsContext.md) |
| Sockets, bucle del servidor y comandos (C++) | [`NetworkContext.md`](Context/NetworkContext.md) |
| Modelo del mundo y reglas del servidor (C++) | [`ServerGameContext.md`](Context/ServerGameContext.md) |
| IA del cliente (C++) | [`ClientAIContext.md`](Context/ClientAIContext.md) |
| Protocolo, transporte, mock y timeline del Monitor | [`MonitorNetworkContext.md`](Context/MonitorNetworkContext.md) |
| Terreno, dominios espaciales y cielo | [`TerrainContext.md`](Context/TerrainContext.md) |
| Fauna ambiental y utility-AI | [`AnimalsContext.md`](Context/AnimalsContext.md) |
| Jugadores, equipamiento, huevos y recursos | [`PlayersContext.md`](Context/PlayersContext.md) |
| Interfaz, cámara y audio | [`UIContext.md`](Context/UIContext.md) |
| Tokens de diseño y tema del Monitor | [`DesignSystem.md`](Context/DesignSystem.md) |
| Controles reutilizables y muestrario del Monitor | [`Controls.md`](Context/Controls.md) |
| Automatización del Monitor, MCP y capturas de UI | [`Automation.md`](Context/Automation.md) |

## Índice

1. [Qué es Zappy42](#1-qué-es-zappy42)
2. [Piezas y reglas de dependencia](#2-piezas-y-reglas-de-dependencia)
3. [Cómo se compila, arranca y despliega](#3-cómo-se-compila-arranca-y-despliega)
4. [Estructura de carpetas](#4-estructura-de-carpetas)
5. [Piezas C++: Core, Server y Client](#5-piezas-c-core-server-y-client)
6. [Monitor en Godot y C#](#6-monitor-en-godot-y-c)
7. [Puntos de extensión](#7-puntos-de-extensión)
8. [Cómo verificar en vivo / tests](#8-cómo-verificar-en-vivo--tests)
9. [Trampas confirmadas](#9-trampas-confirmadas)
10. [Herramientas del repo](#10-herramientas-del-repo)

---

## 1. Qué es Zappy42

Zappy42 es una simulación multijugador en un tablero toroidal (Trantor). Varios equipos de agentes
de IA compiten por recursos y tienen que coordinarse para elevar a 6 de sus miembros al nivel 8. Lo
forman tres programas que se comunican por TCP: un servidor que aplica las reglas, clientes IA sin
intervención humana y un visualizador para observar la partida en tiempo real.

## 2. Piezas y reglas de dependencia

| Pieza | Lenguaje | Responsabilidad |
|---|---|---|
| `Core/` | C++20 | Librería común de servidor y cliente: sockets, comandos, modelo del mundo, `GetOpt`, validadores |
| `Server/` | C++20 | Binario `server`: argumentos, bucle de sockets y reglas del juego |
| `Client/` | C++20 | Binario `client`: IA basada en `Blackboard` y pujas (`Bid`) por agente |
| `Monitor/` | C# / Godot 4.6 mono | Visualizador 3D: se conecta al servidor o usa `MockServer` |
| `Tests/` | C++ + bash | Tests de `GetOpt` y de los validadores |

**Reglas de dependencia** (según el `Makefile`):

- `Server/` y `Client/` enlazan todos los objetos de `Core/` (`SRC-CORE`).
- `Core/` no incluye nada de `Server/` ni de `Client/`.
- `Client/` y `Server/` no se enlazan entre sí.
- `Monitor/` no comparte código con el C++: solo habla el protocolo por TCP.

<Confirmar en el código: `CXXFLAGS` añade `-I` para las tres carpetas, así que el compilador no
impide que Core incluya Server/Client.>

## 3. Cómo se compila, arranca y despliega

El paso a paso completo, con requisitos y exportación, está en [`README.md`](README.md). Resumen:

| Qué | Linux | Windows |
|---|---|---|
| Server y client | `make` (`make server`, `make client`, `make re`) | `docker compose build` o `Zappy42.sln` en Visual Studio |
| Monitor | `make gui [GODOT=/ruta]` | `<godot>_console.exe --path .\Monitor --headless --import`, después `--build-solutions --quit` |
| Limpieza | `make clean`, `make fclean`, `make gui-fclean` | — |

Arranque:

- Servidor: `./server -p <port> -x <width> -y <height> -t <time> -c <clients> -n <team1> [<team2> ...]`
- Cliente: `./client -n <team> -p <port> [-h <hostname>]`
- Monitor: `<godot-mono> --path ./Monitor --mock`, o `-h <host> -p <port>`
- Exportación del Monitor: preset `gfx` de `Monitor/export_presets.cfg` (Windows x86_64), que genera `gfx.exe` + `gfx.pck`.

## 4. Estructura de carpetas

```
Zappy42/
├── Core/         librería común C++ (~1.8k líneas)
├── Server/       servidor C++ (~1.8k líneas)
├── Client/       cliente IA C++ (~1.7k líneas)
├── Tests/        GetOpt/, Validators/ — binarios de test + test.sh
├── Context/      detalle por flujo (capa 3 de la documentación)
├── Journeys/     secuencias guardadas para el puente de automatización
├── Tools/zappy-mcp/  servidor MCP `zappy` y CLI de capturas `capture.py` (Python)
├── .claude/skills/ui-journey/  ruta de captura local para la skill `ui-state`
└── Monitor/      proyecto Godot 4.6 mono (~9.2k líneas de C#)
    ├── automation/   puente de automatización (solo con --zappy-automation-port)
    ├── network/      hub Connection, transporte, mock, timeline
    ├── entities/     animals/ camera/ egg/ player/ resources/ shared/ sky/ terrain/
    ├── spatial/      dominios espaciales y colocación
    ├── utility-ai/   motor genérico de utility-AI
    ├── managers/     managers de entidades y equipamiento
    ├── core/         inventario, selección, slots y orbes, Log
    ├── ui/           paneles y controles
    ├── audio/        música
    ├── addons/       meshy-godot-plugin (vendored)
    └── data_zappy_windows_x86_64/   salida de exportación versionada (DLLs de .NET)
```

En la raíz: `Makefile`, `Dockerfile`, `docker-compose.yml`, `Zappy42.sln`, `dotnet-install.sh` y
`subject.pdf` (el enunciado).

## 5. Piezas C++: Core, Server y Client

| Bloque | Tipos/símbolos | Documento |
|---|---|---|
| Argumentos | `Opt::GetOpt`, `Validators::`, `ArgValidation::ArgValidatorChain`, `Result`, `Errors::` | [`ArgsContext.md`](Context/ArgsContext.md) |
| Red y comandos | `ZappySocket`, `Connection`, `CommandType`, `CommandHistory`, `Server`, `SocketManager`, `SocketEvent` | [`NetworkContext.md`](Context/NetworkContext.md) |
| Mundo y reglas | `Map`, `Tile`, `Player`, `Inventory`, `IncantationRecipe`, `Game`, `TeamManager`, `EggData` | [`ServerGameContext.md`](Context/ServerGameContext.md) |
| IA del cliente | `ClientGame`, `Blackboard`, `Bid`, `IAgent`, `Agent*`, `ExplorationService`, `InfluenceService` | [`ClientAIContext.md`](Context/ClientAIContext.md) |

Sin dueño de flujo: `Core/pch.*`, `Core/framework.h`, `Core/Core.cpp`, `Core/utils.*` y los `*.vcxproj*`.

## 6. Monitor en Godot y C#

| Bloque | Tipos/símbolos | Documento |
|---|---|---|
| Protocolo | `Connection` (parcial), `ServerTransport`, `MockServer`, `MessageDispatcher`, `TimelineController`, `SelectionController` | [`MonitorNetworkContext.md`](Context/MonitorNetworkContext.md) |
| Terreno y espacio | `Terrain`, `GrassSystem`, `DecorationSystem`, `WaterSystem`, `DayNightCycle`, `ISpatialDomain`, `PlacementFinder` | [`TerrainContext.md`](Context/TerrainContext.md) |
| Fauna | `AnimalSystem`, `Animal`, `Fox`, `Bird`, `Fish`, `*Behavior`, `UtilityBrain` | [`AnimalsContext.md`](Context/AnimalsContext.md) |
| Entidades de juego | `Player`, `Egg`, `Resource`, `*Manager`, `EquipmentSlot`, `GlowOrb`, `CrowdSystem`, `SoundWave` | [`PlayersContext.md`](Context/PlayersContext.md) |
| Interfaz | `InventoryPanel`, `TeamProgressPanel`, `SettingsPanel` y demás paneles de dominio, `TimelineBar`, `Camera`, `CameraFollowBehavior`, `MusicPlayer`, `ScreenshotService` | [`UIContext.md`](Context/UIContext.md) |
| Sistema de diseño | `DesignSystem` (tokens), `Neumorphism` (tema) | [`DesignSystem.md`](Context/DesignSystem.md) |
| Controles reutilizables | `IconButton`, `ToggleSwitch`, `CollapsiblePanel`, `ResizeBehavior` | [`Controls.md`](Context/Controls.md) |
| Automatización | `AutomationBridge`, `AutomationCommands`, `AutomationActions`, `UiSnapshot` | [`Automation.md`](Context/Automation.md) |

Escena raíz: `Monitor/game.tscn`. Sin dueño de flujo: `Monitor/project.godot`,
`Monitor/zappy.csproj`, `Monitor/export_presets.cfg` y `Monitor/core/Log.cs`.

## 7. Puntos de extensión

| Quiero… | Toco… |
|---|---|
| Añadir un `.cpp` a Core, Server o Client | La lista `SRC-*` del `Makefile` **y** el `.vcxproj` y `.filters` de su proyecto (ver [`CLAUDE.md`](CLAUDE.md), convención 2) |
| Añadir una opción de línea de comandos al servidor | [`ArgsContext.md`](Context/ArgsContext.md) §3 |
| Añadir un agente de IA | [`ClientAIContext.md`](Context/ClientAIContext.md) §5 |
| Tratar un comando nuevo del protocolo en el Monitor | [`MonitorNetworkContext.md`](Context/MonitorNetworkContext.md) §4 |
| Añadir un panel de UI | [`UIContext.md`](Context/UIContext.md) §4 |
| <> | <> |

## 8. Cómo verificar en vivo / tests

- **Tests C++** (solo Linux): `make test_get_opt` y `make test_validators` (ver [`ArgsContext.md`](Context/ArgsContext.md) §5).
- **Compilación Linux desde Windows**: `docker compose build`. El contenedor lista `server` y `client` si la compilación termina bien.
- **Monitor sin servidor**: `--mock` arranca con `MockServer` en lugar del socket real.
- **Capturas de UI automatizadas**: `Tools/zappy-mcp/.venv/Scripts/python.exe Tools/zappy-mcp/capture.py --out <carpeta>` lanza el Monitor con el puente y deja 9 capturas reproducibles (ver [`Automation.md`](Context/Automation.md) §6).
- **Extremo a extremo**: <servidor local + N clientes + Monitor con `-h 127.0.0.1 -p <port>`>

## 9. Trampas confirmadas

Cosas que ya han costado tiempo de depuración y que ni el compilador ni los tests detectan.

**Transversales** (sin dueño de flujo; el texto completo está aquí):

- **Docker copia el código con `COPY` en lugar de montar un volumen.** `make fclean` hace
  `rm -rf client server`. En un volumen de Windows (sin distinción de mayúsculas) eso borraría las
  carpetas `Client/` y `Server/` del host. Está documentado en el `Dockerfile`.
- **El `Makefile` se edita en Windows con CRLF y GNU make necesita LF.** El `Dockerfile` pasa
  `dos2unix` sobre su copia interna antes de `make re`. Si compilas en WSL sobre el árbol de Windows,
  tienes que convertirlo tú.
- **En Windows, la línea de comandos de Godot exige el binario `_console.exe`.** El otro no se engancha
  a la consola y no muestra ninguna salida.
- **Exportar el preset `gfx` con ruta relativa sobrescribe los `Monitor/gfx.exe` y
  `Monitor/gfx.pck` versionados.** Además, el `.pck` no va embebido: hay que distribuir los dos
  archivos juntos.

**Con dueño de flujo** (texto completo en su `Context/`; aquí solo un puntero):

- <trampa> → [`XContext.md`](Context/) §N.

## 10. Herramientas del repo

- `Dockerfile` + `docker-compose.yml`: compilación Linux reproducible (Debian bookworm, `build-essential`, `dos2unix`).
- `dotnet-install.sh`, `make gui-dotnet`: instalan el .NET SDK 8 sin sudo en `Monitor/.dotnet` si no hay uno en el sistema.
- `Monitor/addons/meshy-godot-plugin/`: addon vendored de Godot para la integración con Meshy (ver su propio `README.md`).
- `make info-<target>` y `make print-<VAR>`: depuración del `Makefile`.
- `Tools/zappy-mcp/` + `.mcp.json`: servidor MCP `zappy` para conducir el Monitor desde Claude Code y el CLI `capture.py`; el venv no se versiona (ver su `README.md` y [`Automation.md`](Context/Automation.md)).
