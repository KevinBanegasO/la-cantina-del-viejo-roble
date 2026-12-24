# Arte del juego: cómo está hecho y cómo cambiarlo

Desde el rediseño del 2026-12-24 el arte de Unity tiene tres orígenes:

| Dónde | Qué | Cómo se cambia |
|---|---|---|
| `Resources/Art/` (personajes, muebles, botellas) | Ilustraciones recortadas de las hojas | Guardar el PNG con el mismo nombre |
| `Resources/Rig/` | Personajes cortados en piezas (`<id>.png` y `esqueletos.json`) | `herramientas/arte/cortar.py` a partir de los PNG anteriores |
| `Resources/Art/` (fondos, globos, efectos) y `Resources/UI/Art/` | Dibujos hechos por código y retratos | `herramientas/arte/arte.py` |

Los pasos están en [herramientas/arte/LEEME.md](../herramientas/arte/LEEME.md). **Si cambias el PNG de un personaje, vuelve a generar su esqueleto y su retrato**: el juego dibuja el esqueleto, no el PNG.

## Personajes articulados

`CharacterRig` (`Assets/Scripts/Game/CharacterRig.cs`) mueve las piezas girándolas sobre su pivote; no hay clips de animación. El carácter de cada personaje (cadencia, rebote, balanceo, brazos) está en su tabla `Style`. Con **alto contraste** se ven las formas planas y con el **modo tranquilo** no hay balanceo ni partículas.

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
| `barra` | Barra del bar, larga y estrecha, vertical | 80 × 420 | 100 × 840 |
| `chimenea` | Chimenea con fuego, pegada a la pared de arriba | 128 × 98 | 210 × 156 |
| `mesa` | Mesa redonda | 104 × 104 (el tablero queda centrado) | 256 × 256 |
| `silla` | Silla | 38 × 38 | 96 × 96 |
| `taburete` | Taburete de la barra | 42 × 42 | 96 × 96 |
| `basura` | Cubo de basura | 58 × 58 | 128 × 128 |
| `vaso_mezclador` | Vaso mezclador sobre la barra | 52 × 52 | 128 × 128 |
| `gato` | Gato de la casa | 44 × 44 | 96 × 96 |
| `jugador` | El tabernero | 68 × 92 | 220 × 300 |
| `cliente_abuela`, `cliente_lenador`, `cliente_bardo`, `cliente_enano`, `cliente_mercader`, `cliente_bruja`, `cliente_pirata` | Los 7 tipos de cliente | 68 × 92 | 220 × 300 |
| `botella_beer`, `botella_liquor`, `botella_soda`, `botella_lemon`, `botella_ice`, `botella_mint`, `botella_honey` | Las 7 botellas de la estantería (las bloqueadas se oscurecen solas) | 50 × 50 | 128 × 128 |

## Dirección de arte (propuesta, a confirmar)

**Referencia:** `recursos-originales/Gemini_Generated_Image_9ca7db9b58b13576.jpeg` (la taberna) y las placas de madera de la interfaz. Adjunta siempre la imagen de la taberna como referencia al generar cualquier pieza.

