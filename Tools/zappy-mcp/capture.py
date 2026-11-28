"""CLI de captura para la skill local `ui-journey`: lanza el Monitor, ejecuta los journeys de
revision en orden y deja cada PNG directamente en la carpeta de sesion como `NN-<slug>.png`.

No existe en XV: alli la skill copiaba de `%TEMP%\\xv-mcp-shots` a `UIState/` quitando un prefijo.
Escribir directamente en `--out` elimina ese paso y hace que la captura no dependa de que el MCP
`zappy` este registrado en la sesion de Claude Code.

Uso:
    .venv\\Scripts\\python.exe capture.py --out ..\\..\\UIState\\2026-09-14_1200-baseline
    .venv\\Scripts\\python.exe capture.py --out C:\\tmp\\probe ui-review-startup ui-review-main
"""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

from bridge import DEFAULT_PORT, Bridge, BridgeError
from journey import JourneyError, load, run

# Orden obligatorio: cada journey continua el estado que deja el anterior (transporte retenido →
# guion entregado → seleccion → timeline). No son independientes.
REVIEW_JOURNEYS = [
    "ui-review-startup",
    "ui-review-main",
    "ui-review-selection",
    "ui-review-timeline",
]


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawTextHelpFormatter)
    parser.add_argument("--out", required=True, type=Path, help="Carpeta de sesion (se crea si no existe).")
    parser.add_argument("--port", type=int, default=DEFAULT_PORT)
    parser.add_argument("journeys", nargs="*", default=REVIEW_JOURNEYS)
    args = parser.parse_args()

    out: Path = args.out.resolve()
    out.mkdir(parents=True, exist_ok=True)

    bridge = Bridge(args.port)
    summary: dict = {"out": str(out), "passed": True, "journeys": []}

    try:
        bridge.launch()
        for name in args.journeys:
            result = run(bridge, load(name), out, stop_on_failure=True, prefix=False)
            summary["journeys"].append(
                {
                    "journey": name,
                    "passed": result["passed"],
                    "failed_at": result["failed_at"],
                    "screenshots": [Path(p).name for p in result["screenshots"]],
                    "failed_step": (
                        result["steps"][result["failed_at"]]
                        if result["failed_at"] is not None else None
                    ),
                }
            )
            if not result["passed"]:
                summary["passed"] = False
                break
    except (BridgeError, JourneyError) as error:
        summary["passed"] = False
        summary["error"] = str(error)
    finally:
        bridge.quit()

    print(json.dumps(summary, indent=2, ensure_ascii=False))
    return 0 if summary["passed"] else 1


if __name__ == "__main__":
    sys.exit(main())
