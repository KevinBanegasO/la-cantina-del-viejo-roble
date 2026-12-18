# Arte del salón: qué falta y cómo añadirlo

Hoy el salón, el jugador y los clientes se dibujan con **formas grises** (la web los pintaba con primitivas de canvas, así que no hay arte original de esas piezas).
El único arte que existe es el de la interfaz (`web/assets/ui/`), ya usado en Unity (`Assets/Resources/UI/Art/`).

## Cómo funciona

1. Guarda un PNG con **fondo transparente** en `CantinaRoble/Assets/Resources/Art/` con **el nombre exacto** de la tabla.
2. Vuelve a la ventana de Unity (se importa solo). Si el PNG se importa como «Texture», no hace falta tocar nada; también vale como «Sprite».
3. Dale a Play: la pieza usa el sprite. Si el archivo no existe, sigue la forma gris. Se puede ir pieza a pieza.
4. El sprite se **ajusta para caber** en la caja de la pieza (sin deformarse), centrado. Con **alto contraste** el juego vuelve a las formas planas a propósito.

Escala: 1 unidad de Unity = 100 px del juego; el salón mide 1000 × 600 px de juego (10 × 6 unidades). Pide el arte al **doble** de tamaño (la columna «px sugeridos»).

## Piezas

| Archivo (sin `.png`) | Qué es | Caja en el juego | px sugeridos |
|---|---|---|---|
| `salon_fondo` | Suelo, paredes y estantería izquierda (hasta x = 148). **Sin** barra, chimenea, mesas ni personajes | 1000 × 600 (se rellena entera) | 2000 × 1200 |
| `barra` | Barra del bar, larga y estrecha, vertical | 50 × 420 | 100 × 840 |
| `chimenea` | Chimenea con fuego, pegada a la pared de arriba | 105 × 78 | 210 × 156 |
| `mesa` | Mesa redonda | 88 × 88 | 256 × 256 |
| `silla` | Silla | 24 × 24 | 96 × 96 |
| `taburete` | Taburete de la barra | 30 × 30 | 96 × 96 |
| `basura` | Cubo de basura | 44 × 44 | 128 × 128 |
| `vaso_mezclador` | Vaso mezclador sobre la barra | 40 × 40 | 128 × 128 |
| `gato` | Gato de la casa | 26 × 26 | 96 × 96 |
| `jugador` | El tabernero | 55 × 75 | 220 × 300 |
| `cliente_abuela`, `cliente_lenador`, `cliente_bardo`, `cliente_enano`, `cliente_mercader`, `cliente_bruja`, `cliente_pirata` | Los 7 tipos de cliente | 55 × 75 | 220 × 300 |
| `botella_beer`, `botella_liquor`, `botella_soda`, `botella_lemon`, `botella_ice`, `botella_mint`, `botella_honey` | Las 7 botellas de la estantería (las bloqueadas se oscurecen solas) | 30 × 30 | 128 × 128 |

Sugerencias de estilo: ilustración cálida a mano, línea oscura, madera y latón como en `recursos-originales/Gemini_Generated_Image_9ca7db9b58b13576.jpeg` (la taberna) y en las placas de la interfaz. Vista **desde arriba, ligeramente inclinada**, igual para todas las piezas, para que encajen.

## Prompts de partida (para Gemini u otra herramienta)

Pide cada hoja sobre **fondo verde liso** (como hiciste con la interfaz) y recorta el verde después.

- **Fondo:** «Suelo de tabernas de madera vista desde arriba con pared de madera arriba y una estantería a la izquierda con huecos para botellas, ilustración cálida pintada a mano, línea oscura, sin muebles ni personajes, relación 5:3».
- **Mobiliario (una hoja):** «Hoja de sprites de una taberna fantástica vista desde arriba inclinada: barra larga vertical, mesa redonda, silla, taburete, cubo de basura, vaso mezclador, chimenea con fuego, mismo estilo que la imagen de referencia, fondo verde liso, separados entre sí».
- **Clientes (una hoja):** «Siete personajes de cuerpo entero para un juego de gestión visto desde arriba inclinada: abuela, leñador, bardo, enano, mercader, bruja, pirata; mismo tamaño y estilo, fondo verde liso».
- **Botellas:** «Siete botellas pequeñas: cerveza, licor, soda, limón, hielo, menta, miel; fondo verde liso».

## Pendiente de la fase 8

- Animaciones (caminar, sentarse, pelea) y partículas: se añaden cuando haya sprites; hoy solo existe el cambio de estado.
- Iconos reales en lugar de emojis (la fuente de Unity no dibuja emojis; la interfaz ya usa letras y barras).
