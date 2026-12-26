# Estado del proyecto — La Cantina del Viejo Roble

> **Archivo vivo.** Cualquier persona o agente que empiece a trabajar aquí debe leerlo primero y actualizarlo al terminar.
> Reglas de trabajo y convenciones: [AGENTS.md](AGENTS.md).

**Última actualización:** 2026-12-26 (v0.3.0 preparada, sin publicar) · **Fase activa:** 10 (en curso) · 8 y 9 hechas · **Fase 1:** casi cerrada

Leyenda: ✅ hecho y verificado · 🟨 en curso · ⬜ pendiente · ⚠️ hecho pero sin verificar

## Resumen por fases

| Fase | Nombre | Estado |
|---|---|---|
| 0 | Prototipo web jugable | ✅ |
| 1 | Repositorio y base de trabajo | 🟨 |
| 2 | Porte: datos y reglas en C# | ✅ |
| 3 | Prototipo en grises (un pedido de principio a fin) | ✅ |
| 4 | Núcleo del juego (clientes, paciencia, peleas, reputación) | ✅ |
| 5 | Progresión (6 noches, mejoras, modo infinito, guardado) | ✅ |
| 6 | Interfaz y menús | ✅ |
| 7 | Accesibilidad e idiomas (ES/EN) | ✅ |
| 8 | Arte y animación | ✅ |
| 9 | Audio | ✅ |
| 10 | Pulido, builds y publicación | 🟨 |

## Ahora mismo

- **Web publicada:** https://kevinbanegaso.github.io/la-cantina-del-viejo-roble/ (repo https://github.com/KevinBanegasO/la-cantina-del-viejo-roble). Se republica sola al hacer push de cambios en `web/`.
- **Versión publicada:** v0.2.0 para Windows en GitHub Releases.
- **v0.3.0 preparada, falta publicarla:** zip y notas en `CantinaRoble/Builds/release/` (`LaCantinaDelViejoRoble-v0.3.0-Windows.zip` y `NOTAS-v0.3.0.md`, fuera de git). Lleva el rediseño, la cuota que se descuenta y las correcciones del 2026-12-24. La sube el usuario en la web de Releases con la etiqueta `v0.3.0` sobre `main`. Ojo: `CantinaRoble/Builds/Windows/` sigue teniendo la build antigua del 2026-12-17; no la empaquetes sin construir antes.
- **Siguiente paso concreto (fase 10), en este orden:**
  1. Publicar la v0.3.0 (ver arriba) y abrir el zip descargado.
  2. Jugar las noches 1 a 6 con la lista de [docs/PRUEBAS.md](docs/PRUEBAS.md); lo menos probado es el taller (T), el mercado (M) y sus compras.
  3. Ajustar precios y cuotas con las líneas `[Balance]` de esas partidas.
- **Textos que ya no encajan en Unity:** los consejos de las noches 1 a 6 vienen de la web y anuncian ingredientes, recetas o ayudas que ahora se compran o se activan en Ajustes.
- **Cambios de Unity sin confirmar en git:** 4 archivos de ajustes que reescribió el editor (`UniversalRP.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings.asset`, `UnityConnectSettings.asset`). El usuario debe decidir si se confirman o se descartan.
- **Flujo actual:** menú → intro → noche → tienda → noche siguiente, sin final; al perder se vuelve a la noche 1 con las mejoras conservadas. Hay pausa, recetario, taller, mercado y ajustes. La escena `Salon` se recarga entre pantallas; el estado vive en `GameSession`; el progreso y los ajustes en `progress.json` y `settings.json` (`Application.persistentDataPath`).
- **Rediseño visual (2026-12-24, pedido del usuario):** personajes articulados que caminan, respiran, parpadean y gesticulan; salón, pedidos, barra superior, ventanas y menú nuevos. Comprobado con pruebas, capturas en Play y build; el usuario lo jugó en su editor («está excelente»). Detalle en la fase 10 y en [docs/ARTE.md](docs/ARTE.md).
- **La cuota se descuenta (2026-12-24, pedido del usuario):** el jugador solo gasta lo que gana por encima de la cuota. Probado por el agente; el usuario dio el visto bueno para subirlo y publicarlo (2026-12-26). Falta saber si la dificultad convence al jugar las 6 noches.
- **Arte que ya no usa el juego** (sin borrar, a decidir por el usuario): `Resources/UI/Art/fondo_menu.jpg`, `ficha1–6.png` y `bloqueada1–6.png`. Los `_lado` y `_espalda` de `Resources/Art/` sí hacen falta: de ahí salen los esqueletos.
- **Pendiente de fase 1:** conectar el MCP de Unity (opcional: se puede compilar y probar sin él, ver AGENTS.md) y jugar la web publicada en el navegador.
- **Regla:** commit y push al cerrar cada fase (permiso permanente del usuario); a mitad de fase, solo si lo pide.

## Fases en detalle

Cada fase se da por **hecha** solo cuando cumple su criterio de cierre y se verificó (prueba, compilación o captura). Anota cómo se verificó en el Registro.

### Fase 0 — Prototipo web jugable ✅
Juego completo en `web/`: 6 noches, 7 ingredientes, 13 recetas, 7 tipos de cliente, 6 mejoras, modo infinito, accesibilidad, español e inglés.
- [x] Juego jugable y probado en navegador
- [x] Código modular (CSS, JS por temas, datos separados) — comprobado idéntico al HTML original
- [x] Sistema de idiomas (`t()`, diccionarios es/en, `npm run check-i18n`)
- [x] Datos exportables a JSON (`npm run export-data`)

