# Zappy42 — Roadmap

> Generado: 2026-09-14 · <changelog de cierres, append-only: "· `ID` cerrada: YYYY-MM-DD">
> Este documento es el plan de trabajo del proyecto: solo lista lo que **falta**. Lo ya implementado
> no se documenta aquí: el estado actual del código está en `ARCHITECTURE.md` y `Context/`, y el
> historial en `git log`.
> Convención de IDs: `SRV-xx` (servidor) · `CLI-xx` (cliente IA) · `CORE-xx` (librería común) ·
> `GFX-xx` (Monitor Godot/C#) · `DEVX-xx` (build y tooling) · `DOC-xx` (documentación).
> Prioridad: 🔴 Alta · 🟡 Media · 🟢 Baja. Esfuerzo: S (≤0.5d) · M (1–2d) · L (3–5d) · XL (>1 semana).

## Ya implementado (no repetir)

| ID | Qué es | Dónde vive el detalle |
|---|---|---|
| <ID> | <> | <puntero a `Context/X.md` §N, `ARCHITECTURE.md` §N o `git log`> |

## PARTE A — Documentación

### DOC-01 · Completar los `Context/*.md` y fijar su fecha de verificación — 🔴 Alta · L

**Contexto.** Los nueve documentos de [`Context/`](Context/) salieron de `/doc-structure init` con
la cabecera completa (ámbito, no-ámbito y archivos que cubre, deducidos del código) y el cuerpo
marcado con `<>`. El sello `Verificado contra el código el <YYYY-MM-DD>` se dejó sin fecha a
propósito: nadie ha verificado todavía el contenido.

**Objetivo.** Rellenar cada `<>` leyendo el código del flujo y poner la fecha real en el sello.

**Archivos.** `Context/*.md` (un plan por documento; no se pisan entre sí).

**Criterio de aceptación.** No queda ningún `<>` en `Context/`, y `/doc-structure audit` no marca
ningún sello 🟡.

**Gotchas.** Cuando haya dudas, manda el código. No describir comportamiento sin haberlo leído.

## PARTE B — Servidor

### SRV-01 · Implementar `TeamManager` — <prioridad · esfuerzo por confirmar>

**Contexto.** `Server/TeamManager.cpp` tiene 0 líneas, aunque `TeamManager` está en
`SRC-SERVER-NO-MAIN` del `Makefile` y declarado en `Server/TeamManager.h` (`Team`, `TeamManager`).

**Objetivo.** <>

**Archivos.** `Server/TeamManager.h`, `Server/TeamManager.cpp`, <>

**Criterio de aceptación.** <>

**Gotchas.** Ver [`Context/ServerGameContext.md`](Context/ServerGameContext.md) §4.

## PARTE C — Cliente IA

### CLI-01 · Decidir qué hacer con `Client/actions.cpp` — <prioridad · esfuerzo por confirmar>

**Contexto.** `Client/actions.cpp` está vacío y no aparece en `SRC-CLIENT` del `Makefile`.

**Objetivo.** Implementarlo o eliminarlo, de forma coherente en el `Makefile` y en `Client/Client.vcxproj`.

**Archivos.** `Client/actions.cpp`, `Client/Client.vcxproj`, `Client/Client.vcxproj.filters`

**Criterio de aceptación.** El archivo tiene contenido y se compila en los dos sistemas, o ya no existe en ninguno.

**Gotchas.** Ver [`CLAUDE.md`](CLAUDE.md), convención 2.

## PARTE D — Build y tooling

### DEVX-01 · Sacar del índice de git los artefactos que no son fuente — 🟢 Baja · S

**Contexto.** Hay en el índice copias de seguridad (`Monitor/zappy.csproj.old`, `.old.1`–`.old.3`;
`.old.4` y `UpgradeLog.htm` están sin seguimiento) y salidas de exportación (`Monitor/gfx.exe`,
`Monitor/gfx.pck`, `Monitor/data_zappy_windows_x86_64/`).

**Objetivo.** Decidir qué sigue versionado y añadir el resto a `.gitignore`.

**Archivos.** `.gitignore`, `Monitor/.gitignore`

**Criterio de aceptación.** `git status` queda limpio tras abrir la solución en Visual Studio y tras exportar.

**Gotchas.** El README documenta que exportar sobrescribe los `gfx.exe`/`gfx.pck` versionados. Si
dejan de versionarse, hay que actualizar esa sección.

### DEVX-02 · Compilar `Tests/Validators/client.cpp` o eliminarlo — 🟢 Baja · S

**Contexto.** `make test_validators` solo compila `Tests/Validators/server`; ningún target usa
`Tests/Validators/client.cpp`.

**Objetivo.** Añadirle un target o eliminarlo.

**Archivos.** `Makefile`, `Tests/Validators/client.cpp`, `Tests/Validators/test.sh`

**Criterio de aceptación.** Todo archivo de `Tests/` lo compila algún target.

**Gotchas.** Ver [`Context/ArgsContext.md`](Context/ArgsContext.md) §5.

## PARTE E — <categoría>

### <ID> · <título imperativo> — <prioridad> · <esfuerzo>

**Contexto.** <> **Objetivo.** <> **Archivos.** <> **Criterio de aceptación.** <> **Gotchas.** <>

---

## Apéndice — Orden de ejecución recomendado

1. `DOC-01` antes que el resto: sin los `Context/` completos, los planes no tienen a qué remitir.
