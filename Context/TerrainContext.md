# Contexto: terreno, dominios espaciales y cielo

> Ámbito: generación y render del tablero y de todo lo que se coloca sobre él: `Terrain` (con
> `MeshBuffers.cs` y `ResourceOffsetContext.cs`), `Tile`, `GrassSystem` (con `BladeSpec.cs` y
> `MapInfo.cs`), `DecorationSystemBase` y `DecorationSystem` (con `DecorationModel.cs`,
> `MapContext.cs` y `TileRect.cs`), `WaterSystem`, `DayNightCycle` y `TerrainSnap`. Incluye también
> los dominios espaciales: `ISpatialDomain`, `TerrainDomain`, `SmoothTerrainDomain`, `GroundDomain`,
> `AquaticDomain`, `AerialDomain`, `AerialBounds`, `IAnimalDomain`, `HeightField`, `HeightMapGrid`,
> `NavigableMargins` y `PlacementFinder` (con `PlacementQuery.cs` y `Obstacle.cs`).
> No cubre la fauna que se mueve por esos dominios (ver [`AnimalsContext.md`](AnimalsContext.md)),
> los jugadores, huevos y recursos que se colocan en las casillas (ver
> [`PlayersContext.md`](PlayersContext.md)) ni el modelo lógico del mapa en C++ (ver
> [`ServerGameContext.md`](ServerGameContext.md)).
> **Archivos que cubre**: `Monitor/entities/terrain/**`, `Monitor/spatial/**`,
> `Monitor/entities/sky/**`, `Monitor/entities/shared/TerrainSnap.cs`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. `Terrain` — qué es

<Modelo mental y relación entre casilla lógica (`Tile`) y malla.>

## 2. Sistemas de superficie: `GrassSystem`, `DecorationSystem` y `WaterSystem`

<>

Visibilidad. `SettingsPanel` controla tres capas a través de `Terrain`. En `terrain.tscn` y en los
interruptores de Settings, las tres arrancan apagadas.

| Capa | Para cambiarla | Para leerla |
|---|---|---|
| Agua (`WaterSystem`) | `SetWaterEnabled(bool)` | `WaterEnabled` |
| Decoración y césped (`DecorationSystem` + `GrassSystem`) | `SetDecorationsEnabled(bool)` | `DecorationsEnabled` |
| Fauna (`AnimalSystem`, también pausa su IA) | `SetAnimalsEnabled(bool)` | `AnimalsEnabled` |

Los getters leen `Visible` del nodo real. Los usa el puente de automatización (`state.world`, ver
[`Automation.md`](Automation.md)).

## 3. Dominios espaciales y `PlacementFinder`

<Qué pregunta responde cada `ISpatialDomain`/`IAnimalDomain` y cómo se consulta la colocación.>

## 4. `DayNightCycle`

<>

## 5. Cómo añadir un tipo de decoración nuevo

1. <paso>

## 6. Trampas confirmadas específicas de este flujo

- <trampa>

## 7. Cómo verificarlo

<Escena o arranque `--mock` y qué observar.>
