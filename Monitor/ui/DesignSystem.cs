using Godot;

/// <summary>
/// Tokens de diseño compartidos del monitor: espaciado, tipografía, radio, borde,
/// icono, altura de fila, tamaño de control/tarjeta, opacidad, duración y paleta.
/// </summary>
/// <remarks>
/// Fuente única de verdad del contrato de UI (skill global ui-standar). Los valores
/// y su origen se declaran en Context/DesignSystem.md. Si falta un valor, se añade
/// aquí, nunca como constante privada en el control.
/// </remarks>
public static class Spacing
{
    public const int Xs = 4;
    public const int Sm = 8;
    public const int Md = 12;
}

public static class FontSize
{
    /// <summary>Tamaño por defecto del tema de Godot.</summary>
    public const int Body = 16;
    public const int Display = 48;
}

public static class Radius
{
    public const int Sm = 6;
    public const int Md = 14;
}

public static class BorderWidth
{
    public const int Hairline = 1;
}

public static class IconSize
{
    public const int Md = 20;
}

/// <summary>Altura única de todo control interactivo de fila (botón, campo, desplegable, fila de lista).</summary>
public static class RowHeight
{
    public const int Md = 36;
}

/// <summary>Lado del botón de icono cuadrado: icono más su padding.</summary>
public static class ControlSize
{
    public const int Md = IconSize.Md + Spacing.Sm * 2;
}

/// <summary>Ancho máximo y alto mínimo de tarjeta; nunca un tamaño fijo en los dos ejes.</summary>
public static class CardSize
{
    public const int MdWidth = 160;
    public const int MdMinHeight = 240;
}

public static class Opacity
{
    public const float Faint = 0.10f;
    public const float Disabled = 0.35f;
    public const float Scrim = 0.72f;
}

/// <summary>Mínimo de área clicable.</summary>
public static class TapMin
{
    public const int Value = 44;
}

/// <summary>Duraciones de animación en segundos (interpolación lineal).</summary>
public static class Duration
{
    public const float Fast = 0.125f;
}

/// <summary>Paleta semántica del tema oscuro único (look soft-3D).</summary>
public static class ThemePalette
{
    public static readonly Color Surface = new Color(0.13f, 0.14f, 0.17f, 0.97f);
    public static readonly Color Surface2 = new Color(0.09f, 0.10f, 0.12f, 1f);
    public static readonly Color Border = new Color(1f, 1f, 1f, Opacity.Faint);
    public static readonly Color Text = Colors.White;
    public static readonly Color TextMuted = new Color(0.75f, 0.78f, 0.82f, 1f);
    public static readonly Color Accent = new Color(0.24f, 0.58f, 0.52f, 1f);
    public static readonly Color Success = Color.FromHtml("#44ff88");
    public static readonly Color Warning = Color.FromHtml("#ffee00");
    public static readonly Color Danger = Color.FromHtml("#ff4444");
    public static readonly Color Info = Color.FromHtml("#4499ff");

    // Extensiones del look neumórfico (ver Context/DesignSystem.md §2).
    public static readonly Color Shadow = new Color(0f, 0f, 0f, 0.55f);
    public static readonly Color Knob = new Color(0.85f, 0.87f, 0.90f, 1f);
}