- **Vista:** *oblicua 3/4 desde arriba* (como un Zelda clásico): se ve el suelo y la cara frontal de muebles y personajes, inclinación de unos 45°. Todas las piezas con **la misma inclinación**. La taberna de referencia es una vista frontal en perspectiva: sirve para paleta, materiales y ambiente, no para el ángulo.
- **Línea y pintura:** ilustración cálida pintada a mano, contorno marrón oscuro (no negro) de unos 2 px a doble tamaño, sombreado suave, brillo de farol.
- **Paleta:** maderas cálidas (marrón miel), ámbar de faroles y fuego, piedra gris azulada de la chimenea, acentos morado (bruja, bardo), verde roble y azul luna. Evita los colores planos saturados.
- **Luz:** farol arriba a la izquierda; sombra ovalada suave bajo cada pieza y personaje, hacia abajo-derecha.
- **Personajes:** proporción «chibi» (cabeza grande, unas 3 cabezas de alto), de cuerpo entero, de frente y ligeramente desde arriba. Miden solo 55 × 75 px en el juego, así que **la silueta y el color deben bastar** para reconocerlos: sombrero o pelo muy distintivo, sin detalles finos.
- **Fondo de las hojas: magenta liso (#FF00FF), no verde.** La bruja tiene piel verde y la botella de menta es verde, así que el verde se borraría con ellas. Nada de magenta, rosa fuerte ni sombras sobre el fondo.

### Los 7 clientes y el tabernero (de `web/src/js/data/customers.js`)

| Archivo | Cómo debe verse (rasgos que se reconocen a 55 × 75 px) |
|---|---|
| `cliente_abuela` | Abuela de pelo blanco recogido en moño, gafas, vestido rosa-malva, chal |
| `cliente_lenador` | Leñador corpulento, gorra roja, barba castaña completa, camisa de cuadros roja, hacha al cinto |
| `cliente_bardo` | Bardo de pelo largo castaño, sombrero morado con pluma, jubón morado, laúd a la espalda |
| `cliente_enano` | Enano bajo y ancho, casco con cuernos, barba naranja trenzada, armadura marrón |
| `cliente_mercader` | Mercader de traje verde, sombrero de mercader, bigote, bolsa de monedas |
| `cliente_bruja` | Bruja de piel verde clara, sombrero de punta morado oscuro, pelo largo oscuro, capa violeta |
| `cliente_pirata` | Pirata con tricornio, parche en el ojo, bigote, abrigo azul marino, pañuelo |
| `jugador` | Tabernero de la referencia: bigote blanco, pañuelo rojo en la cabeza, delantal de rayas, jarra en la mano |

## Prompts de partida (Gemini u otra herramienta)

Adjunta la imagen de la taberna y pide **una hoja por categoría**, con piezas separadas por espacio vacío:

- **Fondo (`salon_fondo`):** se pide en 3:2 y el juego lo **estira** a 5:3 (1000 × 600 px de juego), así que las posiciones se dan en porcentaje. Franja de pared arriba (0–15 % de la altura; el HUD tapa el primer 7 %), estantería a la izquierda (0–15 % del ancho) con las botellas dibujadas encima en una columna centrada al 7,5 % del ancho, entre el 15,7 % y el 89,7 % de la altura. La barra (21–26 % del ancho) y los muebles van encima: el fondo no los lleva. Suelo más oscuro y apagado que el mobiliario, para que éste destaque. Ver el prompt en la conversación de la fase 8.
- **Mobiliario (una hoja):** «Hoja de sprites de una taberna fantástica en vista oblicua 3/4 desde arriba, mismo estilo que la imagen adjunta: barra de madera larga y vertical con puntal de latón, mesa redonda de madera, silla de madera, taburete, cubo de basura de madera con aros metálicos, vaso mezclador de cristal, chimenea de piedra con fuego (y cojín con gato naranja dormido, como pieza aparte). Fondo magenta liso #FF00FF, piezas bien separadas, sin sombras sobre el fondo.»
- **Clientes (una hoja):** «Ocho personajes de cuerpo entero para un juego de gestión, vista oblicua 3/4 desde arriba, proporción chibi, mismo tamaño y mismo estilo que la imagen adjunta, de frente: [pegar aquí las 8 filas de la tabla anterior]. Fondo magenta liso #FF00FF, separados entre sí.»
- **Botellas (una hoja):** «Siete botellas pequeñas con silueta distinta y color muy diferente, en vista frontal ligeramente desde arriba: cerveza (ámbar con espuma), licor (marrón oscuro), soda (azul claro), limón (amarillo), hielo (celeste con escarcha), menta (verde), miel (tarro dorado). Fondo magenta liso #FF00FF.»

**Recorte automático (menú *Cantina > Arte* en Unity):** elige la hoja y la herramienta quita el fondo de color liso, separa cada pieza y la guarda en `Resources/Art/` con su nombre. Asigna las piezas en **orden de lectura** (filas de arriba abajo, cada fila de izquierda a derecha), así que pide la hoja con las piezas en filas y en este orden: clientes y tabernero = abuela, leñador, bardo, enano, mercader, bruja, pirata, tabernero; mobiliario = barra, mesa, silla, taburete, basura, vaso mezclador, chimenea, gato; botellas = cerveza, licor, soda, limón, hielo, menta, miel. Si cuenta un número de piezas distinto al esperado, avisa en la consola. «Importar fondo del salon» guarda el fondo como `salon_fondo.png`.

### Orientaciones al caminar

Los esqueletos necesitan las tres vistas (frente, espalda y lado). Para un personaje nuevo, añade dos hojas más con los mismos 8 personajes, el mismo estilo y el mismo orden que la hoja de frente (guárdalas como `<nombre>_espalda.png` y `<nombre>_lado.png`; el menú *Cantina > Arte* las recorta con esos nombres):

- **De espalda** (camina hacia arriba): «Los mismos ocho personajes de la hoja adjunta, mismo tamaño y estilo, vistos DE ESPALDA desde arriba en vista oblicua 3/4, en el mismo orden y posiciones. Fondo magenta liso #FF00FF.»
- **De lado** (camina hacia los lados): «Los mismos ocho personajes de la hoja adjunta, mismo tamaño y estilo, de PERFIL mirando a la DERECHA en vista oblicua 3/4 desde arriba, en el mismo orden y posiciones. Fondo magenta liso #FF00FF.» El juego voltea el sprite solo cuando camina a la izquierda.

Adjunta la hoja de frente como referencia.

**Sillas:** igual que los personajes, la silla mira hacia la mesa: las de arriba usan `silla` (de frente), las de abajo `silla_espalda` (vista de espalda) y las de los lados `silla_lado` (de perfil MIRANDO A LA DERECHA; la de la derecha de la mesa se voltea sola). Se generan en una hoja de 2 piezas, en este orden: espalda y perfil (menú *Cantina > Arte > Recortar hoja de sillas*).

**Consejos:** si los personajes salen de tamaños distintos, genera cada uno por separado con la misma indicación de altura. Guarda las hojas originales en `recursos-originales/` y los recortes en `Resources/Art/`.

## Letras

Bangers (títulos, botones y números) e Inter SemiBold (lectura), en `Resources/Fonts/` con su licencia SIL OFL 1.1.
