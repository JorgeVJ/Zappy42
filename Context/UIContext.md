# Contexto: interfaz, cámara y audio

> Ámbito: los paneles de dominio y la observación. Paneles: `InventoryPanel`, `MessageLogPanel`,
> `TeamProgressPanel` (con `PlayerEntry`), `SettingsPanel`, `HelpPanel`, `SpeedControlPanel` y
> `TimelineBar`. Además, la cámara (`Camera` y `CameraFollowBehavior`), `MusicPlayer` y
> `ScreenshotService`.
> No cubre los tokens de diseño ni el tema (`DesignSystem`, `Neumorphism`, ver
> [`DesignSystem.md`](DesignSystem.md)), los controles reutilizables (`IconButton`, `ToggleSwitch`,
> `CollapsiblePanel`, `ResizeBehavior`, ver [`Controls.md`](Controls.md)), cómo se conectan los
> paneles con el protocolo (`Connection.SetupPanels`) ni la selección por click
> (`SelectionController`), ambos en [`MonitorNetworkContext.md`](MonitorNetworkContext.md), ni las
> entidades que muestran los paneles (ver [`PlayersContext.md`](PlayersContext.md)).
> **Archivos que cubre**: `Monitor/ui/HelpPanel.cs`, `Monitor/ui/InventoryPanel.cs`,
> `Monitor/ui/MessageLogPanel.cs`, `Monitor/ui/PlayerEntry.cs`, `Monitor/ui/SettingsPanel.cs`,
> `Monitor/ui/SpeedControlPanel.*`, `Monitor/ui/TeamProgressPanel.cs`, `Monitor/ui/TimelineBar.cs`,
> `Monitor/ui/timeline_bar.tscn`, `Monitor/entities/camera/**`, `Monitor/audio/**`,
> `Monitor/entities/shared/ScreenshotService.cs`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §6 solo resume.

## 1. Paneles — qué son

| Panel | Muestra |
|---|---|
| `InventoryPanel` | <> |
| `MessageLogPanel` | <> |
| `TeamProgressPanel` | <> |
| `SettingsPanel` | <> |
| `HelpPanel` | <> |
| `SpeedControlPanel` | <> |
| `TimelineBar` | <> |

## 2. Controles reutilizables y estilo

No se documentan aquí. Los tokens y el tema (`DesignSystem`, `Neumorphism`) están en
[`DesignSystem.md`](DesignSystem.md). Los controles reutilizables (`IconButton`, `ToggleSwitch`,
`CollapsiblePanel`, `ResizeBehavior`), su matriz de estados y el muestrario están en
[`Controls.md`](Controls.md). Un panel de este documento consume esos tokens y controles; no
declara los suyos propios.

## 3. Cámara: `Camera` y `CameraFollowBehavior`

`Camera` expone `OnLeftClick`, al que `Connection` engancha `SelectionController.HandleLeftClick`.
`CameraFollowBehavior` se añade como hijo de la cámara.

<Controles, modos y seguimiento.>

## 4. Cómo añadir un panel nuevo

1. <paso: control en `Monitor/ui/`>
2. <paso: referencia y cableado en `Connection.SetupPanels`, ver [`MonitorNetworkContext.md`](MonitorNetworkContext.md) §1>

## 5. Trampas confirmadas específicas de este flujo

- <trampa>

## 6. Cómo verificarlo

<Arranque `--mock` y qué observar.>
