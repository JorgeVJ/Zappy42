"""Cliente del puente de automatizacion del Monitor de Zappy42: proceso de Godot + socket de comandos.

Portado de XV (Tools/xv-mcp/bridge.py). Separado de `server.py` a proposito: aqui no hay nada de
MCP, asi que este modulo se puede ejercitar desde un REPL o desde `capture.py` sin levantar el
servidor entero.
"""
from __future__ import annotations

import json
import os
import socket
import subprocess
import time
from pathlib import Path

GODOT = Path(
    os.environ.get(
        "ZAPPY_GODOT",
        r"C:\Users\Javi\Documents\Programas y proyectos\Godot"
        r"\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64_console.exe",
    )
)
PROJECT = Path(__file__).resolve().parents[2] / "Monitor"
PORT_ARGUMENT = "--zappy-automation-port="

DEFAULT_PORT = 7777
RESOLUTION = "1600x900"
CONNECT_TIMEOUT = 60.0
CALL_TIMEOUT = 60.0


class BridgeError(RuntimeError):
    pass


class Bridge:
    """Un Monitor vivo y su socket. Reconecta solo si el proceso sigue en pie."""

    def __init__(self, port: int = DEFAULT_PORT) -> None:
        self.port = port
        self.process: subprocess.Popen | None = None
        self.sock: socket.socket | None = None
        self.buffer = b""
        self.next_id = 0

    # -- proceso ---------------------------------------------------------

    def launch(self, port: int | None = None) -> dict:
        """Arranca el Monitor en modo mock con el puente encendido. Siempre con ventana y a
        resolucion fija: `FramePostDraw` no llega en `--headless`, y la posicion inicial de los
        paneles depende del tamano del viewport en `_Ready`."""
        if self.is_running():
            return {"already_running": True, "port": self.port, "pid": self.process.pid}

        if not GODOT.is_file():
            raise BridgeError(f"No existe el binario de Godot: {GODOT} (variable ZAPPY_GODOT).")

        self.port = port or self.port
        self.process = subprocess.Popen(
            [
                str(GODOT),
                "--path", str(PROJECT),
                "--resolution", RESOLUTION,
                "--position", "0,0",
                "--",
                "--mock",
                f"{PORT_ARGUMENT}{self.port}",
            ],
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )

        self._connect()
        return {"launched": True, "port": self.port, "pid": self.process.pid}

    def is_running(self) -> bool:
        return self.process is not None and self.process.poll() is None

    def quit(self) -> dict:
        result = {"quit": False}
        try:
            if self.sock is not None:
                result = self.call("quit")
        except BridgeError:
            pass

        self._drop_socket()

        if self.process is not None:
            try:
                self.process.wait(timeout=10)
            except subprocess.TimeoutExpired:
                self.process.kill()
            self.process = None

        return result

    # -- socket ----------------------------------------------------------

    def _connect(self) -> None:
        """Reintenta hasta que el puente abra el puerto: entre lanzar el proceso y que Godot
        monte el arbol (y compile shaders la primera vez) pasan varios segundos."""
        deadline = time.monotonic() + CONNECT_TIMEOUT
        last: OSError | None = None

        while time.monotonic() < deadline:
            if self.process is not None and self.process.poll() is not None:
                raise BridgeError(
                    f"El Monitor termino al arrancar (codigo {self.process.returncode})."
                )
            try:
                self.sock = socket.create_connection(("127.0.0.1", self.port), timeout=CALL_TIMEOUT)
                self.buffer = b""
                return
            except OSError as error:
                last = error
                time.sleep(0.25)

        raise BridgeError(f"No se pudo conectar a 127.0.0.1:{self.port}: {last}")

    def _drop_socket(self) -> None:
        if self.sock is not None:
            try:
                self.sock.close()
            except OSError:
                pass
        self.sock = None
        self.buffer = b""

    def ensure_connected(self) -> None:
        if self.sock is not None:
            return
        if not self.is_running():
            raise BridgeError("El Monitor no esta arrancado. Usa zappy_launch primero.")
        self._connect()

    # -- protocolo -------------------------------------------------------

    def call(self, cmd: str, **payload) -> dict:
        self.ensure_connected()
        self.next_id += 1
        request = {"cmd": cmd, "id": self.next_id, **payload}

        try:
            self.sock.sendall((json.dumps(request) + "\n").encode("utf-8"))
            response = self._read_line()
        except OSError as error:
            self._drop_socket()
            raise BridgeError(f"El socket fallo durante '{cmd}': {error}") from error

        if not response.get("ok", False):
            raise BridgeError(response.get("error", f"'{cmd}' fallo sin motivo."))

        return response

    def _read_line(self) -> dict:
        while b"\n" not in self.buffer:
            chunk = self.sock.recv(65536)
            if not chunk:
                raise OSError("el puente cerro la conexion")
            self.buffer += chunk

        line, self.buffer = self.buffer.split(b"\n", 1)
        return json.loads(line.decode("utf-8"))
