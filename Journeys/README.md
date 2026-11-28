# Journeys: secuencias guardadas para el puente del Monitor

Un journey es una lista de pasos que se ejecutan seguidos sobre el Monitor vivo, con las esperas de
frame necesarias entre uno y otro. Lo ejecutan `zappy_journey` (MCP) o `capture.py` (CLI), los dos
en [`Tools/zappy-mcp/`](../Tools/zappy-mcp/README.md). El formato es el de XV (`XV/Journeys/`), con
un `expect` adaptado al Monitor.

## Formato

```json
{
  "name": "ui-review-main",
  "description": "Texto libre, para humanos.",
  "settle": 2,
  "steps": [
    { "do": "invoke", "action": "mock.drain" },
    { "do": "wait", "frames": 120 },
    { "do": "expect", "mock_done": true, "min_players": 1 },
    { "do": "screenshot", "as": "02-main-live" }
  ]
}
```

- `name`: opcional; si falta, se toma del nombre de archivo.
- `settle`: frames de espera que se insertan **automáticamente** después de cada paso
  `invoke`/`click`/`type`/`key` (por defecto 2). Un `wait` explícito no lleva settle extra.

### Pasos (`do`)

| `do` | Campos | Qué hace |
|---|---|---|
| `invoke` | `action` (id del catálogo), `times` (def. 1) | Ejecuta una acción de `Monitor/automation/AutomationActions.cs`. |
| `click` | `path`, o `x`+`y` | Click sintético, para lo que no está en el catálogo. |
| `type` | `text`, `path` opcional | Escribe texto en un control. |
| `key` | `keycode` (enum `Key` de Godot) | Tecla sintética. |
| `wait` | `frames` (1-600) | Espera N frames sin tocar nada. |
| `screenshot` | `as`, `control_path` opcional | Captura la pantalla o un control. |
| `expect` | ver abajo | Comprueba el estado sin tocar la app. |

Claves de `expect`. Se pueden combinar varias en un mismo paso y todas tienen que cumplirse:

| Clave | Compara con |
|---|---|
| `view` | Siempre `"Game"` (el Monitor tiene una sola vista). |
| `panel` + `expanded` | `help`, `log`, `teams` o `settings`, expandido o no. |
| `mock_done` | Si ya se ha entregado el guion de `MockServer`. |
| `held` | Si el transporte mock está retenido. |
| `inventory_visible` | Si `InventoryPanel` está visible. |
| `winner_visible` | Si el overlay de ganador está montado. |
| `timeline_live` | Si la barra de tiempo está en Live. |
| `min_players` | Número mínimo de jugadores. |
| `water_visible` / `decorations_visible` / `animals_visible` | Visibilidad real de agua, decoración + césped y fauna en `Terrain` (los interruptores de Settings; por defecto apagados). |
| `action` (+ `executable`) | Que la acción exista (y se pueda ejecutar o no). |

Un `expect` que falla cuenta como fallo de ese paso. Con `stop_on_failure` (el valor por defecto) el
journey se detiene ahí.

## Journeys disponibles

Los cuatro `ui-review-*` alimentan la skill local `.claude/skills/ui-journey`, que a su vez usa la
skill global `ui-state`. **Se ejecutan en este orden** porque cada uno continúa el estado que deja el
anterior:

| Journey | Capturas | Estado que deja |
|---|---|---|
| `ui-review-startup` | `01-startup-empty` | Transporte retenido, mundo vacío, día/noche congelado |
| `ui-review-main` | `02-main-live`, `03-panels-collapsed`, `04-help-panel`, `05-settings-panel` | Guion entregado, paneles como al arrancar |
| `ui-review-selection` | `06-inventory-player`, `07-inventory-tile` | Sin selección (la cámara queda donde siguió al jugador) |
| `ui-review-timeline` | `08-timeline-past`, `09-winner-overlay` | Live, sin overlay |

Cada paso `screenshot` lleva en `as` su slug numerado permanente (`NN-<slug>`). **No se renombra**:
las revisiones emparejan capturas entre sesiones por nombre de archivo.

## Añadir uno nuevo

Basta con añadir un JSON a esta carpeta, sin registrar nada más. Si hace falta un paso que ninguna
acción cubre, se añade la acción al catálogo sobre código real, no un atajo solo para el journey.
Para que un journey nuevo entre en la sesión de revisión, hay que añadirlo a `REVIEW_JOURNEYS` en
`Tools/zappy-mcp/capture.py` y a la tabla de la skill `ui-journey`, con slugs que continúen la
numeración.
