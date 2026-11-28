using System.Threading.Tasks;
using Godot;
using Godot.Collections;

/// <summary>
/// Traduce cada comando del protocolo de automatización a una operación sobre el Monitor vivo.
/// Portado de XV (Automation/AutomationCommands.cs); ver Context/Automation.md.
/// </summary>
/// <remarks>
/// Dos rutas separadas a propósito. Las acciones con id van por <see cref="AutomationActions"/>, que
/// llaman a las mismas piezas que usa el usuario (paneles, Connection, TimelineController). El click
/// y el teclado sintéticos son la excepción para lo que no está en el catálogo.
/// </remarks>
public class AutomationCommands
{
    private readonly Node _host;
    private readonly Connection _connection;
    private readonly Control _ui;
    private readonly Terrain _terrain;
    private readonly AutomationActions _actions;

    /// <summary>Serializa las capturas: dos esperas de `FramePostDraw` en vuelo se roban el frame.</summary>
    private bool _capturing;

    public AutomationCommands(Node host, Connection connection)
    {
        _host = host;
        _connection = connection;
        _ui = host.GetParent().GetNode<Control>("CanvasLayer/UI");
        _terrain = host.GetParent().GetNode<Terrain>("Terrain");
        _actions = new AutomationActions(host, connection);
    }

    public async Task<Dictionary> Handle(Dictionary request)
    {
        string command = request.TryGetValue("cmd", out Variant raw) ? raw.AsString() : null;

        return command switch
        {
            "ping" => Sealed(new Dictionary { { "pong", true } }),
            "state" => Sealed(State()),
            "tree" => Sealed(Tree(request)),
            "invoke" => Sealed(await Invoke(request)),
            "click" => Sealed(Click(request)),
            "type" => Sealed(TypeText(request)),
            "key" => Sealed(PressKey(request)),
            "wait" => Sealed(await Wait(request)),
            "screenshot" => Sealed(await Screenshot(request)),
            "quit" => Sealed(Quit()),
            _ => Fail($"Comando desconocido: '{command ?? "(vacío)"}'."),
        };
    }

    /// <summary>Estado derivado del Monitor vivo: nada de esto se guarda aparte.</summary>
    private Dictionary State()
    {
        Array<Dictionary> actions = new();

        foreach (AutomationAction action in _actions.All)
        {
            Dictionary row = new()
            {
                { "id", action.Id },
                { "label", action.Label },
                { "canExecute", action.CanExecute() },
            };

            string blocked = action.BlockedReason();
            if (blocked is not null)
                row["blockedReason"] = blocked;

            actions.Add(row);
        }

        TimelineController timeline = _connection.Timeline;

        return new Dictionary
        {
            { "view", "Game" },
            { "mock", _connection.UseMockServer },
            { "mockScriptDone", _connection.Transport.MockScriptFinished },
            { "transportHeld", _connection.Transport.HoldMock },
            { "players", _connection.Players.All.Count },
            { "teams", new Array<string>(_connection.TeamNames) },
            {
                "panels", new Dictionary
                {
                    { "help", _connection.Help.IsExpanded },
                    { "log", _connection.MessageLog.IsExpanded },
                    { "teams", _connection.TeamPanel.IsExpanded },
                    { "settings", _connection.Settings.IsExpanded },
                }
            },
            {
                // Visibilidad real de las capas del terreno que conmuta SettingsPanel: cambia mucho
                // una captura y por defecto están apagadas.
                "world", new Dictionary
                {
                    { "water", _terrain.WaterEnabled },
                    { "decorations", _terrain.DecorationsEnabled },
                    { "animals", _terrain.AnimalsEnabled },
                }
            },
            { "inventoryVisible", _connection.InventoryView.Visible },
            { "winnerVisible", _connection.TeamPanel.WinnerVisible },
            { "timelineLive", timeline.IsLive },
            { "timelineBands", timeline.Log.Bands.Count },
            { "timelineCursor", timeline.CursorBandIndex },
            { "actions", actions },
        };
    }

