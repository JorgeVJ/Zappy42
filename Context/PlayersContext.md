# Contexto: jugadores, equipamiento, huevos y recursos

> Ámbito: cómo se representan en el visualizador las entidades del juego. Abarca `Player`, `Clip`,
> `ShamanAnimationController`, `ShamanEquipmentConfig`, `Egg` y `Resource`/`ResourceType`; los
> managers `EntityManager`, `PlayerManager`, `EggManager` y `EquipmentManager`; las piezas de
> `Monitor/core/` (`Inventory`, `IInventory`, `ISelectable`, `SelectableInventoryNode3D`,
> `EquipmentSlot`, `EquipmentChild`, `GlowEffect`, `GlowOrb`, `OrbSpec`, `OrbitingPivot`,
> `OrbitingSlot` y `Offsets`), y `CrowdSystem` y `SoundWave`.
> No cubre los handlers del protocolo que crean y mueven estas entidades (ver
> [`MonitorNetworkContext.md`](MonitorNetworkContext.md)), el terreno sobre el que se apoyan (ver
> [`TerrainContext.md`](TerrainContext.md)) ni el panel de inventario (ver
> [`UIContext.md`](UIContext.md)).
> **Archivos que cubre**: `Monitor/entities/player/**`, `Monitor/entities/egg/**`,
> `Monitor/entities/resources/**`, `Monitor/managers/**`, `Monitor/core/**` (excepto `Log.cs`),
> `Monitor/entities/shared/CrowdSystem.cs`, `Monitor/entities/shared/SoundWave.cs`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. `Player` — qué es

<Escena `player.tscn`, estado que refleja y quién lo actualiza.>

## 2. Managers: `EntityManager`, `PlayerManager` y `EggManager`

<>

## 3. Equipamiento: `EquipmentManager`, `ShamanEquipmentConfig` y los slots/orbes de `core/`

<>

## 4. `CrowdSystem` y `SoundWave`

`Connection.SetupCrowdSystem` monta `CrowdSystem` para el posicionamiento dinámico (steering) de
los jugadores dentro de su casilla.

<`SoundWave`: representación del broadcast.>

## 5. Cómo añadir una pieza de equipamiento nueva

1. <paso>

## 6. Trampas confirmadas específicas de este flujo

- <trampa>

## 7. Cómo verificarlo

<Arranque `--mock` y qué observar.>
