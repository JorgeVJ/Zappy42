using Godot;
using System.Collections.Generic;

/// <summary>
/// Hub central: cablea los componentes (transporte, dispatcher, managers, UI) y
/// mantiene el estado compartido entre los handlers del protocolo (repartidos en
/// Connection.Players.cs / Connection.Eggs.cs / Connection.System.cs).
/// </summary>
/// <remarks>
/// El transporte (socket real o MockServer) vive en ServerTransport, que emite
/// LineReceived(line) por cada línea completa del protocolo; este hub la pasa al
/// MessageDispatcher, que enruta por comando a los métodos handler de las clases
/// parciales. La selección por click vive en SelectionController.
/// </remarks>
public partial class Connection : Node
{
    private PlayerManager playerManager;
    private EggManager eggManager;
    private Terrain terrainManager;

    [Export]
    private InventoryPanel inventoryPanel;

    private MessageLogPanel _logPanel;
    private TeamProgressPanel _teamPanel;
    private SettingsPanel _settingsPanel;
    private HelpPanel _helpPanel;
    private SpeedControlPanel _speedPanel;
    private TimelineBar _timelineBar;

    private Camera camera;

    private Control _ui;

    private ServerTransport _transport;
    private MessageDispatcher _dispatcher;
    private SelectionController _selectionController;
    private CameraFollowBehavior _followBehavior;

    /// <summary>
    /// Pon a true para usar el servidor simulado sin intentar conexión real.
    /// </summary>
    [Export]
    public bool UseMockServer = true;

    private CrowdSystem _crowd;

    /// <remarks>
    /// Accesos de solo lectura para el puente de automatización (Monitor/automation/), que actúa
    /// sobre las mismas piezas que el usuario en vez de duplicar su lógica.
    /// </remarks>
    public MessageLogPanel MessageLog => _logPanel;
    public TeamProgressPanel TeamPanel => _teamPanel;
    public SettingsPanel Settings => _settingsPanel;
    public HelpPanel Help => _helpPanel;
    public InventoryPanel InventoryView => inventoryPanel;
    public ServerTransport Transport => _transport;
    public TimelineController Timeline => _timeline;
    public PlayerManager Players => playerManager;
    public IReadOnlyList<string> TeamNames => teams;

    public override void _Ready()
    {
        SetupNodeReferences();

        _followBehavior = SetupCameraAndSelection();
        SetupCrowdSystem();
        SetupPanels();
        SetupTransport();
        SetupDispatcherAndTimeline();
    }

    private void SetupNodeReferences()
    {
        playerManager = GetNode<PlayerManager>("PlayerManager");
        terrainManager = GetParent().GetNode<Terrain>("Terrain");
        camera = GetParent().GetNode<Camera>("Camera");
        eggManager = GetNode<EggManager>("EggManager");
        _ui = GetParent().GetNode<Control>("CanvasLayer/UI");
    }

    private CameraFollowBehavior SetupCameraAndSelection()
    {
        _selectionController = new SelectionController(terrainManager, inventoryPanel);
        camera.OnLeftClick += _selectionController.HandleLeftClick;

        CameraFollowBehavior followBehavior = new CameraFollowBehavior();
        camera.AddChild(followBehavior);
        return followBehavior;
    }

    /// <summary>
    /// Posicionamiento dinámico (steering) de los jugadores dentro de su tile.
    /// </summary>
    private void SetupCrowdSystem()
    {
        _crowd = new CrowdSystem();
        AddChild(_crowd);
        _crowd.Setup(playerManager, terrainManager);
    }

    /// <remarks>
    /// Toda la UI cuelga del contenedor CanvasLayer/UI (_ui). _logPanel y
    /// _teamPanel se añaden dinámicamente con AddChild() aquí, lo que los deja
    /// por detrás de TimelineBar (declarada en game.tscn bajo CanvasLayer/UI) en
    /// el orden de hermanos: en Godot, hermanos posteriores se dibujan y reciben
    /// input por encima de los anteriores. Forzamos a TimelineBar al final
    /// para que su slider no quede tapado por esos paneles.
    /// </remarks>
    private void SetupPanels()
    {
        _logPanel = new MessageLogPanel();
        _ui.AddChild(_logPanel);

        _teamPanel = new TeamProgressPanel();
        _ui.AddChild(_teamPanel);
        _teamPanel.PlayerSelected += SelectPlayer;

        _settingsPanel = new SettingsPanel();
        _ui.AddChild(_settingsPanel);
        WireSettingsPanel();

        _helpPanel = new HelpPanel();
        _ui.AddChild(_helpPanel);

        _speedPanel = _ui.GetNode<SpeedControlPanel>("SpeedControlPanel");
        _speedPanel.SpeedChanged += OnSpeedChanged;

        _timelineBar = _ui.GetNode<TimelineBar>("TimelineBar");
        _ui.MoveChild(_timelineBar, _ui.GetChildCount() - 1);
    }

    /// <summary>
    /// Conecta los interruptores del panel de configuración a los toggles de
    /// render de Terrain y al mute de MusicPlayer, y mantiene el interruptor de
    /// sonido sincronizado con la tecla M.
    /// </summary>
    private void WireSettingsPanel()
    {
        _settingsPanel.WaterToggled += terrainManager.SetWaterEnabled;
        _settingsPanel.DecorationsToggled += terrainManager.SetDecorationsEnabled;
        _settingsPanel.AnimalsToggled += terrainManager.SetAnimalsEnabled;

        MusicPlayer music = GetParent().GetNode<MusicPlayer>("MusicPlayer");
        _settingsPanel.SoundToggled += on => music.SetMuted(!on);
        music.MutedChanged += muted => _settingsPanel.SetSoundOn(!muted, false);

        WireDayNightPanel();
    }

