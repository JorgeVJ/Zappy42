# Contexto: modelo del mundo y reglas del servidor

> Ámbito: el modelo del mundo que comparten servidor y cliente y las reglas que aplica el servidor.
> En Core: `Map`, `Tile`, `Point`, `Player`, `Inventory`, `Resource`, `IncantationRecipe`,
> `Direction`, `TurnDirection`, `TileDataRegistry` y `Event`. En Server: `Game`, `TeamManager`,
> `Team`, `EggData`, `events` y `responses`.
> No cubre sockets ni el formato de los comandos (ver [`NetworkContext.md`](NetworkContext.md)), la
> toma de decisiones del cliente (ver [`ClientAIContext.md`](ClientAIContext.md)) ni la
> representación 3D del mundo (ver [`TerrainContext.md`](TerrainContext.md) y
> [`PlayersContext.md`](PlayersContext.md)).
> **Archivos que cubre**: `Core/Map.*`, `Core/Tile.*`, `Core/Player.*`, `Core/Inventory.*`,
> `Core/Direction.*`, `Core/Point.*`, `Core/TileDataRegistry.h`, `Core/Event.h`, `Server/Game.*`,
> `Server/TeamManager.*`, `Server/events.*`, `Server/responses.*`, `Server/EggData.h`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §5 solo resume.

## 1. `Map` y `Tile` — qué son

<Tablero toroidal: cómo se indexa, cómo se envuelven las coordenadas y qué guarda cada `Tile`.>

## 2. `Player`, `Inventory` y `Resource`

<Modelo de jugador, orientación (`Direction`, `TurnDirection`), inventario y los 7 recursos.>

## 3. Elevación: `IncantationRecipe`

<Recetas por nivel y condiciones de éxito.>

## 4. `Game`, `TeamManager` y los eventos

`Server/TeamManager.cpp` está vacío; `Team` y `TeamManager` solo están declarados en
`Server/TeamManager.h` (ver `SRV-01` en [`ROADMAP.md`](../ROADMAP.md)).

<Qué orquesta `Game`, huevos (`EggData`) y eventos temporizados (`Event`, `events`).>

## 5. Trampas confirmadas específicas de este flujo

- <trampa>

## 6. Cómo verificarlo

<Test o escenario reproducible.>
