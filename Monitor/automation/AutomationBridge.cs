using System.Text;
using System.Threading.Tasks;
using Godot;
using Godot.Collections;

/// <summary>
/// Puente de desarrollo: expone el Monitor por un socket local para que una herramienta externa
/// (Tools/zappy-mcp) pueda consultar qué hay en pantalla, invocar acciones y pedir capturas.
/// Protocolo de líneas JSON. Portado de XV (Automation/AutomationBridge.cs); ver Context/Automation.md.
/// </summary>
/// <remarks>
/// <para>
/// <b>Apagado salvo que se pida.</b> El nodo vive en game.tscn, pero sin
/// <c>--zappy-automation-port=N</c> en la línea de comandos se elimina en <c>_Ready</c> y el Monitor
/// se comporta exactamente igual que antes. Escucha únicamente en <c>127.0.0.1</c>.
/// </para>
/// <para>
/// <b>Polling en `_Process`, sin hilo aparte.</b> La API de nodos de Godot no es thread-safe; sondear
/// el socket desde `_Process` evita devolver cada comando al hilo principal con `CallDeferred`.
/// </para>
/// <para>
/// <b>Retiene el mock al arrancar.</b> Con el puente encendido el transporte no pide líneas a
/// MockServer hasta que un journey invoca <c>mock.drain</c>: así la captura del mundo vacío no
/// compite con el retardo de 1 s del mock.
/// </para>
/// </remarks>
public partial class AutomationBridge : Node
{
    /// <summary>Prefijo del argumento que enciende el puente.</summary>
    public const string PortArgument = "--zappy-automation-port=";

    private const string LoopbackOnly = "127.0.0.1";

    private readonly TcpServer _server = new();
    private readonly StringBuilder _inbox = new();

    private AutomationCommands _commands;
    private StreamPeerTcp _peer;
    private int _port;

    /// <summary>Lee el puerto de la línea de comandos. Devuelve <c>false</c> —el caso normal—
    /// cuando el flag no está.</summary>
    /// <remarks>
    /// Se miran las <b>dos</b> listas: Godot reparte los argumentos entre las que reconoce
    /// (<c>GetCmdlineArgs</c>) y las que van tras <c>--</c> (<c>GetCmdlineUserArgs</c>).
    /// </remarks>
    public static bool TryReadPort(out int port)
    {
        return TryReadFrom(OS.GetCmdlineUserArgs(), out port)
            || TryReadFrom(OS.GetCmdlineArgs(), out port);
    }

    private static bool TryReadFrom(string[] arguments, out int port)
    {
        port = 0;

        foreach (string argument in arguments)
        {
            if (!argument.StartsWith(PortArgument, System.StringComparison.Ordinal))
                continue;

            return int.TryParse(argument[PortArgument.Length..], out port)
                && port is > 0 and <= 65535;
        }

        return false;
    }

    public override void _Ready()
    {
        if (!TryReadPort(out _port))
        {
            QueueFree();
            return;
        }

        // Connection es un hermano anterior: su _Ready (y el del transporte que crea) ya ha corrido,
        // y ningún _Process ha empezado todavía.
        Connection connection = GetParent().GetNode<Connection>("Connection");
        connection.Transport.HoldMock = true;

        _commands = new AutomationCommands(this, connection);

        Error listening = _server.Listen((ushort)_port, LoopbackOnly);

        if (listening != Error.Ok)
        {
            Log.Error($"[AutomationBridge] No se pudo escuchar en {LoopbackOnly}:{_port}: {listening}");
            return;
        }

        Log.Info($"[AutomationBridge] Puente de automatización en {LoopbackOnly}:{_port}");
    }

    public override void _ExitTree() => _server.Stop();

    public override void _Process(double delta)
    {
        AcceptPending();
        ReadPending();
    }

    /// <summary>
    /// Una sola conexión viva: es una herramienta de desarrollo con un único cliente.
    /// </summary>
    private void AcceptPending()
    {
        if (!_server.IsListening() || !_server.IsConnectionAvailable())
            return;

        StreamPeerTcp incoming = _server.TakeConnection();

        if (_peer is not null && _peer.GetStatus() == StreamPeerTcp.Status.Connected)
        {
            incoming.DisconnectFromHost();
            return;
        }

        _peer = incoming;
        _inbox.Clear();
    }

    private void ReadPending()
    {
        if (_peer is null)
            return;

        _peer.Poll();

        if (_peer.GetStatus() != StreamPeerTcp.Status.Connected)
        {
            _peer = null;
            _inbox.Clear();
            return;
        }

        int available = _peer.GetAvailableBytes();
        if (available <= 0)
            return;

        // Nunca una lectura de tamaño fijo: `GetUtf8String` bloquea si se le piden más bytes de los
        // que hay, y bloquear aquí congelaría el motor entero.
        _inbox.Append(_peer.GetUtf8String(available));
        DrainLines();
    }

    private void DrainLines()
    {
        while (true)
        {
            string buffered = _inbox.ToString();
            int newline = buffered.IndexOf('\n');

            if (newline < 0)
                return;

            string line = buffered[..newline].Trim();
            _inbox.Remove(0, newline + 1);

            if (line.Length > 0)
                _ = Dispatch(line);
        }
    }

    private async Task Dispatch(string line)
    {
        Json json = new();

        if (json.Parse(line) != Error.Ok || json.Data.VariantType != Variant.Type.Dictionary)
        {
            Send(new Dictionary { { "ok", false }, { "error", "JSON inválido." } });
            return;
        }

        Dictionary request = json.Data.AsGodotDictionary();
        Dictionary response = await _commands.Handle(request);

        // El id de ida vuelve en la respuesta: el cliente empareja sin depender del orden, que con
        // `screenshot` o `mock.drain` esperando frames no está garantizado.
        if (request.TryGetValue("id", out Variant requestId))
            response["id"] = requestId;

        Send(response);
    }

    private void Send(Dictionary response)
    {
        if (_peer is null || _peer.GetStatus() != StreamPeerTcp.Status.Connected)
            return;

        _peer.PutData(Encoding.UTF8.GetBytes(Json.Stringify(response) + "\n"));
    }
}