### Fase 1 — Repositorio y base de trabajo 🟨
**Cierre:** el repo está en GitHub, la versión web se puede jugar desde un enlace y cualquier agente puede orientarse con Estado.md + AGENTS.md.
- [x] Monorepo local con historial (`web/`, `CantinaRoble/`, `recursos-originales/`)
- [x] `.gitignore` de Unity y Node, `.gitattributes`
- [x] Estado.md, AGENTS.md, CLAUDE.md, README
- [x] Proyecto Unity creado (6000.6.4f1, URP 2D, paquete AI Assistant)
- [x] Repo en GitHub (público) y primer `push`
- [x] GitHub Pages activo: el flujo `pages.yml` terminó en verde y el sitio sirve index, CSS, JS e imágenes (HTTP 200). ⚠️ Falta comprobar jugando en el navegador
- [x] Configurar autor real de git (los commits ya salen con el nombre del usuario; comprobado con `git log` el 2026-12-24)
- [x] Elegir licencia: todos los derechos reservados (`LICENSE`, 2026-12-18)
- [ ] Conectar el MCP de Unity. Configurado el 2026-12-24 en `D:\WORK\Unity\.mcp.json` (sesiones abiertas en la carpeta general) y en `CantinaRoble/.mcp.json`; los dos archivos son locales, fuera de git. Falta abrir una sesión nueva con Unity abierto y aceptar la **Pending Connection**

### Fase 2 — Porte: datos y reglas en C# ✅
**Cierre:** los datos de la web cargan en Unity y las reglas dan los mismos resultados. *Verificado: compila sin errores y 22 pruebas EditMode en verde (2026-12-17).*
- [x] `web/export/*.json` → `Assets/Resources/Data/` (`npm run sync-unity`)
- [x] Modelos C#, `GameDatabase`, `CanvasSpace` (`Assets/Scripts/Data/`)
- [x] `GameRules`: noches e infinito, estrellas, pago, identificar bebida, ingredientes permitidos, pool de pedidos
- [x] Pruebas EditMode de datos y reglas

### Fase 3 — Prototipo en grises ✅
**Cierre:** en Play Mode se puede servir un pedido de principio a fin (cliente llega → pide → se prepara → se sirve → paga), con formas simples sin arte. *Verificado: compila sin errores y el usuario probó el bucle en Play Mode (2026-12-17). Menú `Cantina > Crear escena Salon` genera `Assets/Scenes/Salon.unity`.*
- [x] Escena `Salon` con cámara ortográfica fija (salón 10×6 unidades; ver `CanvasSpace`)
- [x] Barra, 3 taburetes, 4 mesas con sillas, basura, vaso mezclador, estantería (posiciones de `layout.json`)
- [x] Jugador con movimiento (235 px/s ≈ 2,35 u/s) y colisiones con mesas/barra
- [x] Tomar ingredientes (hasta `maxHands`), mezclar en el vaso de la barra, tirar vaso
- [x] Un cliente que se sienta, pide una receta y paga con `GameRules.Payout`
- [x] Input con el paquete Input System (ya instalado) — teclado primero

### Fase 4 — Núcleo del juego ✅
**Cierre:** una noche completa jugable con las reglas de la web (paridad). *Verificado: compila sin errores; el usuario pasó las pruebas EditMode y jugó noches completas en Play Mode (2026-12-17). Provisional: Enter repite la noche y N pasa a la siguiente hasta que la fase 5 traiga progresión y guardado.*
- [x] Llegada de clientes y grupos según la noche (`spawn`, `maxCustomers`, `maxGroup`)
- [x] Paciencia, aviso de urgencia, clientes de barra que se marchan (`stoolPenalty`)
- [x] Peleas de mesa y limpieza (`brawlPenalty`), reputación (+2 por servicio, 0 = game over)
- [x] Reloj y cuota; fin de noche con estrellas (1/2/3)
- [x] Gato de la casa (extra), campana de calma

### Fase 5 — Progresión ✅
**Cierre:** se puede jugar de la noche 1 a la 6 y entrar al modo infinito, con progreso guardado. *Verificado: compila; 41/41 pruebas EditMode en verde; el usuario jugó menú, intro, mejoras, reintento y guardado en Play Mode (2026-12-17). ⚠️ La pantalla de victoria y las noches del modo infinito no se jugaron a mano (la fórmula del modo infinito sí tiene prueba).*
- [x] Desbloqueo por noche de ingredientes, recetas y tipos de cliente
- [x] Elegir 1 de 3 mejoras entre noches (los 6 efectos de `web/docs/UNITY.md` §1)
- [x] Modo infinito (`GameRules.GetNight`), pantalla de victoria
- [x] Guardado de noches desbloqueadas y estrellas

### Fase 6 — Interfaz y menús ✅
**Cierre:** todo el flujo se maneja desde la UI, sin tocar el editor. *Verificado: compila; 46/46 pruebas EditMode; el usuario recorrió menú, HUD, pausa, recetario, ajustes y mejoras en Play Mode (2026-12-17). Decisión: UI Toolkit, construida por código (`GameUI`) con estilos en `Resources/UI/cantina.uss`. Diseño visual provisional: los detalles y el arte van después (fase 8).*
- [x] HUD (noche, reloj, oro/cuota, reputación, pedidos urgentes)
- [x] Menú principal con fichas de noche, intro de noche, recetario
- [x] Pausa, ajustes, game over, victoria
- [x] Decidir UI Toolkit vs uGUI (ver decisiones abiertas)

### Fase 7 — Accesibilidad e idiomas ✅
**Cierre:** español e inglés completos y las opciones de accesibilidad de la web presentes. *Verificado: compila; pruebas EditMode en verde (incluye `LocalizationTests`, que comprueba claves, variables y datos en ambos idiomas); el usuario probó idiomas, ajustes, teclado y ratón en Play Mode (2026-12-17). Sin probar con mando ni con pantalla táctil real.*
- [x] Textos por clave con las mismas claves que la web (es, en). **Decisión:** sistema propio `Loc` en vez del paquete Unity Localization (no se puede verificar sin MCP; es testeable). Datos vía `npm run sync-unity` (`i18n_es/en.json`)
- [x] Alto contraste, letras en ingredientes, texto escalable (3 niveles), reducir movimiento
- [x] Subtítulos de sonidos (enganchados a `SoundEvents`; el audio real llega en la fase 9), paciencia ajustable, modo sin reloj
- [x] Navegación con teclado y mando (`GameInput`); ajustes rotatorios con clic y barras de volumen arrastrables, botones ≥ 44 px
- [x] Toque en toda la pantalla de juego (hecho durante la fase 8): clic o toque mueve al tabernero esquivando muebles (`GridPath`, con pruebas) y usa botellas, vaso, basura, gato, taburetes y mesas; botones opcionales de pausa, recetas y campana en la barra superior
- [ ] Pendiente: anuncios para lector de pantalla

