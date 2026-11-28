# Contexto: sockets y protocolo (C++)

> Ámbito: sockets, bucle del servidor y representación de los comandos del protocolo. En Core:
> `ZappySocket`, `Connection`, `CommandType`, `CommandEntry` y `CommandHistory`. En Server: `Server`,
> `SocketManager`, `ClientSocket`, `ClientType`, `MessageReadResult`, `SocketEvent` y
> `SocketEventType`. Incluye también el punto de entrada `Server/main.cpp`.
> No cubre las reglas del juego ni el estado del mundo (ver
> [`ServerGameContext.md`](ServerGameContext.md)), el parseo de argumentos (ver
> [`ArgsContext.md`](ArgsContext.md)) ni el lado del protocolo en el visualizador (ver
> [`MonitorNetworkContext.md`](MonitorNetworkContext.md)).
> **Archivos que cubre**: `Core/ZappySocket.*`, `Core/Connection.*`, `Core/CommandType.*`,
> `Core/CommandEntry.*`, `Core/CommandHistory.*`, `Server/SocketManager.*`, `Server/SocketEvent.h`,
> `Server/ServerSimple.*`, `Server/main.*`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §5 solo resume.

## 1. `Server` — ciclo de vida

`Server/main.cpp`:

1. En Windows llama a `WSAStartup(MAKEWORD(2, 2), …)`.
2. Valida los argumentos (ver [`ArgsContext.md`](ArgsContext.md) §2).
3. Construye `Server server(args)` y llama a `server.Initialize()` y a `server.Run()`, cuyo valor de
   retorno es el código de salida.
4. En Windows termina con `WSACleanup()`.

Uso: `-p <port> -x <width> -y <height> -t <time> -c <clients> -n <team1> [<team2> ...]`.

<Qué hace `Server::Run`: bucle, multiplexado y tick de tiempo.>

## 2. `SocketManager` y `SocketEvent`

<Tipos de cliente (`ClientType`), lectura de mensajes (`MessageReadResult`) y eventos que emite.>

## 3. Comandos: `CommandType`, `CommandEntry` y `CommandHistory`

<Formato de línea del protocolo, tabla de comandos y qué guarda el historial.>

## 4. Cómo añadir un comando nuevo

1. <paso>

## 5. Trampas confirmadas específicas de este flujo

- <trampa>

## 6. Cómo verificarlo

<Cómo levantar un servidor y conectarle un cliente o el Monitor (`-h 127.0.0.1 -p <port>`).>
