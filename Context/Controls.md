# Contexto: especificación de controles y muestrario

> Ámbito: la matriz de estados por familia de control y el muestrario del Monitor.
> Sigue el contrato de la skill global `ui-standar` — ver `~/.claude/skills/ui-standar/references/
> control-spec.md` y `gallery-contract.md`. Este documento declara qué controles agnósticos tiene el
> proyecto y en qué estado está su cobertura de la matriz; no repite la matriz genérica.
> No cubre los tokens ni el tema que consumen estos controles (ver [`DesignSystem.md`](DesignSystem.md))
> ni los paneles de dominio que los usan (ver [`UIContext.md`](UIContext.md)).
> **Archivos que cubre**: [`Monitor/ui/IconButton.cs`](../Monitor/ui/IconButton.cs),
> [`Monitor/ui/ToggleSwitch.cs`](../Monitor/ui/ToggleSwitch.cs),
> [`Monitor/ui/CollapsiblePanel.cs`](../Monitor/ui/CollapsiblePanel.cs),
> [`Monitor/ui/ResizeBehavior.cs`](../Monitor/ui/ResizeBehavior.cs) (hoy la carpeta de UI es plana:
> controles agnósticos y de dominio conviven en la misma carpeta).
> Verificado contra el código el 2026-09-14. Si el código y este documento discrepan, manda el código —
> actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. Inventario de controles agnósticos

| Control | Tamaños | rest | hover | pressed | selected/checked | disabled | focus | Nota de Design |
|---|---|---|---|---|---|---|---|---|
| [`IconButton`](../Monitor/ui/IconButton.cs) (botón de icono) | `Md` (36) | ✔ | ✔ | ✔ | n/a | ✔ | ✖ | n/a |
| [`ToggleSwitch`](../Monitor/ui/ToggleSwitch.cs) (toggle) | único (52×28) | ✔ | ✖ | ✖ | ✔ | ✖ | ✖ | n/a |

Hallazgos pendientes de la matriz:

- `ToggleSwitch`: **hover ✖** y **disabled ✖** son obligatorios para la familia toggle; pressed ✖ también.
- `IconButton` y `ToggleSwitch`: **focus ✖** — `IconButton` usa `FocusMode.None` a propósito. No hay foco
  por teclado definido en el proyecto: *sección abierta, pendiente de decisión*.

## 2. Divergencias documentadas respecto a la matriz genérica

- [`CollapsiblePanel`](../Monitor/ui/CollapsiblePanel.cs) — contenedor compuesto (cabecera + contenido + bandeja
  de botones minimizados), no una familia de la matriz. Sus controles interactivos son `IconButton`.
  El `Rect2` de `Setup()` es un tamaño **inicial** (§4 lo permite: el panel es redimensionable).
  `Toggle()` es el único conmutador público e `IsExpanded` informa del estado (lo consulta el puente
  de automatización, ver [`Automation.md`](Automation.md)).
- [`ResizeBehavior`](../Monitor/ui/ResizeBehavior.cs) — comportamiento adjunto, no control. Su asa es un
  `ColorRect` de 14×14 sin estado hover (solo cambia el cursor); mínimos `150×80` como literales.
- [`Neumorphism`](../Monitor/ui/Neumorphism.cs) — helper de estilo, sin fila en la matriz (su dueño es
  [`DesignSystem.md`](DesignSystem.md)).

## 3. El muestrario

- **Ubicación**: `ui/gallery/GalleryView.cs` (propuesta).
- **Cómo se alcanza**: por decidir (atajo de desarrollo o flag de arranque).
- **Estado**: especificado, pendiente de construir — ver [`gallery-checklist.md`](gallery-checklist.md).
- **Slugs de captura**: ninguno todavía.

## 4. Reglas de consistencia propias de este proyecto

Ninguna todavía. Pendiente: los niveles de botón de texto no están definidos (el botón "Modo bajo
consumo" de `SettingsPanel` y los `HSlider` usan el tema por defecto de Godot).
