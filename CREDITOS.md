# Créditos

**La Cantina del Viejo Roble** — diseño, dirección y pruebas: Kevin Banegas.

## Arte
- Fondo del salón, mobiliario, botellas, tabernero, clientes y elementos de la interfaz (letrero, botones, fichas): imágenes generadas con ChatGPT a partir de las indicaciones del autor ([docs/ARTE.md](docs/ARTE.md)) y recortadas con una herramienta propia del editor (`SpriteSheetSlicer`).
- Personajes articulados: piezas recortadas de esas mismas imágenes con `herramientas/arte/cortar.py` y animadas por código.
- Fondos, globos de pedido, efectos y piezas de la interfaz del rediseño: dibujados por código (`herramientas/arte/arte.py`). Iconos de las mezclas: dibujados por código dentro del juego.
- Letras: Bangers (Vernon Adams) e Inter (The Inter Project Authors), con licencia SIL Open Font License 1.1.

## Audio
- Efectos, música de laúd y ambiente: sintetizados por código (`SoundSynth`); no hay archivos de audio de terceros.

## Programación y herramientas
- Motor: Unity 6 (URP 2D, UI Toolkit, Input System).
- Versión web de referencia: JavaScript sin dependencias.
- Desarrollado con la ayuda de Claude Code (asistente de programación de Anthropic): escribió y revisó código y documentación bajo la dirección del autor, que probó y aprobó cada cambio.
- Alojamiento: GitHub y GitHub Pages.
