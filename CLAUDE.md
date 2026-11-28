# Zappy42 — instrucciones de sesión

> Última actualización: 2026-09-14

> 📌 **El mapa del proyecto está en [`ARCHITECTURE.md`](ARCHITECTURE.md)**: piezas, capas y qué
> documento tiene el detalle de cada flujo. Ese detalle está en [`Context/`](Context/) (tabla
> abajo). Este `CLAUDE.md` recoge lo que no cubre ninguno de los dos: convenciones obligatorias,
> flujo de trabajo y navegación. Las tareas pendientes están en [`ROADMAP.md`](ROADMAP.md). Las
> instrucciones de compilación para humanos están en [`README.md`](README.md).

## Convenciones de código

> **1. El C++ se compila con `-Wall -Werror -Wextra --std=c++20`** (`Makefile`, `CXXFLAGS`). Un solo
> warning rompe la compilación: no se entrega nada que no compile limpio con esos flags.

> **2. Hay dos sistemas de compilación para el C++ y los dos se mantienen a la vez.** El `Makefile`
> (Linux) enumera cada fuente a mano en `SRC-CORE`, `SRC-CLIENT` y `SRC-SERVER-NO-MAIN`.
> `Zappy42.sln` (Visual Studio, Windows) usa `Core/Core.vcxproj`, `Server/Server.vcxproj` y
> `Client/Client.vcxproj`, cada uno con su `.filters`. Un `.cpp` nuevo tiene que añadirse en los dos;
> si falta en uno, la otra plataforma no enlaza.

> **3. El `Makefile` solo funciona en Linux** (aborta con `Unsupported operating system`). Desde
> Windows se compila con Docker (`docker compose build`) o WSL. Ver
> [`ARCHITECTURE.md`](ARCHITECTURE.md) §3 (y §9 para las trampas de Docker y CRLF).

> **4. El Monitor necesita Godot 4.6 .NET/mono y el .NET SDK 8.** La versión estándar de Godot no
> sirve porque el proyecto es C#.

> **5. La documentación se escribe en español.**

> <Regla obligatoria 6: estilo de nombres, formato y lo que el equipo quiera fijar.>

## Documentos de contexto (`Context/`)

Cada documento es la fuente de verdad de su flujo: invariantes, modelo de datos, API, trampas
propias y cómo verificarlo. Su cabecera declara exactamente qué ficheros cubre.