### Fase 8 — Arte y animación ✅
**Cierre:** sin formas grises; personajes y salón con arte final. *Verificado: compila; el usuario vio en Play Mode (2026-12-17 y 2026-12-18) la interfaz con arte de madera, el salón con fondo, mobiliario, sillas y botellas, y los 7 clientes y el tabernero con sus tres vistas, caminando, sentándose y con los textos sobre la cabeza. Las pruebas EditMode no se volvieron a pasar tras estos cambios. Animación de pelea, partículas y animación de sentarse pasan a la fase 10 como pulido.*
- [x] Estilo de la interfaz: placas, botones, barriles de noche, letrero y fondo del menú (`Resources/UI/Art/`, 9-slice en `cantina.uss`); alto contraste conserva la madera pero la oscurece con un tinte (texto blanco/amarillo, bordes blancos, selección amarilla). Probado por el usuario: «se ve bien»
- [x] Ajustes y recetario como ventanas de tamaño fijo con recuadro desplazable (rueda, dedo, teclado)
- [x] Sistema de arte del salón (`Art.cs`, `SalonController.ApplyArt`): usa `Resources/Art/<nombre>.png` si existe y, si no, la forma gris. Lista, medidas y prompts en [docs/ARTE.md](docs/ARTE.md)
- [ ] Herramienta `Assets/Editor/SpriteSheetSlicer.cs` (menú *Cantina > Arte*: recortar hojas de clientes, mobiliario y botellas; importar fondo). Probada por el usuario con las 5 hojas (consola: 8, 8, 8, 2 y 7 piezas) y el recorte quedó limpio
- [x] Sprites del salón: fondo, mobiliario, sillas (3 vistas), botellas, tabernero y 7 clientes (frente, espalda y perfil), generados con ChatGPT y recortados con `SpriteSheetSlicer`. El usuario los vio en Play (2026-12-18). Halo magenta corregido en la herramienta y las hojas recortadas de nuevo: el usuario lo vio limpio
- [x] Animación al caminar y orientación: `WalkAnimator` (rebote, balanceo, inclinación, sombra, sprites `_espalda`/`_lado`), arranque y parada suaves del tabernero, clientes sentados mirando a la mesa o la barra y corridos hacia fuera. Probado por el usuario en Play
- [x] Animación de la pelea de mesa, partículas y animación de sentarse: hechas en la fase 10 con el rediseño del 2026-12-24
- [x] Estilo de vista del salón decidido por el usuario (2026-12-17): oblicua 3/4 desde arriba; dirección de arte y prompts en docs/ARTE.md (fondo magenta en las hojas)

### Fase 9 — Audio ✅
**Cierre:** música y efectos reales con subtítulos de accesibilidad. *Verificado: compila y el usuario escuchó efectos, música y ambiente en Play Mode (2026-12-17). Las pruebas `SoundSynthTests` no se confirmaron por separado. Decisión: sin archivos de audio; todo se sintetiza en C# (`SoundSynth`) con los mismos números que `web/src/js/audio/soundfx.js`, así suena como la web. Se pueden sustituir por clips grabados más adelante sin tocar los eventos.*
- [x] Efectos: botella (tono por ingrediente), monedas, pelea, campana (varias frecuencias), voz por tipo de cliente, maullido, basura
- [x] Música de laúd (2 melodías según la noche, tempo creciente) y ambiente (murmullo según clientes, fuego)
- [x] Volúmenes de música y efectos conectados a Ajustes (la barra de efectos suena de ejemplo); subtítulos siguen funcionando
- [ ] Opcional: mezcla fina o clips grabados en lugar de síntesis

### Fase 10 — Pulido, builds y publicación 🟨
**Cierre:** versión compartible fuera del editor.
- [x] Balance comparado con la web: `web/export/*.json` es idéntico byte a byte a `Resources/Data/*.json` (6 archivos) y la lógica de llegadas, grupos, paciencia, urgencia, penalizaciones y pago coincide leyendo `update.js`/`customers.js`. `BalanceTests` (3 pruebas con los valores de la web) ✅: el usuario pasó el Test Runner EditMode completo y todo salió en verde (2026-12-18; sin anotar el número total)
- [x] Pulido de arte: animación de la pelea de mesa, partículas (monedas, destellos), animación de sentarse y etiquetas de pedido solapadas (hecho con el rediseño)
- [x] **Rediseño visual completo (pedido del usuario, 2026-12-24):** verificado por el agente y jugado por el usuario («está excelente»; sin detalle por punto).
  - *Personajes:* `CharacterRig` mueve por código las piezas de cada personaje (`Resources/Rig/`) en tres vistas: paso, respiración, parpadeo, sentarse, gestos (servir, coger, acariciar) y ánimo (contento, impaciente, enfadado). El gato también. Sustituye a `WalkAnimator`, borrado.
  - *Salón:* fondo nuevo, velas, faroles y fuego vivos (`Ambience`), partículas (`Fx`), pelea con humo y golpes, botellas que se inclinan al usarlas.
  - *Pedidos y barra superior:* tarjetas con icono, nombre y paciencia que se apartan solas (`OrderBubble.Arrange`); reloj, moneda, corazón y estrellas; avisos urgentes compactos en la pared.
  - *Ventanas y menú:* `cantina.uss` reescrito, letras Bangers e Inter, retratos y menú con los personajes vivos (`MenuStage`).
  - *Accesibilidad:* alto contraste conserva las formas planas; el modo tranquilo quita movimiento y partículas. Las reglas del juego no cambian.
  - *Sin probar:* mando y táctil reales y rendimiento medido.
