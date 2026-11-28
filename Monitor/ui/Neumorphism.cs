using Godot;

/// <summary>
/// Estilos compartidos del look "soft-3D" (neumorfismo) del panel de
/// configuración: superficies oscuras mate con sombra proyectada y borde-highlight
/// superior que simulan relieve, sin coste de shader.
/// </summary>
/// <remarks>
/// Helper estático (mismo patrón que ui/IconButton.cs): se aplica desde código en
/// _Ready(), sin recursos .tres ni uids en los .tscn. Colores y medidas salen de
/// ui/DesignSystem.cs (ThemePalette, Radius, Spacing, BorderWidth).
/// </remarks>
public static class Neumorphism
{
    private const int PanelShadowSize = 10;

    /// <summary>
    /// Aplica el fondo neumórfico al contenedor raíz de un panel: esquinas
    /// redondeadas, borde-highlight superior y sombra proyectada abajo-derecha.
    /// Acepta cualquier Control con tema "panel" (PanelContainer o Panel).
    /// </summary>
    public static void StylePanel(Control panel)
    {
        StyleBoxFlat box = new StyleBoxFlat { BgColor = ThemePalette.Surface };
        box.SetCornerRadiusAll(Radius.Md);
        box.SetBorderWidthAll(0);
        box.BorderWidthTop = BorderWidth.Hairline;
        box.BorderColor = ThemePalette.Border;
        box.ShadowColor = ThemePalette.Shadow;
        box.ShadowSize = PanelShadowSize;
        box.ShadowOffset = new Vector2(0f, 4f);
        box.SetContentMarginAll(Spacing.Xs);
        panel.AddThemeStyleboxOverride("panel", box);
    }
}
