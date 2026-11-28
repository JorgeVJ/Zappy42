# Checklist de construcción del muestrario

Copiar junto a `Context/Controls.md` cuando `ui-standar init` deja el muestrario especificado pero no
construido. Marcar al construir cada bloque — ver `gallery-contract.md` para el detalle de cada uno.

- [ ] Tira de tokens: escala de espaciado con nombre + valor visibles
- [ ] Tira de tokens: escala tipográfica renderizando texto real
- [ ] Tira de tokens: paleta semántica con el nombre de cada color
- [ ] Regla de alturas de fila: campo + botón de texto + fila de lista, los tres a **una sola altura** (`RowHeight.Md`)
- [ ] Regla de alturas de fila: texto plano (no interactivo) en sus tres pasos `Sm`/`Md`/`Lg`, aparte de la fila de controles interactivos
- [ ] Cada control agnóstico, todos sus tamaños, en la misma pantalla
- [ ] Cada control agnóstico, todos sus estados obligatorios (según su fila en `control-spec.md`)
- [ ] Tarjetas en cada tamaño declarado, con contenido de longitud variable
- [ ] Estados de contenido: vacío / cargando / error, donde aplique
- [ ] Alcanzable de forma determinista desde el journey de captura local
- [ ] Capturado en ambos temas (si el proyecto tiene más de uno)
- [ ] Capturado a ancho reducido, además del ancho normal
- [ ] Slugs de captura congelados y registrados en `Context/Controls.md`
