# Contexto: sistema de diseño y controles compartidos

> Ámbito: los tokens de diseño (espaciado, tipografía, radio, grosor de borde, tamaño de icono, altura
> de fila, tamaño de control, tamaño de tarjeta, opacidad) y el tema del Monitor.
> Sigue el contrato de la skill global `ui-standar` — ver `~/.claude/skills/ui-standar/references/
> ui-contract.md` §2 y `token-vocabulary.md` para el vocabulario canónico. Este documento declara los
> *valores* concretos de este proyecto; los *nombres* de escala son los del vocabulario canónico.
> No cubre los controles que consumen estos tokens ni su matriz de estados (ver
> [`Controls.md`](Controls.md)) ni los paneles de dominio (ver [`UIContext.md`](UIContext.md)).
> **Archivos que cubre**: [`Monitor/ui/DesignSystem.cs`](../Monitor/ui/DesignSystem.cs),
> [`Monitor/ui/Neumorphism.cs`](../Monitor/ui/Neumorphism.cs).
> Verificado contra el código el 2026-09-14. Si el código y este documento discrepan, manda el código —
> actualízalo en el mismo cambio que toque el fichero de tokens.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. Resumen de una frase

Todo valor de diseño del Monitor sale de las clases estáticas de `ui/DesignSystem.cs`. Quedan literales
sin token (espaciado fuera de rejilla, grises de fondo de `IconButton`, paletas de dominio de nivel y de
log, medidas de `ResizeBehavior`, anchos mínimos de los `.tscn`) a la espera de una decisión de valor.

## 2. Los tokens

Valores derivados de lo que el proyecto ya usaba de facto (columna *Origen*). Solo se declaran pasos con
un consumidor real (regla de higiene 2).

| Escala canónica | Nombre en este proyecto | Pasos y valores | Origen (valor de facto previo al contrato) |
|---|---|---|---|
| `Spacing` | `Spacing` | `Xs 4`, `Sm 8`, `Md 12` | margen de contenido del panel neumórfico y separación de HelpPanel (4); márgenes, bandeja y separaciones de los `.tscn` (8); filas de Settings/Help (12) |
| `FontSize` | `FontSize` | `Body 16`, `Display 48` | tamaño por defecto del tema de Godot; overlay de ganador en TeamProgressPanel |
| `Radius` | `Radius` | `Sm 6`, `Md 14` | `IconButton.CornerRadius`; `Neumorphism.PanelRadius` |
| `BorderWidth` | `BorderWidth` | `Hairline 1` | borde-highlight superior del panel neumórfico |
| `IconSize` | `IconSize` | `Md 20` | icono del botón de 36 con padding de la rejilla (SVG fuente 24×24) |
| `RowHeight` | `RowHeight` | `Md 36` | botón de icono y altura de la barra de timeline. `Sm`/`Lg` (texto plano) pendientes de decidir |
| `ControlSize` | `ControlSize` | `Md = IconSize.Md + 2·Spacing.Sm = 36` | `IconButton.Size` |
| `CardSize` | `CardSize` | `MdWidth 160` (máx.), `MdMinHeight 240` (mín.) | InventoryPanel (147×236) redondeado a la rejilla |
| `Opacity` | `Opacity` | `Faint 0.10`, `Disabled 0.35`, `Scrim 0.72` | `Neumorphism.Highlight`; `IconButton.IconDisabled`; velo del overlay de ganador |
| `TapMin` | `TapMin.Value` | `44` | valor por defecto del ecosistema (sin candidato de facto) |
| `Duration` / `Easing` | `Duration` | `Fast 0.125` s; sin `Easing` (interpolación lineal) | `1 / ToggleSwitch.AnimSpeed` |
| Color semántico | `ThemePalette` | `Surface`, `Surface2`, `Border`, `Text`, `TextMuted`, `Accent` (teal), `Success #44ff88`, `Warning #ffee00`, `Danger #ff4444`, `Info #4499ff` | Neumorphism (Surface/TrackOff/Highlight/TrackOn); HelpPanel (TextMuted); MessageLogPanel (Success/Warning/Danger/Info) |

**Extensiones declaradas de la paleta**: `Shadow` (sombra proyectada del panel y la perilla) y `Knob`
(perilla del interruptor), propias del look neumórfico. No hay `Bg` (el fondo es el mundo 3D) ni
`AccentHover`/`TextOnAccent` (sin consumidor).

**Si el valor que hace falta no existe todavía en una escala, se añade aquí** — nunca como constante
local en el control que lo necesita.

## 3. El tema

Un único tema oscuro, sin `ThemeManager` ni persistencia de preferencia: los colores se aplican una vez
desde código en `_Ready()` (`Neumorphism.StylePanel`, `IconButton.Style`). La regla de higiene 3 (un
token nuevo en todos los temas) no aplica mientras solo exista un tema.

## 4. Excepciones de geometría vectorial (§4 del contrato)

- **`ToggleSwitch`** ([`ui/ToggleSwitch.cs`](../Monitor/ui/ToggleSwitch.cs)) — cápsula de 52×28 dibujada a mano
  en `_Draw`; el radio de la pista es `alto / 2` y la perilla se deriva del mismo radio. El tamaño en los
  dos ejes es matemática de dibujo, no un tamaño de contenido.

## 5. Trampas confirmadas específicas de este proyecto

- **Fila de jugador de `TeamProgressPanel` con `Flat = true`** — trampa #10 de `stack-godot.md`: las
  styleboxes de hover/pressed nunca se pintan; hoy solo reacciona el color de fuente.
- **Bandeja de botones colapsados de `CollapsiblePanel`** — se añade con `CallDeferred(AddChild)` porque
  `Setup()` corre en `_Ready` con el padre ocupado montando hijos; un `AddChild` directo falla en
  silencio y los botones minimizados no aparecen.

## 6. Cómo verificarlo

```bash
dotnet build zappy.csproj --nologo
"<ruta a Godot>" --headless --path . --fixed-fps 60 --quit-after 120   # sin SCRIPT ERROR
```

Estado visual: captura con F12 (`entities/shared/ScreenshotService.cs`). No hay MCP de automatización
ni journey de capturas local todavía, así que hover/pressed y el ancho reducido se comprueban a mano.