    private Dictionary Tree(Dictionary request)
    {
        bool includeHidden = request.TryGetValue("includeHidden", out Variant raw) && raw.AsBool();

        return new Dictionary
        {
            { "view", "Game" },
            { "controls", UiSnapshot.Describe(_ui, includeHidden) },
        };
    }

    private async Task<Dictionary> Invoke(Dictionary request)
    {
        if (!request.TryGetValue("id", out Variant raw))
            return new Dictionary { { "error", "Falta 'id'." } };

        string id = raw.AsString();
        AutomationAction action = _actions.Find(id);

        if (action is null)
            return new Dictionary { { "error", $"Acción desconocida: '{id}'." } };

        string blocked = action.BlockedReason();
        if (blocked is not null)
            return new Dictionary { { "executed", false }, { "reason", blocked } };

        await action.Run();
        return new Dictionary { { "executed", true } };
    }

    /// <summary>
    /// Click sintético por ruta de control o por coordenadas. Se manda primero un movimiento para que
    /// el control actualice su hover como lo haría un ratón real.
    /// </summary>
    private Dictionary Click(Dictionary request)
    {
        if (!TryResolveTarget(request, out Vector2 position, out string error))
            return new Dictionary { { "error", error } };

        Viewport viewport = _host.GetViewport();

        viewport.PushInput(new InputEventMouseMotion { Position = position, GlobalPosition = position });

        viewport.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = true,
            Position = position,
            GlobalPosition = position,
        });

        viewport.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = false,
            Position = position,
            GlobalPosition = position,
        });

        return new Dictionary { { "clicked", true }, { "x", position.X }, { "y", position.Y } };
    }

    /// <summary>
    /// Da el foco al control y teclea carácter a carácter con eventos sintéticos, para que se
    /// disparen los `TextChanged` internos de Godot.
    /// </summary>
    private Dictionary TypeText(Dictionary request)
    {
        if (!request.TryGetValue("text", out Variant rawText))
            return new Dictionary { { "error", "Falta 'text'." } };

        if (request.TryGetValue("path", out Variant rawPath))
        {
            Control target = UiSnapshot.Resolve(_ui, rawPath.AsString());
            if (target is null)
                return new Dictionary { { "error", $"No hay control en '{rawPath.AsString()}'." } };

            target.GrabFocus();
        }

        Viewport viewport = _host.GetViewport();
        string text = rawText.AsString();

        foreach (char character in text)
        {
            viewport.PushInput(new InputEventKey { Pressed = true, Unicode = character, Keycode = Key.None });
            viewport.PushInput(new InputEventKey { Pressed = false, Unicode = character, Keycode = Key.None });
        }

        return new Dictionary { { "typed", text.Length } };
    }

    /// <summary>Por `path` se usa el centro del rectángulo real del control.</summary>
    private bool TryResolveTarget(Dictionary request, out Vector2 position, out string error)
    {
        position = Vector2.Zero;
        error = null;

        if (request.TryGetValue("path", out Variant rawPath))
        {
            Control target = UiSnapshot.Resolve(_ui, rawPath.AsString());

            if (target is null)
            {
                error = $"No hay control en '{rawPath.AsString()}'.";
                return false;
            }

            if (!target.IsVisibleInTree())
            {
                error = $"El control '{rawPath.AsString()}' no está visible.";
                return false;
            }

            position = target.GetGlobalRect().GetCenter();
            return true;
        }

        if (request.TryGetValue("x", out Variant rawX) && request.TryGetValue("y", out Variant rawY))
        {
            position = new Vector2((float)rawX.AsDouble(), (float)rawY.AsDouble());
            return true;
        }

        error = "Falta 'path' o el par 'x'/'y'.";
        return false;
    }

    /// <summary>
    /// Tecla suelta: llega al control con foco y a los atajos de `_UnhandledInput` (F1/F2/F3 en
    /// Connection, M en MusicPlayer, L en DayNightCycle).
    /// </summary>
    /// <remarks>
    /// <b>El <c>keycode</c> es el del enum <c>Key</c> de Godot, no el virtual-key de Windows.</b>
    /// F1 es <c>4194332</c>, no <c>0x70</c>. Confundirlos no da error: la tecla llega y nadie la atiende.
    /// </remarks>
    private Dictionary PressKey(Dictionary request)
    {
        if (!request.TryGetValue("keycode", out Variant raw))
            return new Dictionary { { "error", "Falta 'keycode'." } };

        Key keycode = (Key)raw.AsInt64();
        Viewport viewport = _host.GetViewport();

        viewport.PushInput(new InputEventKey { Pressed = true, Keycode = keycode, PhysicalKeycode = keycode });
        viewport.PushInput(new InputEventKey { Pressed = false, Keycode = keycode, PhysicalKeycode = keycode });

        return new Dictionary { { "key", (long)keycode } };
    }

    /// <summary>
    /// Cede N frames de proceso antes de responder: <c>PushInput</c> encola, y el efecto de un paso
    /// anterior no está garantizado en pantalla cuando el cliente ya tiene la respuesta.
    /// </summary>
    private async Task<Dictionary> Wait(Dictionary request)
    {
        int frames = request.TryGetValue("frames", out Variant raw) ? (int)raw.AsInt64() : 1;

        if (frames < 1 || frames > 600)
            return new Dictionary { { "error", $"'frames' fuera de rango (1-600): {frames}." } };

        for (int i = 0; i < frames; i++)
            await _host.ToSignal(_host.GetTree(), SceneTree.SignalName.ProcessFrame);

        return new Dictionary { { "frames", frames } };
    }

    /// <summary>
    /// Vuelca el viewport a PNG. La espera de `FramePostDraw` no es opcional: sin ella se lee el
    /// frame anterior. Esa señal <b>no llega nunca en `--headless`</b>.
    /// </summary>
    private async Task<Dictionary> Screenshot(Dictionary request)
    {
        if (_capturing)
            return new Dictionary { { "error", "Ya hay una captura en curso." } };

        if (!request.TryGetValue("path", out Variant rawPath))
            return new Dictionary { { "error", "Falta 'path'." } };

        _capturing = true;
        try
        {
            await _host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

            Image image = _host.GetViewport()?.GetTexture()?.GetImage();
            if (image is null)
                return new Dictionary { { "error", "El viewport no devolvió imagen (¿headless?)." } };

            if (request.TryGetValue("controlPath", out Variant rawControl))
            {
                Control target = UiSnapshot.Resolve(_ui, rawControl.AsString());
                if (target is null)
                    return new Dictionary { { "error", $"No hay control en '{rawControl.AsString()}'." } };

                Rect2 rect = target.GetGlobalRect();
                image = image.GetRegion(new Rect2I(
                    Mathf.RoundToInt(rect.Position.X), Mathf.RoundToInt(rect.Position.Y),
                    Mathf.RoundToInt(rect.Size.X), Mathf.RoundToInt(rect.Size.Y)));
            }

            string path = rawPath.AsString();
            Error saved = image.SavePng(path);

            if (saved != Error.Ok)
                return new Dictionary { { "error", $"SavePng falló: {saved}." } };

            return new Dictionary
            {
                { "path", path },
                { "w", image.GetWidth() },
                { "h", image.GetHeight() },
            };
        }
        finally
        {
            _capturing = false;
        }
    }

    private Dictionary Quit()
    {
        _host.GetTree().Quit();
        return new Dictionary { { "quitting", true } };
    }

    /// <summary>`ok` se deriva de si el manejador dejó un `error`, en un único sitio.</summary>
    private static Dictionary Sealed(Dictionary data)
    {
        data["ok"] = !data.ContainsKey("error");
        return data;
    }

    private static Dictionary Fail(string error) => new() { { "ok", false }, { "error", error } };
}