- [ ] Pendiente tras la build: "un par de correcciones" más que el usuario irá indicando (botones táctiles y «Salir del juego»: ✅ probados por el usuario; arte en alto contraste: ✅ probado)
- [x] **Fuera del plan (pedido del usuario, 2026-12-18): economía progresiva solo de Unity.** Compila y el usuario la probó en Play: «funciona todo correctamente» (`ShopTests` no se pasaron aparte). Oro gastable aparte (`RunState.Wallet`: todo lo servido se acumula; la cuota y las estrellas siguen usando el oro de la noche). Tienda al final de la noche (`Shop.cs`, pantalla `BuildUpgrade`): solo las 3 mejoras grandes con precio (swing_bar 100, calm_bell 90, fast_boots 120, eternal_ice 140, generous_tips 150, extra_tray 160), se pueden comprar varias o ninguna, y botón de reroll junto a «Seguir» (30, 50, 70... por visita). Taller (`ShowWorkshop`, ventana que pausa la noche; se abre con T, botón izquierdo del mando, botón táctil o desde pausa e intro) con 4 mejoras de 5 niveles (coste 40, 60, 90, 135, 200): Paciencia (−8 % de desgaste), Velocidad (+6 %), Propinas (+6 %) y Mano firme (−10 % de reputación perdida). La web no tiene esto: es una divergencia deliberada. Pruebas nuevas en `ShopTests`. Precios y niveles son una primera propuesta: hay que ajustarlos jugando
- [x] **Fuera del plan (2026-12-18): juego progresivo e infinito.** Compila y el usuario lo probó en Play («ya compilé, ya lo probé»; sin detalle de resultados). Ya no hay fin ni pantalla de victoria: las noches siguen para siempre (1 a 6 como la web; desde la 7 la cuota sube ×1,12 por noche, `GameRules.EndlessQuotaGrowth`, y bajan paciencia y tiempo entre llegadas como antes). Al perder se empieza de nuevo en la noche 1 **conservando las mejoras** (grandes y de taller; `ProgressData.meta`, se guarda al comprar); el oro sin gastar se pierde. Se quitó el reintento de noche (pausa y fin de partida) y la selección de noche del menú (ahora «Jugar» + mejor noche, partidas perdidas y mejoras conservadas). Topes: Botas, Hielo, Propinas y Campana se compran 3 veces como mucho; Bandeja hasta 4 manos; precio +75 % de la base por compra. Taller a 8 niveles (coste 60 ×1,5 por nivel; −5 % desgaste de paciencia, +4 % velocidad, +4 % propinas, −8 % reputación perdida). Se escribe `[Balance]` en `Editor.log` al acabar cada noche (ganado, cuota, servidos, oro) para ajustar números. Pruebas nuevas en `ShopTests` y `RulesTests` actualizadas (cuota exponencial). Cifras iniciales, a ajustar jugando
- [ ] 🟨 **Fuera del plan (2026-12-18): mercado, iconos y cartelitos.** Compila. Vistos por el usuario en Play: cartelitos de las botellas (con precio las no compradas), iconos de las mezclas y globo del pedido. Sin confirmar a mano: la compra en el mercado (T), el brillo con el ratón y las pruebas `ShopTests` nuevas. (1) Los ingredientes y las recetas ya no se desbloquean por noche (solo Unity): se **compran con oro** en la ventana del taller (T), que pasa a llamarse «Taller y mercado». Lo de nivel 1 viene de serie (cerveza, licor, limón, hielo; jarra dorada, clara cítrica, cuba de fuego). Ingrediente nuevo = 50 por nivel sobre el primero (soda 50, menta 150, miel 200); receta = 4 × lo que paga (limonada 90 … néctar 200) y exige tener antes sus ingredientes. Los clientes solo piden recetas compradas y el vaso solo admite mezclas de recetas compradas. Lo comprado se conserva al perder (`RunState.Owned`, dentro de las mejoras guardadas). Los tipos de cliente siguen saliendo por noche. (2) Icono de cada mezcla dibujado por código (`RecipeIcons`: vaso o jarra con una franja de color por ingrediente y adornos: espuma, hielo, burbujas, limón, menta, miel); sale en el recetario, en el mercado y sobre el pedido de cada cliente. (3) Botellas del mostrador con cartelito debajo (nombre; las no compradas llevan el precio y se ven oscuras) y brillo al pasar el ratón o al pulsar. Pruebas nuevas en `ShopTests`. ⚠️ Posible problema de balance: con solo 3 recetas baratas al inicio, las noches 4 a 6 serán duras hasta comprar recetas
- [x] **Fuera del plan (2026-12-18): globo de pedido y letras de botellas.** Compila y el usuario lo vio en Play («se ve bien»). El pedido del cliente va en un globo de texto crema con borde de madera, colita y el icono de la mezcla arriba (`OrderBubble`, se ajusta al texto; alto contraste: blanco y negro). Tras verlo el usuario, el icono se perdía: ahora es más grande (0,46) y va sobre una chapa oscura con aro dorado dibujada en la propia textura (`RecipeIcons`, 96 px), así se ve igual en el globo y en los menús; sin compilar ni probar. Las letras sobre las botellas pasan a ser solo una opción de accesibilidad (por defecto desactivada; quien ya tenga guardado `settings.json` con letras activas las conserva) y llevan chapa oscura con texto blanco para que se lean
- [ ] Rendimiento y pruebas manuales de las 6 noches
- [ ] ⚠️ **Release v0.3.0 (pedida por el usuario, 2026-12-26):** zip y notas listos; falta que el usuario la publique. Construida desde el commit `b4509db` en una carpeta limpia.
- [x] **Release v0.2.0 publicada (2026-12-18)** por el usuario (verificado por la API pública: zip de 55,8 MB subido). Incluye inventario sobre el tabernero, pistas según la opción, clientes que rodean muebles, recetario con botellas y botones superiores sin cortar (ver CHANGELOG.md). El zip descargado de la v0.2.0 no se ha probado todavía
- [x] Build de Windows y descarga: hecha con `Assets/Editor/BuildScript.cs` (menú *Cantina > Construir para Windows*, salida en `CantinaRoble/Builds/Windows/`, ignorada por git) y publicada como Release v0.1.0 en GitHub. Zip descargado y probado por el usuario. Pendiente: WebGL (opcional)
- [ ] **Idea del usuario (2026-12-18): exportar a APK para jugar en móvil.** Aplazada hasta después de presentar. Por hacer: instalar el módulo *Android Build Support* (SDK, JDK, NDK) desde Unity Hub; fijar orientación horizontal; adaptar la interfaz (menú, taller, recetario y textos) a pantallas pequeñas; esconder «Salir del juego» en Android; probar el táctil en un teléfono real (hoy sin probar); revisar rendimiento de iconos y audio generados por código; añadir un `BuildScript` para Android como el de Windows. Mientras tanto, la versión web publicada se abre en el móvil, pero es la web original, sin la economía progresiva ni el mercado
- [x] **Releases de GitHub (pedido del usuario, 2026-12-18): v0.1.0 publicada** por el usuario a mano (verificado por la API pública: zip de 55,8 MB subido, no borrador). El usuario descargó el zip de la Release, lo abrió y funciona («todo correcto»). Detalle de lo preparado: preparado `tools/publish-release.ps1` (arma `LaCantinaDelViejoRoble-vX.Y.Z-Windows.zip` sin la carpeta de símbolos, con LICENSE y CREDITOS, y crea la Release con `gh`) y la sección «Descargar el juego» del README. El zip de la v0.1.0 se generó (56 MB, 214 archivos, sin `BackUpThisFolder`; comprobado el contenido, **no abierto ni ejecutado**). Para próximas versiones: instalar GitHub CLI (`winget install GitHub.cli`) y `gh auth login` (lo hace el usuario)  o subir el zip a mano en la web de Releases
- [x] **Tres correcciones pedidas por el usuario (2026-12-18, tras presentar la Release): compiladas y probadas («funciona todo correcto»; sin detalle por punto).** (1) *Inventario*: un hueco pequeño por cada mano (`maxHands`) flotando sobre la cabeza del tabernero (`PlayerController.UpdateSlots`; primero estuvo en la parte baja de la pantalla y el usuario pidió subirlo y hacerlo más pequeño, tras ver que compilaba); un vaso vacío sale como hueco atenuado, uno a medias muestra un punto de color por ingrediente y su nombre corto, y cuando el vaso ya es una receta sale su icono (sin nombre; ya no se muestra el texto `[Lc+Hi]` sobre el personaje). (2) *Pistas de receta*: los ingredientes del pedido ahora salen solo si la opción «ver siempre los ingredientes» (`alwaysHints`) está activa; antes `levels.json` (`showHints`) las forzaba en las noches 1 a 3. **Divergencia de la web**; los textos de consejo de las noches 1 y 4 (web) siguen diciendo «abajo te diremos qué hacer» y «ya no verás los ingredientes», y ya no encajan. (3) *Clientes*: entran y salen por un camino (`SalonController.CustomerRoute`, A* de `GridPath`) que rodea mesas, sillas y taburetes ajenos, barra y chimenea, en vez de ir en línea recta
- [x] **Recetario con botellas y barra superior (2026-12-18):** compila y el usuario lo probó («funciona todo correcto»). en el recetario cada ingrediente de una receta comprada sale con la imagen de su botella (`Art.Get("botella_<id>")`, clase `.bottle-chip`; la letra opcional va encima) en vez de un círculo de color; las recetas bloqueadas siguen con «?». En la barra superior los 5 botones táctiles se cortaban («Paus», «Mercad o»): texto en una línea, márgenes menores y la barra de oro/reputación más estrecha. Probado por el usuario junto con las tres correcciones de abajo.
- [x] README actualizado (Windows, controles, accesibilidad), `LICENSE` (todos los derechos reservados, elegido por el usuario el 2026-12-18) y `CREDITOS.md`. Lista de pruebas a mano en [docs/PRUEBAS.md](docs/PRUEBAS.md)
- [ ] ⚠️ **Taller y mercado separados (pedido del usuario, 2026-12-18):** ahora son dos ventanas que pausan la noche: **T** = «Taller del tabernero» (4 mejoras por niveles; botón izquierdo del mando) y **M** = «Mercado» (ingredientes y recetas; botón derecho del mando). Los dos están también en la pausa, la intro de noche y como botones táctiles en el HUD (ahora 5). M dejó de volver al menú desde la pausa (sigue en fin de partida). Cambios en `GameUI` (`OpenShopWindow`, `ShowWorkshop`, `ShowMarket`), `GameInput.Market`, `SalonController.HandleGlobalKeys` y textos (`shop.market`, `touch.market`, avisos «cómprala en el mercado con M»). `check-i18n` OK. Compila. Los botones de la barra superior y el aviso de ayuda se ven en la captura de la partida (el usuario: «se ve bien»); T/M, las compras y los botones táctiles sin probar a fondo. Tras compilar, el usuario vio el Mercado (sin errores en consola) y pidió dos columnas: ingredientes a la izquierda (38 %) y recetas a la derecha (62 %); compila y el usuario dijo «se ve bien» (la captura que mandó era de la partida; el mercado en dos columnas no se vio en captura)
- [ ] ⚠️ **Avisos para lector de pantalla (2026-12-18):** `Announcer` envía textos a `AssistiveSupport.notificationDispatcher.SendAnnouncement` (pedidos nuevos, subtítulos, textos flotantes y elemento elegido en los menús) solo si el sistema tiene un lector activo. **Compila** (dll regenerada a las 07:58 y con `Announcer` dentro), pero sin probar: depende de que Unity lo soporte en la plataforma y no hay lector real con que comprobarlo. Falta además la clave `sr.order` en pruebas de idiomas (`check-i18n` OK)
- [ ] Balance: revisado sobre el papel. Las únicas medidas son dos noches 1 en los registros del `.exe`: 135 y 242 de oro con cuota 70 (3 estrellas las dos), así que la noche 1 va muy holgada; de la 3 en adelante no hay datos. Con las 3 recetas de nivel 1 (15, 24 y 24 de oro) las cuotas de las noches 4 a 6 (270 a 380) exigen 11 a 16 bebidas, y el oro acumulado de las noches 1 a 3 alcanza para soda (50) y una receta de 100. No se cambió ningún número; hay que mirar las líneas `[Balance]` tras jugar las 6 noches Partida del usuario en el editor el 2026-12-24 (`[Balance]` en `Editor.log`): noche 1, 253 de oro con cuota 70 y 9 tragos; noche 2, 478 con cuota 150 y 13 tragos (3 estrellas las dos): la noche 2 también va muy holgada.
- [ ] ⚠️ **La cuota se descuenta de lo ganado (pedido del usuario, 2026-12-24):** hecho y verificado por el agente; visto bueno del usuario para publicarlo (2026-12-26), sin detalle de cómo se siente la dificultad. Avisos en la intro, al pagarla («¡Cuota pagada!»), en el taller y el mercado (cuánto falta) y cuenta al final de la noche. Medido con un jugador automático en una partida de 6 noches (ganado → le queda): 289 → 219, 465 → 315, 523 → 293, 478 → 208, 516 → 196, 585 → 205; pasó de ganar cada vez más a quedarse con unos 200 a 300 por noche. Es una sola partida: sirve de orientación, no para afinar precios.

