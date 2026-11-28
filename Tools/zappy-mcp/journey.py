"""Carga y ejecucion de journeys: secuencias guardadas de pasos para el puente de automatizacion.

Portado de XV (Tools/xv-mcp/journey.py). Separado de `server.py` a proposito, mismo motivo que
`bridge.py`: lo usan tanto el servidor MCP como el CLI `capture.py`.
"""
from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from bridge import Bridge, BridgeError

JOURNEYS_DIR = Path(__file__).resolve().parents[2] / "Journeys"

STEP_KINDS = {"invoke", "click", "type", "key", "wait", "screenshot", "expect"}

# Claves que acepta un paso `expect`; cada una se compara contra `state` del puente.
EXPECT_KEYS = {
    "view", "panel", "mock_done", "held", "inventory_visible", "winner_visible",
    "timeline_live", "min_players", "action",
    "water_visible", "decorations_visible", "animals_visible",
}


class JourneyError(RuntimeError):
    pass


def list_journeys() -> list[str]:
    if not JOURNEYS_DIR.is_dir():
        return []
    return sorted(p.stem for p in JOURNEYS_DIR.glob("*.json"))


def load(name: str) -> dict:
    """Carga y valida un journey por nombre (sin extension). Fail-fast: un journey mal formado
    falla al cargar, no a mitad de ejecucion."""
    path = JOURNEYS_DIR / f"{name}.json"
    if not path.is_file():
        raise JourneyError(f"No existe el journey '{name}' ({path}).")

    try:
        loaded = json.loads(path.read_text(encoding="utf-8"))
    except json.JSONDecodeError as error:
        raise JourneyError(f"'{path}' no es JSON valido: {error}") from error

    steps = loaded.get("steps")
    if not isinstance(steps, list) or not steps:
        raise JourneyError(f"'{path}': 'steps' vacio o ausente.")

    for index, step in enumerate(steps):
        do = step.get("do")
        if do not in STEP_KINDS:
            raise JourneyError(f"'{path}', paso {index}: 'do' invalido: {do!r}.")
        if do == "expect" and not any(k in step for k in EXPECT_KEYS):
            raise JourneyError(
                f"'{path}', paso {index}: 'expect' necesita al menos una de {sorted(EXPECT_KEYS)}."
            )
        if do == "expect" and "panel" in step and "expanded" not in step:
            raise JourneyError(f"'{path}', paso {index}: 'panel' necesita 'expanded'.")

    loaded.setdefault("name", name)
    loaded.setdefault("settle", 2)
    return loaded


def _compare(checks: list[str], label: str, actual: Any, expected: Any) -> bool:
    checks.append(f"{label}={actual!r} (esperado {expected!r})")
    return actual == expected


def _expect(bridge: Bridge, step: dict) -> dict:
    """Comprueba un paso 'expect' contra el estado actual, sin tocar la app."""
    state = bridge.call("state")
    checks: list[str] = []
    ok = True

    simple = {
        "view": "view",
        "mock_done": "mockScriptDone",
        "held": "transportHeld",
        "inventory_visible": "inventoryVisible",
        "winner_visible": "winnerVisible",
        "timeline_live": "timelineLive",
    }
    for key, state_key in simple.items():
        if key in step:
            ok = _compare(checks, key, state.get(state_key), step[key]) and ok

    world = {
        "water_visible": "water",
        "decorations_visible": "decorations",
        "animals_visible": "animals",
    }
    for key, world_key in world.items():
        if key in step:
            actual = state.get("world", {}).get(world_key)
            ok = _compare(checks, f"world.{world_key}", actual, bool(step[key])) and ok

    if "panel" in step:
        panel = step["panel"]
        actual = state.get("panels", {}).get(panel)
        ok = _compare(checks, f"panels.{panel}", actual, bool(step["expanded"])) and ok

    if "min_players" in step:
        players = state.get("players", 0)
        checks.append(f"players={players} (minimo {step['min_players']})")
        ok = players >= int(step["min_players"]) and ok

    if "action" in step:
        action_id = step["action"]
        row = next((a for a in state.get("actions", []) if a["id"] == action_id), None)
        if row is None:
            checks.append(f"accion '{action_id}' no registrada")
            ok = False
        elif "executable" in step:
            ok = _compare(
                checks, f"{action_id}.canExecute", bool(row.get("canExecute")),
                bool(step["executable"]),
            ) and ok

    return {"ok": ok, "detail": "; ".join(checks) if checks else "ok"}


