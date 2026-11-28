using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

/// <summary>Una acción invocable por id desde el puente de automatización.</summary>
public sealed class AutomationAction
{
    private readonly Func<string> _blockedReason;
    private readonly Func<Task> _run;

    public AutomationAction(string id, string label, Func<string> blockedReason, Func<Task> run)
    {
        Id = id;
        Label = label;
        _blockedReason = blockedReason;
        _run = run;
    }

    public string Id { get; }
    public string Label { get; }

    /// <summary>Motivo por el que no se puede ejecutar ahora, o null si se puede.</summary>
    public string BlockedReason() => _blockedReason?.Invoke();

    public bool CanExecute() => BlockedReason() is null;

    public Task Run() => _run();
}

/// <summary>
/// Catálogo cerrado de acciones del puente. Sustituye al <c>ActionRegistry</c> de XV, que el Monitor
/// no tiene: cada acción llama a las mismas piezas que usa el usuario (paneles, Connection,
/// TimelineController), sin atajos que solo existan para las pruebas. Ver Context/Automation.md §3.
/// </summary>
/// <remarks>
/// Si un journey necesita algo que no está aquí, se añade una acción nueva sobre código real; no se
/// inventa un paso especial en el journey.
/// </remarks>
public class AutomationActions
{
    /// <summary>Líneas del guion del mock que se entregan juntas en <c>mock.drain</c>.</summary>
    private const int DrainChunkSize = 5;

    /// <summary>
    /// Pausa entre tandas de <c>mock.drain</c>. Tiene que superar <c>EventLog.BandGapMs</c> (100 ms)
    /// para que cada tanda sea una franja del timeline: así el número de franjas es fijo en cada
    /// sesión y <c>timeline.jump_middle</c> cae siempre en el mismo punto del guion.
    /// </summary>
    private const double DrainChunkGapSeconds = 0.15;

    /// <summary>Hora del día con la que <c>world.freeze</c> fija la iluminación (0.5 = mediodía).</summary>
    private const float FrozenTimeOfDay = 0.5f;

    private readonly Node _host;
    private readonly Connection _connection;
    private readonly Terrain _terrain;
    private readonly DayNightCycle _dayNight;
    private readonly MusicPlayer _music;
    private readonly List<AutomationAction> _all = new();

    public AutomationActions(Node host, Connection connection)
    {
        _host = host;
        _connection = connection;

        Node game = host.GetParent();
        _terrain = game.GetNode<Terrain>("Terrain");
        _dayNight = game.GetNode<DayNightCycle>("DayNightCycle");
        _music = game.GetNode<MusicPlayer>("MusicPlayer");

        RegisterWorld();
        RegisterPanels();
        RegisterSelection();
        RegisterTimeline();
    }

    public IReadOnlyList<AutomationAction> All => _all;

    public AutomationAction Find(string id) => _all.FirstOrDefault(a => a.Id == id);

    private void Add(string id, string label, Func<string> blocked, Action run) =>
        _all.Add(new AutomationAction(id, label, blocked, () => { run(); return Task.CompletedTask; }));

    private void RegisterWorld()
    {
        _all.Add(new AutomationAction(
            "mock.drain",
            "Entregar el guion del mock",
            () => !_connection.UseMockServer ? "No es modo mock."
                : _connection.Transport.MockScriptFinished ? "El guion del mock ya se entregó."
                : null,
            DrainMockScript));

        Add("world.freeze", "Congelar día/noche y silenciar música", null, () =>
        {
            _dayNight.SetAutoRun(false);
            _dayNight.TimeOfDay = FrozenTimeOfDay;
            _dayNight.Apply(FrozenTimeOfDay);
            _connection.Settings.SetTimeOfDayValue(FrozenTimeOfDay);
            _music.SetMuted(true);
        });
    }

    private void RegisterPanels()
    {
        Add("ui.help.toggle", "Ayuda (F1)", null, () => _connection.Help.Toggle());
        Add("ui.log.toggle", "Log de mensajes (F2)", null, () => _connection.MessageLog.Toggle());
        Add("ui.teams.toggle", "Equipos (F3)", null, () => _connection.TeamPanel.Toggle());
        Add("ui.settings.toggle", "Configuración", null, () => _connection.Settings.Toggle());

        Add("ui.winner.show", "Mostrar overlay de ganador",
            () => _connection.TeamNames.Count == 0 ? "No hay equipos registrados." : null,
            () => _connection.TeamPanel.ShowWinner(_connection.TeamNames[0]));
        Add("ui.winner.hide", "Quitar overlay de ganador", null, () => _connection.TeamPanel.HideWinner());
    }

    private void RegisterSelection()
    {
        Add("select.player.first", "Seleccionar el jugador de id menor",
            () => _connection.Players.All.Count == 0 ? "No hay jugadores." : null,
            () => _connection.SelectPlayer(_connection.Players.All.Min(p => p.Id)));

        Add("select.tile.richest", "Seleccionar la casilla con más recursos",
            () => RichestTile() is null ? "Ninguna casilla tiene recursos." : null,
            () =>
            {
                Tile tile = RichestTile();
                _connection.SelectTile(tile.Coord.X, tile.Coord.Y);
            });

        Add("selection.clear", "Quitar la selección", null, () => _connection.ClearSelection());
    }

    private void RegisterTimeline()
    {
        Add("timeline.jump_middle", "Saltar a la franja central",
            () => _connection.Timeline.Log.Bands.Count < 2 ? "El timeline tiene menos de dos franjas." : null,
            () => _connection.Timeline.JumpTo(_connection.Timeline.Log.Bands.Count / 2));

        Add("timeline.live", "Volver a Live", null, () => _connection.Timeline.GoLive());
    }

    /// <summary>
    /// Entrega el resto del guion de MockServer en tandas separadas por
    /// <see cref="DrainChunkGapSeconds"/>, deja el transporte retenido (no llegan los <c>bct</c>
    /// aleatorios) y termina con <c>GoLive</c>, que reconstruye el mundo sin animaciones a medias.
    /// </summary>
    private async Task DrainMockScript()
    {
        List<string> lines = _connection.Transport.TakeMockScript();

        for (int i = 0; i < lines.Count; i += DrainChunkSize)
        {
            if (i > 0)
            {
                SceneTreeTimer gap = _host.GetTree().CreateTimer(DrainChunkGapSeconds, true);
                await _host.ToSignal(gap, SceneTreeTimer.SignalName.Timeout);
            }

            foreach (string line in lines.Skip(i).Take(DrainChunkSize))
                _connection.Transport.EmitMockLine(line);
        }

        _connection.Timeline.GoLive();
    }

    /// <summary>Casilla con más recursos en total; en empate, la primera recorriendo por filas.</summary>
    private Tile RichestTile()
    {
        Tile best = null;
        int bestTotal = 0;

        for (int y = 0; y < _terrain.Height; y++)
        {
            for (int x = 0; x < _terrain.Width; x++)
            {
                Tile tile = _terrain.GetTile(x, y);
                if (tile == null)
                    continue;

                int total = tile.Inventory.All.Values.Sum();
                if (total > bestTotal)
                {
                    best = tile;
                    bestTotal = total;
                }
            }
        }

        return best;
    }
}