## Decisiones tomadas

- **Monorepo** con tres carpetas: `web/` (referencia), `CantinaRoble/` (Unity), `recursos-originales/`.
- **Carpeta de trabajo única:** `D:\WORK\Unity\la-cantina-del-viejo-roble`. La antigua del Escritorio ya no existe.
- **La web es la referencia de reglas** hasta terminar el porte; las reglas nuevas se prueban contra ella.
- **Excepción a la web, solo en Unity (pedida por el usuario el 2026-12-24): el local cobra su cuota.** Lo primero que se gana en la noche paga la cuota y al oro gastable solo va lo que pasa de ella (`GameRules.KeptGold`). Se cobra según se gana, no al final, porque el oro se puede gastar a mitad de noche y restarlo después lo dejaría en negativo. En el modo sin reloj no se descuenta: la noche acaba al llegar a la cuota y no quedaría nada. Las cuotas y las estrellas no cambian.
- **Los datos nacen en `web/src/js/data/`** y llegan a Unity con `npm run sync-unity`; no se editan a mano en `Resources/Data/`.
- **Unity 6000.6.4f1, URP 2D**, 1 unidad = 100 px, salón de 10×6 unidades, cámara ortográfica fija.
- **Reglas puras en C#** (`GameRules`) con pruebas EditMode, separadas de los MonoBehaviour.
- **Textos por clave** (`menu.start`, `float.brawl`…), nunca escritos directamente; en Unity vía `Loc` (sin el paquete Localization).
- **UI Toolkit** para la interfaz (decidido el 2026-12-17), sin archivos UXML: se construye por código en `GameUI`.