def run(
    bridge: Bridge,
    journey: dict,
    shots_dir: Path,
    stop_on_failure: bool = True,
    prefix: bool = True,
) -> dict:
    """Ejecuta un journey ya cargado. No propaga excepciones de paso: cada fallo se reporta en su
    entrada de `steps`.

    Con `prefix=True` (uso interactivo desde el MCP) cada captura sale como `<journey>-<as>.png`;
    con `prefix=False` (`capture.py`, sesion de `UIState/`) sale como `<as>.png`, que ya es el
    `NN-<slug>` permanente.
    """
    settle = journey.get("settle", 2)
    results: list[dict[str, Any]] = []
    screenshots: list[str] = []
    failed_at: int | None = None

    shots_dir.mkdir(parents=True, exist_ok=True)

    for index, step in enumerate(journey["steps"]):
        do = step["do"]
        entry: dict[str, Any] = {"index": index, "do": do}

        try:
            if do == "invoke":
                result = {"executed": True}
                for _ in range(int(step.get("times", 1))):
                    result = bridge.call("invoke", id=step["action"])
                entry["action"] = step["action"]
                entry["ok"] = bool(result["executed"])
                if not entry["ok"]:
                    entry["reason"] = result.get("reason")
                if settle >= 1:
                    bridge.call("wait", frames=settle)

            elif do == "click":
                payload = {"path": step["path"]} if "path" in step else {
                    "x": step["x"],
                    "y": step["y"],
                }
                bridge.call("click", **payload)
                entry["ok"] = True
                if settle >= 1:
                    bridge.call("wait", frames=settle)

            elif do == "type":
                payload = {"text": step["text"]}
                if "path" in step:
                    payload["path"] = step["path"]
                bridge.call("type", **payload)
                entry["ok"] = True
                if settle >= 1:
                    bridge.call("wait", frames=settle)

            elif do == "key":
                bridge.call("key", keycode=step["keycode"])
                entry["ok"] = True
                if settle >= 1:
                    bridge.call("wait", frames=settle)

            elif do == "wait":
                frames = int(step.get("frames", settle if settle >= 1 else 1))
                bridge.call("wait", frames=frames)
                entry["ok"] = True

            elif do == "screenshot":
                label = step.get("as", f"step{index}")
                filename = f"{journey['name']}-{label}.png" if prefix else f"{label}.png"
                target = shots_dir / filename
                payload = {"path": str(target.resolve())}
                if "control_path" in step:
                    payload["controlPath"] = step["control_path"]
                bridge.call("screenshot", **payload)
                entry["ok"] = True
                entry["path"] = str(target)
                screenshots.append(str(target))

            elif do == "expect":
                outcome = _expect(bridge, step)
                entry["ok"] = outcome["ok"]
                entry["detail"] = outcome["detail"]

            else:  # pragma: no cover - load() ya valida 'do'
                entry["ok"] = False
                entry["error"] = f"'do' desconocido: {do!r}."

        except BridgeError as error:
            entry["ok"] = False
            entry["error"] = str(error)

        results.append(entry)

        if not entry["ok"] and failed_at is None:
            failed_at = index
            if stop_on_failure:
                break

    return {
        "ok": True,
        "journey": journey["name"],
        "passed": failed_at is None,
        "failed_at": failed_at,
        "steps": results,
        "screenshots": screenshots,
    }
