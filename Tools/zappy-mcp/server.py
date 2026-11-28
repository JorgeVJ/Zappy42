"""Servidor MCP para controlar el Monitor (Godot) de Zappy42.

Portado de XV (Tools/xv-mcp/server.py). En vez de adivinar donde esta un boton en una captura
anterior, se pregunta al arbol vivo y se actua sobre el.

Dos rutas de interaccion, a proposito:
  - `zappy_invoke` por id del catalogo de `Monitor/automation/AutomationActions.cs` es la principal.
  - `zappy_click` / `zappy_type` / `zappy_key` son la excepcion para lo que no esta en el catalogo.
"""
from __future__ import annotations

import tempfile
from pathlib import Path

from mcp.server.mcpserver import Image, MCPServer

from bridge import Bridge, BridgeError
from journey import JourneyError, list_journeys, load as load_journey, run as run_journey

mcp = MCPServer(
    name="zappy",
    instructions=(
        "Controla el Monitor Godot de Zappy42 (arranca en modo mock con el transporte retenido). "
        "Empieza siempre por zappy_state: da paneles, jugadores, estado del mock y las acciones "
        "del catalogo. Prefiere zappy_invoke sobre zappy_click cuando exista una accion."
    ),
)

bridge = Bridge()
shots = Path(tempfile.gettempdir()) / "zappy-mcp-shots"


def _fail(error: BridgeError | JourneyError) -> dict:
    return {"ok": False, "error": str(error)}


@mcp.tool(description="Arranca el Monitor en modo mock con el puente de automatizacion y espera a que este listo.")
def zappy_launch(port: int = 7777) -> dict:
    try:
        return bridge.launch(port)
    except BridgeError as error:
        return _fail(error)


@mcp.tool(description="Cierra el Monitor.")
def zappy_quit() -> dict:
    try:
        return bridge.quit()
    except BridgeError as error:
        return _fail(error)


@mcp.tool(
    description=(
        "Estado actual: paneles expandidos, jugadores, equipos, estado del mock y del timeline, "
        "y las acciones del catalogo con si se pueden ejecutar. Es el punto de partida de todo."
    )
)
def zappy_state() -> dict:
    try:
        state = bridge.call("state")
        state.pop("id", None)
        return state
    except BridgeError as error:
        return _fail(error)


@mcp.tool(
    description=(
        "Controles visibles bajo CanvasLayer/UI, con ruta estable, tipo, texto y rectangulo. "
        "Usa 'contains' para filtrar por ruta, tipo o texto."
    )
)
def zappy_tree(contains: str = "", include_hidden: bool = False) -> dict:
    try:
        tree = bridge.call("tree", includeHidden=include_hidden)
        controls = tree["controls"]

        if contains:
            needle = contains.lower()
            controls = [
                c for c in controls
                if needle in c["path"].lower()
                or needle in c["type"].lower()
                or needle in str(c.get("text", "")).lower()
            ]

        return {"view": tree["view"], "count": len(controls), "controls": controls}
    except BridgeError as error:
        return _fail(error)


@mcp.tool(
    description=(
        "Invoca una accion del catalogo por su id (p. ej. 'mock.drain', 'ui.help.toggle'). "
        "Ruta preferente: no depende del layout. Una accion no ejecutable devuelve su motivo."
    )
)
def zappy_invoke(action_id: str) -> dict:
    try:
        result = bridge.call("invoke", id=action_id)
        return {"executed": result["executed"], "reason": result.get("reason")}
    except BridgeError as error:
        return _fail(error)


@mcp.tool(
    description=(
        "Click sobre un control por su ruta (de zappy_tree) o sobre coordenadas sueltas. Para lo "
        "que no esta en el catalogo: filas de jugador, botones de la bandeja, el mundo 3D."
    )
)
def zappy_click(path: str = "", x: float | None = None, y: float | None = None) -> dict:
    try:
        if path:
            return bridge.call("click", path=path)
        if x is None or y is None:
            return {"ok": False, "error": "Da 'path', o el par 'x' e 'y'."}
        return bridge.call("click", x=x, y=y)
    except BridgeError as error:
        return _fail(error)


@mcp.tool(description="Escribe texto en un control (le da el foco y teclea caracter a caracter).")
def zappy_type(text: str, path: str = "") -> dict:
    try:
        payload = {"text": text}
        if path:
            payload["path"] = path
        return bridge.call("type", **payload)
    except BridgeError as error:
        return _fail(error)


@mcp.tool(
    description=(
        "Pulsa una tecla. Llega al control con el foco y a los atajos del Monitor (F1 ayuda, "
        "F2 log, F3 equipos, M musica, L ciclo dia/noche). OJO: keycodes del enum Key de GODOT, "
        "no virtual-key de Windows -- F1=4194332, F2=4194333, F3=4194334, Escape=4194305, "
        "Intro=4194309. Una tecla equivocada no da error: no la atiende nadie."
    )
)
def zappy_key(keycode: int) -> dict:
    try:
        return bridge.call("key", keycode=keycode)
    except BridgeError as error:
        return _fail(error)


@mcp.tool(
    description=(
        "Captura la pantalla del Monitor y la devuelve como imagen. Con 'control_path' recorta "
        "ese control."
    )
)
def zappy_screenshot(control_path: str = ""):
    # Sin anotacion de retorno: `Image` no tiene esquema pydantic, y un `-> Image | dict` rompe
    # el registro de la tool al arrancar el servidor (confirmado en XV).
    shots.mkdir(parents=True, exist_ok=True)
    target = shots / "shot.png"

    payload = {"path": str(target)}
    if control_path:
        payload["controlPath"] = control_path

    bridge.call("screenshot", **payload)
    return Image(data=target.read_bytes(), format="png")


@mcp.tool(
    description=(
        "Ejecuta un journey guardado en Journeys/ (invoke/click/type/key/wait/screenshot/expect) "
        "con las esperas de frame entre pasos. Sin 'name' lista los disponibles. Las capturas "
        "salen en la carpeta temporal zappy-mcp-shots como <journey>-<as>.png."
    )
)
def zappy_journey(name: str = "", stop_on_failure: bool = True) -> dict:
    if not name:
        return {"ok": True, "journeys": list_journeys()}

    try:
        journey = load_journey(name)
        return run_journey(bridge, journey, shots, stop_on_failure=stop_on_failure)
    except (BridgeError, JourneyError) as error:
        return _fail(error)


if __name__ == "__main__":
    mcp.run()