## Decisiones abiertas

- ¿Móvil además de PC? (idea del APK aplazada; ver Fase 10)
- ¿Se publica también en itch.io o Steam, además de GitHub Releases?
- ¿Nombre de empresa y producto definitivos? Hoy son `DefaultCompany` / `CantinaRoble` y la versión interna es 1.0. Cambiarlos mueve la carpeta de guardado: quien ya haya jugado perdería el progreso, salvo que se migre.

## Cómo actualizar este archivo

1. Al empezar: leerlo entero y confirmar cuál es la fase activa.
2. Al terminar una tarea: marcar su casilla y, si la fase se cierra, cambiar su estado. **No marcar ✅ sin verificar**; si no se pudo verificar, usar ⚠️ y decir por qué.
3. Reescribir «Ahora mismo» (siguiente paso, bloqueos) y la fecha de «Última actualización».
4. Añadir una línea al Registro (fecha, qué se hizo, cómo se verificó).
5. **Al cerrar una fase (verificada y con este archivo al día): `git commit` + `git push`** a `main`, mensaje `Fase N: …` (o `Estado: …` si solo cambia el estado). A mitad de fase no, salvo que el usuario lo pida.

## Registro

| Fecha | Qué se hizo | Verificación |
|---|---|---|
| 2026-12-17 | Fase 0: web modular, i18n es/en, datos exportables | Probado en navegador en ambos idiomas; `npm run check-i18n` OK |
| 2026-12-17 | Proyecto Unity creado; MCP de Unity configurado (pendiente de conectar) | Bridge «Running» en Project Settings |
| 2026-12-17 | Fase 2: modelos, `GameDatabase`, `GameRules` y 22 pruebas | Compila sin errores; Test Runner EditMode 22/22 en verde |
| 2026-12-17 | Fase 1 (parcial): monorepo, `.gitignore`, Estado.md, AGENTS.md, flujo de Pages | Historial conservado (`git log --follow`); flujo de Pages **sin probar** |
| 2026-12-17 | Repo subido a GitHub y web publicada en Pages | Ejecución manual del flujo en verde; recursos del sitio responden 200 (verificado con curl); no se probó jugar en navegador |
| 2026-12-17 | Fase 3: salón en grises, jugador, botellas, vaso, clientes, pago y escena `Salon` | Compila sin errores (`Cantina.Runtime.dll` regenerada, sin `error CS`); el usuario jugó un pedido completo en Play Mode. Sin pruebas automáticas del bucle |
| 2026-12-17 | Fase 4: grupos, paciencia, peleas de mesa, reputación, reloj y cuota, fin de noche con estrellas, gato y campana; 7 pruebas nuevas (`NightRulesTests`) | Compila sin errores; el usuario pasó las pruebas EditMode y jugó noches completas en Play Mode. Nada medido por mí en ejecución (sin MCP) |
| 2026-12-17 | Fase 5: menú de noches, intro, 3 mejoras entre noches (6 efectos), reintento, victoria, modo infinito y progreso guardado; 12 pruebas nuevas (`ProgressionTests`). Corregida la prueba de urgencia de la fase 4 (comparaba el 28 % exacto con float) | Compila; 41/41 pruebas EditMode; el usuario jugó el flujo en Play Mode. Victoria y modo infinito sin jugar a mano |
| 2026-12-17 | Fase 6: interfaz con UI Toolkit (HUD con barra de oro y reputación, pedidos urgentes, menú de noches, intro, mejoras, pausa, recetario, ajustes, victoria y fin de partida); `GameSettings` con 5 pruebas | Compila; 46/46 pruebas EditMode; el usuario la recorrió en Play Mode. Aspecto provisional |
| 2026-12-17 | Fase 7: `Loc` (es/en), exportador `export-i18n.js`, ajustes de accesibilidad, `GameInput` (teclado y mando), navegación de menús, subtítulos, ajustes rotatorios y barras de volumen táctiles; pruebas de idiomas y ajustes | Compila (log sin errores en la última compilación); pruebas EditMode en verde; el usuario lo probó en Play Mode. Mando y táctil real sin probar |
| 2026-12-17 | Fase 8 (parcial): interfaz con arte de madera (botones, paneles, barriles, letrero, fondo), ventanas fijas con scroll propio, sistema `Art` para sprites del salón con respaldo gris, guía docs/ARTE.md | Compila; el usuario revisó menú y ajustes en Play Mode y corrigió alineación y scroll en varias rondas. Sprites del salón inexistentes; sin probar con arte real |
| 2026-12-17 | Movimiento por clic o toque en todo el salón (`GridPath` A*, 5 pruebas), usar objetos tocándolos, botones opcionales en el HUD. Corregido un fallo: el centro exacto de una mesa contaba como casilla pisable aislada | Compila; el usuario probó a entregar bebidas; el fallo de la mesa inferior derecha se halló con trazas en `Editor.log` y se comprobó corregido |
| 2026-12-17 | Fase 9: audio sintetizado (efectos, laúd por noche, murmullo y fuego), `AudioManager`, `SoundEvents` con parámetro, volúmenes en Ajustes; 7 pruebas de síntesis | Compila; el usuario escuchó todo en Play Mode ("todo excelente"). Pruebas EditMode de audio no confirmadas aparte |
| 2026-12-17 | Fase 10 (parcial): comparación de balance web↔Unity y `BalanceTests` (3 pruebas de paridad) | `cmp` de los 6 JSON: idénticos; lógica revisada a mano contra `update.js` y `customers.js`; pruebas sin ejecutar |
| 2026-12-17 | Fase 10 (parcial): script de build de Windows y `Builds/` en `.gitignore` | Sin verificar: Unity aún no ha recompilado ni se ha ejecutado la build |
| 2026-12-17 | Fase 10: build de Windows probada. Correcciones pedidas tras probarla: botones táctiles (pausa, recetas, campana) no respondían porque la zona táctil, a pantalla completa, quedaba sobre el HUD (ahora va debajo); botón «Salir del juego» en menú y pausa (oculto en WebGL) | Build probada a mano por el usuario. Correcciones escritas, **sin compilar ni probar** |
| 2026-12-17 | Fase 10: botones táctiles y «Salir del juego» probados por el usuario (OK). Alto contraste ahora conserva el arte de madera con tinte oscuro en vez de quitarlo | Los dos primeros, probados a mano. Alto contraste: el usuario lo probó («se ve bien») |
| 2026-12-17 | Fase 8: dirección de arte y prompts reescritos en docs/ARTE.md (vista 3/4, paleta, luz, descripción de los 7 clientes y el tabernero; fondo magenta porque la bruja es verde) | Solo documentación; sin arte generado todavía |
| 2026-12-17 | Fase 8: vista 3/4 confirmada por el usuario; herramienta de recorte de hojas de sprites (menú *Cantina > Arte*) | Sin compilar ni probar; faltan las hojas generadas |
| 2026-12-17 | Fase 8: sprites de los 7 clientes y el tabernero recortados con la herramienta (vistos por el usuario en Play: «me gusta»). Animación al caminar (`WalkAnimator`), arranque y parada suaves del tabernero y soporte de sprites de espalda y de lado | Sprites de frente: vistos por el usuario en Play. Animación y orientación: sin compilar ni probar |
| 2026-12-18 | Fase 8: hojas de espalda y de perfil de los 7 clientes y el tabernero recortadas (24 sprites en `Resources/Art/`). El tabernero no cambiaba de orientación: `Art.Get` guardaba en caché los sprites inexistentes y el proyecto tiene la recarga de dominio desactivada, así que el «no existe» persistía entre Plays. Ahora solo se guardan los que existen | Hojas recortadas (consola: 8 piezas cada una). Probado por el usuario: «funciona» |
| 2026-12-18 | Fase 8: sprites de mobiliario y botellas puestos en el salón. Tras verlos el usuario: todo se veía pequeño. Cajas del arte ampliadas (personajes 68×92, mesa 104, sillas 38, taburetes 42, botellas 50, gato 44, basura 58, barra 80 de ancho a todo su largo, chimenea 128×98), mesa centrada, rótulos «X» y «gato» ocultos con arte, y recorte sin halo magenta (2.ª pasada en el borde) | Sin compilar ni probar; hay que volver a recortar las 5 hojas para quitar el halo |
| 2026-12-18 | Fase 8: tras ver el salón con arte: vaso mezclador (36) y cubo (46) más pequeños; sillas orientadas hacia la mesa (frente/espalda/perfil, con orden de dibujo según estén arriba o abajo) y entrada de menú para recortar `silla_espalda` y `silla_lado` | Sin compilar ni probar; faltan las vistas nuevas de la silla (arte) |
| 2026-12-18 | Fase 8: los clientes sentados miran hacia la mesa (silla) o hacia la barra (taburete): `WalkAnimator.SetRestFacing`, misma regla que la orientación de las sillas. Hoja de sillas (espalda y perfil) generada y revisada | Sin compilar ni probar; falta recortar la hoja de sillas |
| 2026-12-18 | Fase 8: clientes sentados en mesa se corren 14 px hacia fuera de la mesa (sus sprites medían 92 px y se montaban sobre el tablero) y los de arriba se dibujan por detrás de la mesa | Visto el problema en captura del usuario; corrección sin compilar ni probar |
| 2026-12-18 | Fase 8: clientes sentados (orientación hacia la mesa o la barra, desplazamiento hacia fuera y orden de dibujo) | Probado por el usuario en Play: «se ven bien» |
| 2026-12-18 | Fase 8: el fondo del salón se estira al formato 5:3 (`Art.Stretch`) en vez de recortarse, para aceptar imágenes 3:2 de ChatGPT sin perder pared ni suelo; prompt del fondo con medidas en porcentaje | Sin compilar ni probar; falta el arte del fondo |
| 2026-12-18 | Fase 8: fondo del salón importado (estirado 3:2→5:3) | Visto en Play por el usuario (captura): botellas sobre las baldas, mesas sobre el suelo; halo magenta en bordes de piezas antiguas |
| 2026-12-18 | Fase 8: hojas recortadas de nuevo con la herramienta corregida; barra de paciencia y texto del pedido de los clientes subidos sobre la cabeza y ligados al desplazamiento al sentarse | Recorte limpio: visto por el usuario en Play. Posición de barra y texto: vista por el usuario en Play (captura), queda sobre la cabeza sin tapar |
| 2026-12-18 | Fase 8 cerrada: arte del salón completo (fondo, mobiliario, sillas, botellas, tabernero y 7 clientes con 3 vistas), animación al caminar, orientación y clientes sentados | El usuario lo vio en Play Mode en varias rondas (capturas); recorte sin halo; textos sobre la cabeza |
| 2026-12-18 | Fase 10 (fuera de plan): economía progresiva: oro gastable, tienda con precios y reroll, taller de 4 mejoras por niveles, 10 pruebas `ShopTests`, textos es/en (`shop.*`) | `npm run check-i18n` OK y `sync-unity` hecho. La primera versión (todo en una pantalla) la vio el usuario: tarjetas cortadas y taller incómodo; rediseñada en taller aparte. Rediseño compilado y probado por el usuario en Play: funciona. `ShopTests` sin ejecutar aparte |
| 2026-12-18 | Fase 10 (fuera de plan): juego infinito con mejoras conservadas, topes y precios crecientes, cuota ×1,12, menú nuevo, sin reintento ni victoria; pruebas nuevas | `check-i18n` OK y `sync-unity`; **sin compilar ni probar** |
| 2026-12-18 | Fase 10 (fuera de plan): ingredientes y recetas con oro, iconos de mezclas por código, cartelitos y brillo en las botellas; 7 pruebas nuevas | `check-i18n` OK y `sync-unity`; **sin compilar ni probar** |
| 2026-12-18 | Fase 10 (fuera de plan): globo de texto para el pedido del cliente; letras de las botellas opcionales y legibles | **Sin compilar ni probar** |
| 2026-12-18 | Fase 10: README, LICENSE, CREDITOS.md, docs/PRUEBAS.md y avisos para lector de pantalla (`Announcer`) | `check-i18n` OK y `sync-unity`; el C# compila (dll regenerada); sin probar con lector; licencia elegida por el usuario |
| 2026-12-18 | Fase 10: Run All tras los cambios de la tarde: 94 de 96 en verde; fallan 2 de `GridPathTests` (`ClosedOffGoalGivesNoPath`, `PathGoesAroundAnObstacleAndNeverStepsOnIt`). Causa: el muro de la prueba (x 190..210) coincidía con los centros de celda de 20 px y quedaba abierto. Se ensanchó a 185..215; `GridPath.cs` no cambió | Tras la corrección el usuario repitió Run All: **96/96 en verde** (captura del Test Runner) |
| 2026-12-18 | Fase 10: pruebas EditMode completas, incluidas las 3 de `BalanceTests` | El usuario ejecutó Run All en el Test Runner: todo en verde (no anotó el total) |
| 2026-12-24 | Revisión general para retomar el trabajo: documentación puesta al día (carpeta en `D:\`, autor, licencia, decisiones, siguiente paso), dos fallos de interfaz anotados y forma de pasar las pruebas sin abrir el editor | Compila sin errores y **96/96** pruebas EditMode en verde (Unity en modo batch); `check-i18n` OK; los 8 JSON de datos idénticos a los de la web; la web publicada responde 200. No se jugó en Play Mode |
| 2026-12-24 | Corregidos dos fallos de `GameUI`: los botones táctiles no se retraducían al cambiar de idioma (se buscaban en `touchLayer` y están en `hud`) y la selección saltaba a «Cerrar» al comprar la primera fila del taller o del mercado (`keepIndex`) | Prueba PlayMode temporal en modo batch, ya borrada: antes del arreglo fallaban 3 de 5 comprobaciones; después, 5/5. EditMode **96/96**. Sin comprobar a mano ni con mando real |
| 2026-12-24 | Fase 10 (pedido del usuario): rediseño visual completo con personajes articulados, salón, pedidos, barra superior, ventanas y menú nuevos; 6 pruebas `RigTests`; generadores en `herramientas/arte/` | Hecho en una copia porque el editor estaba abierto: **102/102 EditMode**, 12 recorridos en Play Mode con capturas revisadas (menú, noches, pelea, tiendas, derrota, alto contraste, tranquilo, texto grande e inglés), 9498 pares de globos con 3 solapes, build de Windows correcta y ejecutable arrancado sin excepciones. `check-i18n` OK. Archivos copiados idénticos al proyecto; recompilado en el editor del usuario (dll de las 18:49, sin `error CS`) y **jugado por el usuario: «está excelente»** |
| 2026-12-24 | Fase 10 (pedido del usuario): la cuota del local se descuenta del oro ganado (`KeptGold`, `QuotaLeft`), con avisos y cuenta al final de la noche; intro de la noche 1 más compacta; 3 pruebas nuevas | **105/105 EditMode** en una copia; partidas automáticas de 6 noches en Play Mode comprobando el oro en cada fotograma, con compras a mitad de noche, y una noche sin reloj; capturas revisadas (intro, taller, mercado, aviso, fin de noche, texto grande, alto contraste, inglés). `check-i18n` OK. **Sin jugar por el usuario** |
| 2026-12-26 | Fase 10 (pedido del usuario): v0.3.0 preparada para Windows (zip de 66 MB, notas, `CHANGELOG.md`) | Build correcta desde el commit `b4509db` limpio; zip descomprimido en una carpeta nueva (211 archivos, sin la carpeta de símbolos) y juego abierto desde ahí en ventana: menú visto en captura, partida guardada de la v0.2.0 reconocida, registro sin errores. **Sin jugar una noche desde el `.exe`** (las noches se probaron en Play Mode) y **sin publicar** |
