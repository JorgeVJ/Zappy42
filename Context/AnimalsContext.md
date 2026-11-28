# Contexto: fauna ambiental y utility-AI

> Ámbito: la fauna ambiental del visualizador. Por un lado `AnimalSystem`, `Animal`,
> `AnimalProfile`, `AnimalContext`, `AnimalLocomotion`, `AnimalScoring` e `IAnimated`; las especies
> `Fox`, `Bird`, `Fish` y `ClipAnimal`, y los comportamientos `AmbientLocomotionBehavior`,
> `FleeBehavior`, `FlyBehavior` y `HuntBehavior`. Por otro, el motor genérico de utility-AI:
> `UtilityBrain`, `IUtilityBehavior` y `ScoringUtils`.
> No cubre los dominios espaciales por los que se mueven los animales (`IAnimalDomain` y demás, ver
> [`TerrainContext.md`](TerrainContext.md)), los jugadores (ver
> [`PlayersContext.md`](PlayersContext.md)) ni la IA del cliente C++, que es otro sistema (ver
> [`ClientAIContext.md`](ClientAIContext.md)).
> **Archivos que cubre**: `Monitor/entities/animals/**`, `Monitor/utility-ai/**`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. `UtilityBrain` — qué es

<Firma de `IUtilityBehavior` y cómo `UtilityBrain` elige el comportamiento.>

## 2. `AnimalSystem`, `Animal` y `AnimalProfile`

<Ciclo de vida, spawn y perfil por especie.>

## 3. Comportamientos

| Comportamiento | Cuándo puntúa alto |
|---|---|
| `AmbientLocomotionBehavior` | <> |
| `FleeBehavior` | <> |
| `FlyBehavior` | <> |
| `HuntBehavior` | <> |

## 4. Cómo añadir una especie nueva

1. <paso>

## 5. Trampas confirmadas específicas de este flujo

- <trampa>

## 6. Cómo verificarlo

<Arranque `--mock` y qué observar.>
