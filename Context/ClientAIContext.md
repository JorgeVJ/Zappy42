# Contexto: IA del cliente

> Ámbito: el cliente IA en C++. Comprende el punto de entrada y sus opciones (`Client/main.cpp`,
> `ClientOptions`), `ClientGame`, la memoria `Blackboard`, las pujas `Bid`, la interfaz `IAgent` con
> sus agentes (`AgentExplorer`, `AgentFeeder`, `AgentStoner`, `AgentChaman` y `AgentBreeder`), los
> servicios `ExplorationService` e `InfluenceService` (con `Influence` y `TileInfluenceState`),
> `MessageEntry` y el tratamiento de respuestas de `responses.cpp`.
> No cubre sockets ni `CommandHistory` (ver [`NetworkContext.md`](NetworkContext.md)), el modelo del
> mundo que comparte con el servidor (ver [`ServerGameContext.md`](ServerGameContext.md)) ni la
> utility-AI de la fauna del Monitor (ver [`AnimalsContext.md`](AnimalsContext.md)).
> **Archivos que cubre**: `Client/**`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §5 solo resume.

## 1. Decisión por pujas — qué es

Según `README.md`, cada agente genera acciones candidatas (`Bid`), que se puntúan con funciones de
utilidad a partir del estado del `Blackboard` (hambre, exploración, recursos…). Gana la acción con
mayor puntuación. <Verificar contra `ClientGame`, `IAgent` y `Bid`.>

## 2. `Blackboard`

<Qué guarda, quién escribe y quién lee.>

## 3. Agentes

| Agente | Responsabilidad |
|---|---|
| `AgentExplorer` | <> |
| `AgentFeeder` | <> |
| `AgentStoner` | <> |
| `AgentChaman` | <> |
| `AgentBreeder` | <> |

## 4. Servicios: `ExplorationService` e `InfluenceService`

<>

## 5. Cómo añadir un agente nuevo

1. Crear `Client/AgentX.h` y `Client/AgentX.cpp` que hereden de `IAgent`.
2. Añadir `AgentX` a `SRC-CLIENT` en el `Makefile` y a `Client/Client.vcxproj` y
   `Client/Client.vcxproj.filters` (ver [`CLAUDE.md`](../CLAUDE.md), convención 2).
3. <registrarlo en `Client/main.cpp` o `ClientGame`>

## 6. Trampas confirmadas específicas de este flujo

- <trampa>

## 7. Cómo verificarlo

Uso: `./client -n <team> -p <port> [-h <hostname>]` (`-h` vale `localhost` por defecto).
<Escenario reproducible contra un servidor local.>
