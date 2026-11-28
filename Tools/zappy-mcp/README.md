# zappy-mcp: control del Monitor de Zappy42

Herramientas para conducir el Monitor (Godot 4.7 .NET) desde Claude Code: ver qué hay en pantalla,
invocar acciones y capturar la ventana. Es un port de `XV/Tools/xv-mcp/` al Monitor.

## Cómo encaja

```
Claude Code  --stdio-->  server.py  --TCP 127.0.0.1-->  AutomationBridge (dentro del Monitor)
capture.py   --------------------------TCP 127.0.0.1-->  AutomationBridge
```

El puente está en `Monitor/automation/` y **solo se enciende si el Monitor arranca con
`--zappy-automation-port=N`**. Sin ese flag no abre ningún socket y el nodo se elimina a sí mismo.
El detalle completo está en [`Context/Automation.md`](../../Context/Automation.md).

## Instalación

```powershell
cd Tools\zappy-mcp
& "C:\Users\Javi\AppData\Local\Programs\Python\Python311\python.exe" -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
```

`.venv` no se versiona; lo demás sí. El servidor MCP se registra en `/.mcp.json` y Claude Code lo
carga al abrir una sesión nueva en el repo.

El Monitor tiene que estar compilado antes (ver [`ARCHITECTURE.md`](../../ARCHITECTURE.md) §3).
El binario de Godot se toma de la variable `ZAPPY_GODOT`; si no está definida, se usa la ruta por
defecto de `bridge.py`.

## `capture.py`: sesión de capturas

```powershell
.\.venv\Scripts\python.exe capture.py --out ..\..\UIState\2026-09-14_1200-baseline
```

Lanza el Monitor en modo mock a 1600×900 y ejecuta en orden los journeys `ui-review-*` de
[`Journeys/`](../../Journeys/README.md). Cada PNG se escribe **directamente** en `--out` como
`NN-<slug>.png`. Al terminar imprime un resumen JSON y sale con código 1 si algún journey falla.
La skill local `.claude/skills/ui-journey` se apoya en este script.

## Tools del MCP `zappy`

| Tool | Para qué |
|---|---|
| `zappy_launch` / `zappy_quit` | Abrir y cerrar el Monitor (mock, con ventana, transporte retenido). |
| `zappy_state` | **Empezar siempre por aquí**: paneles, jugadores, mock, timeline y catálogo de acciones. |
| `zappy_tree` | Controles visibles bajo `CanvasLayer/UI`, con ruta estable, tipo, texto y rectángulo. |
| `zappy_invoke` | Ejecuta una acción del catálogo por id. **Es la vía preferente.** |
| `zappy_click` | Click por ruta de control o por coordenadas, para lo que no está en el catálogo. |
| `zappy_type` | Escribe en un campo. |
| `zappy_key` | Tecla sintética (keycodes de **Godot**, no los virtual-key de Windows). |
| `zappy_screenshot` | Captura la pantalla, o solo un control con `control_path`. |
| `zappy_journey` | Ejecuta un journey de `Journeys/`; sin `name`, lista los disponibles. |

## Tres cosas que hay que saber

- **Primero `zappy_invoke`, luego `zappy_click`.** Las acciones del catálogo llaman a las mismas
  piezas que usa el usuario y no dependen del layout.
- **`zappy_key` usa los keycodes de Godot.** F1 es `4194332`, F2 `4194333`, F3 `4194334` y Escape
  `4194305`. Si mandas una tecla equivocada no da error: simplemente nadie la atiende.
- **Nunca `--headless`.** La captura depende de `FramePostDraw`, que no llega sin servidor de render.