    /// <summary>
    /// Conecta el interruptor de ciclo y el deslizador de hora del día del
    /// SettingsPanel con DayNightCycle, y mantiene el interruptor sincronizado
    /// con la tecla L (señal AutoRunChanged), igual que el sonido con la tecla M.
    /// </summary>
    private void WireDayNightPanel()
    {
        DayNightCycle dayNight = GetParent().GetNode<DayNightCycle>("DayNightCycle");

        _settingsPanel.DayNightAutoToggled += on => dayNight.SetAutoRun(on);
        _settingsPanel.TimeOfDayChanged += t =>
        {
            dayNight.TimeOfDay = t;
            dayNight.Apply(t);
        };
        dayNight.AutoRunChanged += on => _settingsPanel.SetDayNightAuto(on, false);

        _settingsPanel.SetDayNightAuto(dayNight.AutoRun, false);
        _settingsPanel.SetTimeOfDayValue(dayNight.TimeOfDay);
    }

    /// <summary>
    /// Decide internamente mock vs. socket real (ParseConnectionArgs) y nos
    /// avisa con UseMockServer cuál fue el resultado (p. ej. para el log inicial).
    /// </summary>
    private void SetupTransport()
    {
        _transport = new ServerTransport();
        _transport.UseMockServer = UseMockServer;
        AddChild(_transport);
        UseMockServer = _transport.UseMockServer;

        _transport.LineReceived += OnLineReceived;
        _transport.Disconnected += OnTransportDisconnected;
    }

    private void SetupDispatcherAndTimeline()
    {
        _dispatcher = new MessageDispatcher();
        RegisterSystemHandlers(_dispatcher);
        RegisterPlayerHandlers(_dispatcher);
        RegisterEggHandlers(_dispatcher);

        _timeline = new TimelineController(this, _dispatcher);
        _timelineBar.Setup(_timeline);
    }

    /// <summary>
    /// Línea completa del protocolo (real o mock): loguear y entregar a la
    /// barra de tiempo, que decide si se despacha en vivo o solo se acumula.
    /// </summary>
    private void OnLineReceived(string line)
    {
        string[] parts = line.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return;

        _logPanel.Log(parts[0], line);
        _timeline.OnLineReceived(line);
    }

    private void OnTransportDisconnected(string reason)
    {
        _logPanel?.Log("NET", $"Servidor desconectado: {reason}");
    }

    /// <summary>
    /// Durante el replay instantáneo de la barra de tiempo no se reenvían
    /// comandos al servidor (mct, sgt, GRAPHIC...): solo se reproduce el
    /// log ya recibido.
    /// </summary>
    public void SendMessage(string msg)
    {
        if (ReplayInstant)
            return;

        _transport.SendMessage(msg);
    }

    /// <summary>
    /// Selecciona un jugador por id: muestra su inventario y la cámara lo sigue. Es lo que hace
    /// pulsar su fila en TeamProgressPanel.
    /// </summary>
    public void SelectPlayer(int id)
    {
        if (playerManager.TryGet(id, out Player p))
        {
            _selectionController.ShowInventory(p);
            _followBehavior.StartFollowing(p);
        }
    }

    /// <summary>
    /// Selecciona la casilla (x, y) y muestra su inventario, igual que clicar el terreno. Devuelve
    /// false si la casilla no existe (mapa sin inicializar o fuera de rango).
    /// </summary>
    public bool SelectTile(int x, int y)
    {
        Tile tile = terrainManager.GetTile(x, y);
        if (tile == null)
            return false;

        terrainManager.SelectTile(x, y);
        _selectionController.ShowInventory(tile);
        return true;
    }

    /// <summary>Quita cualquier selección: resaltado, casilla, seguimiento de cámara e inventario.</summary>
    public void ClearSelection()
    {
        _followBehavior.StopFollowing();
        terrainManager.DeselectTile();
        _selectionController.ShowInventory(null);
        inventoryPanel.HidePanel();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.F1)
                _helpPanel.Toggle();
            else if (key.Keycode == Key.F2)
                _logPanel.Toggle();
            else if (key.Keycode == Key.F3)
                _teamPanel.Toggle();
        }
    }

    /// <summary>
    /// Helpers compartidos para los handlers del protocolo (network/Connection*.cs).
    /// </summary>
    /// <remarks>
    /// Comprueba que el mensaje tenga al menos <paramref name="minLength"/> tokens
    /// (incluyendo parts[0], el comando). Si no, loguea un warning con el comando y
    /// la longitud recibida y devuelve false: el handler debe hacer <c>return</c>
    /// sin procesar el mensaje. Evita IndexOutOfRangeException con mensajes cortos
    /// o malformados.
    /// </remarks>
    private static bool RequireLength(string[] parts, int minLength, string command)
    {
        if (parts.Length >= minLength)
            return true;

        Log.Warn($"[{command}] Mensaje malformado: se esperaban al menos {minLength} campos, llegaron {parts.Length}.");
        return false;
    }

    /// <summary>
    /// int.TryParse con log de error si falla. Usar en lugar de int.Parse directo
    /// sobre campos del mensaje: un valor no numérico (mensaje corrupto/malformado)
    /// se descarta sin lanzar FormatException.
    /// </summary>
    private static bool TryParseField(string text, string command, string fieldName, out int value)
    {
        if (int.TryParse(text, out value))
            return true;

        Log.Error($"[{command}] Campo '{fieldName}' inválido: \"{text}\" no es un entero.");
        return false;
    }
}