| Documento | Cubre |
|---|---|
| [`ArgsContext.md`](Context/ArgsContext.md) | `Opt::GetOpt`, `Validators::`, `ArgValidation::ArgValidatorChain`, `Result`, `Errors::`, `Tests/**` |
| [`NetworkContext.md`](Context/NetworkContext.md) | `ZappySocket`, `Connection` (C++), `CommandType`, `CommandHistory`, `Server`, `SocketManager`, `SocketEvent` |
| [`ServerGameContext.md`](Context/ServerGameContext.md) | `Map`, `Tile`, `Player`, `Inventory`, `IncantationRecipe`, `Direction`, `Game`, `TeamManager`, `EggData` |
| [`ClientAIContext.md`](Context/ClientAIContext.md) | `ClientGame`, `Blackboard`, `Bid`, `IAgent` y los `Agent*`, `ExplorationService`, `InfluenceService` |
| [`MonitorNetworkContext.md`](Context/MonitorNetworkContext.md) | `Connection` (C#, parcial), `ServerTransport`, `MockServer`, `MessageDispatcher`, `TimelineController`, `SelectionController` |
| [`TerrainContext.md`](Context/TerrainContext.md) | `Terrain`, `GrassSystem`, `DecorationSystem`, `WaterSystem`, `DayNightCycle`, `ISpatialDomain` y dominios, `PlacementFinder` |
| [`AnimalsContext.md`](Context/AnimalsContext.md) | `AnimalSystem`, `Animal`, `Fox`/`Bird`/`Fish`, `*Behavior`, `UtilityBrain`, `IUtilityBehavior` |
| [`PlayersContext.md`](Context/PlayersContext.md) | `Player` (C#), `Egg`, `Resource`, `*Manager`, `EquipmentSlot`, `GlowOrb`, `CrowdSystem`, `SoundWave` |
| [`UIContext.md`](Context/UIContext.md) | `InventoryPanel`, `TeamProgressPanel`, `SettingsPanel` y demás paneles de dominio, `TimelineBar`, `Camera`, `MusicPlayer`, `ScreenshotService` |
| [`DesignSystem.md`](Context/DesignSystem.md) | `DesignSystem` (`Spacing`, `FontSize`, `Radius`, `Opacity`, `ThemePalette`…), `Neumorphism` |
| [`Controls.md`](Context/Controls.md) | `IconButton`, `ToggleSwitch`, `CollapsiblePanel`, `ResizeBehavior`: matriz de estados y muestrario |
| [`Automation.md`](Context/Automation.md) | `AutomationBridge`, `AutomationCommands`, `AutomationActions`, `UiSnapshot`, `Tools/zappy-mcp/**`, `Journeys/**`, skill `ui-journey` |

## Navegación por `ARCHITECTURE.md`

1. [Qué es Zappy42](ARCHITECTURE.md#1-qué-es-zappy42)
2. [Piezas y reglas de dependencia](ARCHITECTURE.md#2-piezas-y-reglas-de-dependencia)
3. [Cómo se compila, arranca y despliega](ARCHITECTURE.md#3-cómo-se-compila-arranca-y-despliega)
4. [Estructura de carpetas](ARCHITECTURE.md#4-estructura-de-carpetas)
5. [Piezas C++: Core, Server y Client](ARCHITECTURE.md#5-piezas-c-core-server-y-client)
6. [Monitor en Godot y C#](ARCHITECTURE.md#6-monitor-en-godot-y-c)
7. [Puntos de extensión](ARCHITECTURE.md#7-puntos-de-extensión)
8. [Cómo verificar en vivo / tests](ARCHITECTURE.md#8-cómo-verificar-en-vivo--tests)
9. [Trampas confirmadas](ARCHITECTURE.md#9-trampas-confirmadas)
10. [Herramientas del repo](ARCHITECTURE.md#10-herramientas-del-repo)

## Skills disponibles

Locales (`.claude/skills/`):

| Comando | Caso de uso | `Context/` que carga |
|---|---|---|
| `/ui-journey` | Ruta de captura del Monitor para `ui-state`: lanza el mock y deja las capturas `NN-<slug>.png` en `UIState/<sesión>/` | [`Automation.md`](Context/Automation.md) |

Globales útiles:

| Comando | Caso de uso | `Context/` que carga |
|---|---|---|
| `/ui-state` | Nueva sesión de capturas en `UIState/` (usa la local `ui-journey`) *(global)* | [`Automation.md`](Context/Automation.md) |
| `/doc-structure` | Auditar, reparar o andamiar esta misma documentación *(global)* | — |
| `/plan-agent` | Dejar una tarea del ROADMAP escrita como `Plans/<slug>.md` *(global)* | el de los archivos del plan |
| `/plan-exc` | Ejecutar en paralelo los planes de `Plans/` *(global)* | el de cada plan |
| `/ui-standar` | Auditar, reparar o andamiar el contrato de UI del Monitor *(global)* | [`DesignSystem.md`](Context/DesignSystem.md), [`Controls.md`](Context/Controls.md) |

### Ficheros en contienda (reparto entre agentes)

Cuando una tarea se reparte entre varios subagentes en paralelo, estos ficheros **no se asignan a
ninguno**. Casi cualquier tarea acaba tocándolos, así que dos agentes en paralelo se pisarían aunque
el resto de sus planes no se cruzara.

- `Makefile`: listas de fuentes y targets.
- `Zappy42.sln`, `*/*.vcxproj` y `*/*.vcxproj.filters`.
- `Monitor/zappy.csproj`, `Monitor/project.godot` y `Monitor/game.tscn`.
- `Monitor/network/Connection.cs`: el hub que conecta todos los managers, paneles y el transporte.
- `CLAUDE.md`, `ARCHITECTURE.md` y `ROADMAP.md`: si varios planes documentan su cambio a la vez, se
  pisan en la misma sección.

**Los `Context/*.md` NO están en esta lista.** Hay uno por flujo (ver la tabla de arriba), así que
dos agentes con planes que no se cruzan no se pisan al documentar: cada uno actualiza el suyo.
