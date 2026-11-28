---
name: ui-journey
description: Ruta de captura local de Zappy42 para la skill global `ui-state` (la invoca en su Paso 3). Lanza el Monitor de Godot en modo mock con el puente de automatización, ejecuta los journeys `Journeys/ui-review-*.json` y deja las 9 capturas `NN-<slug>.png` directamente en la carpeta de sesión de `UIState/` que se le pase. Se usa suelta solo para volver a capturar sin pasar por una revisión completa.
---

# ui-journey (Zappy42)

Cumple el contrato `references/journey-skill-contract.md` de la skill global `ui-state` para este
repo. Es un port de la `ui-journey` de XV, con una diferencia: aquí no hay paso de copia.
`Tools/zappy-mcp/capture.py` escribe cada PNG directamente en la carpeta de sesión y no depende de
que el MCP `zappy` esté cargado en la sesión.

**Esta skill no escribe `journey.json`.** Ese manifiesto es cosa de `ui-state` (Paso 4).

Detalle técnico del puente, del catálogo de acciones y de las trampas:
[`Context/Automation.md`](../../../Context/Automation.md).

## Requisitos (comprobar antes de capturar)

1. **Monitor compilado.** Esta skill no compila. Si el C# ha cambiado desde la última compilación,
   hay que compilar primero: `dotnet build Monitor/zappy.csproj`, o bien Godot con
   `--build-solutions` (ver `ARCHITECTURE.md` §3).
2. **Venv del MCP.** Tiene que existir `Tools/zappy-mcp/.venv/Scripts/python.exe`. Si falta, se crea
   siguiendo [`Tools/zappy-mcp/README.md`](../../../Tools/zappy-mcp/README.md) (Instalación).
3. **Nada escuchando en el puerto 7777.** Si hay un Monitor abierto por `zappy_launch`, se cierra
   antes con `zappy_quit`.

## Flujo

1. Recibir la carpeta de sesión de `ui-state` (`UIState/<YYYY-MM-DD_HHmm>-<slug>/`).
2. Ejecutar desde la raíz del repo, con un timeout amplio (unos 5 min: el primer arranque compila
   shaders):
   ```bash
   Tools/zappy-mcp/.venv/Scripts/python.exe Tools/zappy-mcp/capture.py --out "UIState/<sesión>"
   ```
3. Leer el resumen JSON que imprime.
   - Si `passed` es `false`, **parar**: informar del `journey`, `failed_at` y `failed_step`. Un
     `expect` fallido significa que la captura siguiente habría mostrado la pantalla equivocada.
     No se reintenta a ciegas ni se entregan capturas parciales como sesión completa.
4. Comprobar que la carpeta contiene exactamente estos 9 PNG y devolver la lista a `ui-state`.

## Journeys y slugs permanentes

Se ejecutan en este orden porque cada uno continúa el estado del anterior:

| Journey | Capturas | Qué muestra |
|---|---|---|
| `ui-review-startup` | `01-startup-empty` | Arranque: mundo vacío, paneles Log y Equipos abiertos, bandeja |
| `ui-review-main` | `02-main-live` | Partida mock completa, vista por defecto |
| | `03-panels-collapsed` | Log y Equipos plegados en la bandeja |
| | `04-help-panel` | Panel de ayuda (F1) |
| | `05-settings-panel` | Panel de configuración |
| `ui-review-selection` | `06-inventory-player` | Inventario del jugador de id menor, con la cámara siguiéndolo |
| | `07-inventory-tile` | Inventario de la casilla con más recursos |
| `ui-review-timeline` | `08-timeline-past` | Barra de tiempo en la franja central (fuera de Live) |
| | `09-winner-overlay` | Overlay de equipo ganador |

Un slug no se renombra nunca. Una pantalla nueva recibe el siguiente número libre (`10-…`) y se
añade también a `REVIEW_JOURNEYS` en `capture.py` y a `Journeys/README.md`.

## Notas de implementación (por si un journey deja de pasar)

- **El transporte mock arranca retenido** cuando el puente está encendido, y así sale `01` vacío de
  forma determinista. `mock.drain` entrega el guion en tandas de 5 líneas separadas 150 ms. La pausa
  tiene que superar los 100 ms de `EventLog.BandGapMs` para que haya siempre el mismo número de
  franjas y `08` caiga en el mismo punto. Después, `GoLive` reconstruye el mundo sin animaciones a
  medias.
- **`world.freeze`** fija la hora del día en 0.5 y silencia la música. Sin esto, la iluminación
  cambia entre sesiones según cuánto haya tardado el arranque.
- **No es reproducible** (queda anotado, no se corrige):
  - La hora de reloj que antepone `MessageLogPanel` a cada línea.
  - El movimiento fino de `CrowdSystem` dentro de una casilla.
  - La cámara en `07`–`09` queda donde la dejó el seguimiento del jugador en `06`; es la misma en
    cada sesión, pero no es la cámara inicial.
- **`07-inventory-tile` se captura antes que `06`, con la cámara todavía fija.** La selección de
  casilla dibuja la rejilla, y sus líneas finas amplifican cualquier variación de cámara. Capturada
  después de seguir al jugador (al que `CrowdSystem` sigue moviendo), difería un 4 % entre sesiones,
  aunque se esperasen 240 frames. El orden de captura no cambia los nombres: los fija `as`.
- **No hay pantalla de error/desconexión.** Si falla la conexión real, `ServerTransport` solo escribe
  `Log.Error` y la UI queda igual que `01`, así que no aporta nada capturarla.
- **Keycodes de Godot, no de Windows** (F1 `4194332`), si algún journey usa `key`.
- **Nunca `--headless`**: `FramePostDraw` no llega y la captura se queda colgada.
- **Resolución fija 1600×900** (`bridge.py`). Las posiciones iniciales de `MessageLogPanel` y
  `TeamProgressPanel` dependen del tamaño del viewport en `_Ready`, así que cambiarla altera todas
  las capturas.
