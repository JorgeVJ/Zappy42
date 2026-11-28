using System.Collections.Generic;
using System.Reflection;
using Godot;
using Godot.Collections;

/// <summary>
/// Recorre un subárbol de <see cref="Control"/> y lo describe como datos planos: ruta, tipo,
/// texto, rectángulo en pantalla y estado. Es lo que permite a una herramienta externa preguntar
/// "qué hay en pantalla" en vez de adivinar coordenadas. Portado de XV (Automation/UiSnapshot.cs).
/// </summary>
/// <remarks>
/// Solo lectura: no toca el árbol ni dispara nada. La ruta es <b>relativa a la raíz que se le
/// pase</b> (<c>CanvasLayer/UI</c>), no absoluta desde <c>GetTree().Root</c>.
/// </remarks>
public static class UiSnapshot
{
    /// <summary>Describe el subárbol de <paramref name="root"/>, saltándose lo que no se ve.</summary>
    /// <param name="includeHidden">Con <c>false</c> (lo normal) se podan las ramas invisibles
    /// enteras: si un panel está oculto, sus hijos tampoco interesan.</param>
    public static Array<Dictionary> Describe(Control root, bool includeHidden = false)
    {
        Array<Dictionary> rows = new();

        if (root is not null)
            Walk(root, root, string.Empty, rows, includeHidden);

        return rows;
    }

    /// <summary>Resuelve una ruta devuelta por <see cref="Describe"/> al nodo que la produjo.</summary>
    public static Control Resolve(Control root, string path)
    {
        if (root is null || string.IsNullOrEmpty(path))
            return root;

        Control current = root;

        foreach (string segment in path.Split('/'))
        {
            if (segment.Length == 0)
                continue;

            current = FindChild(current, segment);
            if (current is null)
                return null;
        }

        return current;
    }

    /// <summary>Busca entre los hijos el que produciría ese mismo segmento. Recorre con la misma
    /// numeración que <see cref="Walk"/>, para que describir y resolver no puedan divergir.</summary>
    private static Control FindChild(Control parent, string segment)
    {
        foreach ((Control child, string childSegment) in SegmentedChildren(parent))
        {
            if (childSegment == segment)
                return child;
        }

        return null;
    }

    private static void Walk(Control node, Control root, string path, Array<Dictionary> rows,
        bool includeHidden)
    {
        bool visible = node.IsVisibleInTree();

        if (!visible && !includeHidden)
            return;

        if (node != root)
            rows.Add(Describe(node, path, visible));

        foreach ((Control child, string segment) in SegmentedChildren(node))
        {
            string childPath = path.Length == 0 ? segment : $"{path}/{segment}";
            Walk(child, root, childPath, rows, includeHidden);
        }
    }

    /// <summary>
    /// Los hijos <see cref="Control"/> con el segmento de ruta que les corresponde.
    /// </summary>
    /// <remarks>
    /// Los paneles del Monitor se montan en código sin poner <c>Name</c>, así que Godot los bautiza
    /// <c>@Button@287</c>, y ese número es un contador de instancias que <b>cambia entre
    /// arranques</b>. Cuando el nombre es autogenerado se usa el nombre del tipo, desambiguado con un
    /// índice solo si hay hermanos del mismo tipo: eso sí es estable entre arranques.
    /// </remarks>
    private static List<(Control Child, string Segment)> SegmentedChildren(Control parent)
    {
        List<Control> children = new();

        foreach (Node node in parent.GetChildren())
        {
            if (node is Control control)
                children.Add(control);
        }

        System.Collections.Generic.Dictionary<string, int> totals = new();

        foreach (Control child in children)
        {
            string label = Label(child);
            totals[label] = totals.TryGetValue(label, out int seen) ? seen + 1 : 1;
        }

        System.Collections.Generic.Dictionary<string, int> used = new();
        List<(Control, string)> result = new();

        foreach (Control child in children)
        {
            string label = Label(child);

            if (totals[label] == 1)
            {
                result.Add((child, label));
                continue;
            }

            int index = used.TryGetValue(label, out int seen) ? seen : 0;
            used[label] = index + 1;
            result.Add((child, $"{label}[{index}]"));
        }

        return result;
    }

    /// <summary>Nombre explícito si lo hay; el del tipo si Godot lo autogeneró (los autogenerados
    /// empiezan por `@`).</summary>
    private static string Label(Control node)
    {
        string name = node.Name.ToString();
        return name.StartsWith('@') ? node.GetType().Name : name;
    }

    private static Dictionary Describe(Control node, string path, bool visible)
    {
        Rect2 rect = node.GetGlobalRect();

        Dictionary row = new()
        {
            { "path", path },
            { "type", node.GetType().Name },
            { "name", node.Name.ToString() },
            { "visible", visible },
            { "x", Mathf.RoundToInt(rect.Position.X) },
            { "y", Mathf.RoundToInt(rect.Position.Y) },
            { "w", Mathf.RoundToInt(rect.Size.X) },
            { "h", Mathf.RoundToInt(rect.Size.Y) },
        };

        string text = ReadText(node);
        if (text is not null)
            row["text"] = text;

        if (node.TooltipText.Length > 0)
            row["tooltip"] = node.TooltipText;

        if (node is BaseButton button)
        {
            row["disabled"] = button.Disabled;
            row["pressed"] = button.ButtonPressed;
        }

        return row;
    }

    /// <summary>
    /// <see cref="Control"/> no tiene una propiedad `Text` común: la declaran por separado
    /// <c>Button</c>, <c>Label</c>, <c>LineEdit</c>… Se lee por reflexión para que un control nuevo
    /// aparezca descrito sin tener que volver aquí. Es una herramienta de desarrollo: el coste da igual.
    /// </summary>
    private static string ReadText(Control node)
    {
        PropertyInfo property = node.GetType().GetProperty("Text",
            BindingFlags.Public | BindingFlags.Instance);

        if (property is null || property.PropertyType != typeof(string))
            return null;

        string value = property.GetValue(node) as string;
        return string.IsNullOrEmpty(value) ? null : value;
    }
}
