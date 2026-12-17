# Guía de porte a Unity

Objetivo: reconstruir *La Cantina del Viejo Roble* en Unity (2D) con producción real (arte, audio, UI, localización),
reutilizando las reglas y los datos de la versión web. Esta guía es un **plan de trabajo**, no un proyecto Unity ya creado.

## 1. Datos → ScriptableObjects (empieza por aquí)

`npm run export-data` genera `export/*.json` desde `src/js/data/`. Importa cada uno como ScriptableObject
(con un pequeño importador de editor) o léelo con `JsonUtility`/`Newtonsoft.Json` al inicio.

| JSON | Contenido | Equivalente Unity |
|---|---|---|
| `ingredients.json` | 7 ingredientes: id, nombre, colores, icono, posición, `pitch`, `level` de desbloqueo | `IngredientSO` |
| `recipes.json` | 13 recetas: id, nombre, ingredientes (sin orden), precio, desbloqueo, descripción | `RecipeSO` |
| `levels.json` | 6 noches: tiempo, cuota, paciencia, spawn, aforo, grupo máx., penalizaciones, pistas | `NightSO` + fórmula del modo infinito |
| `customer_types.json` | 7 tipos de cliente: multiplicadores de paciencia/propina, frases, aspecto | `CustomerTypeSO` |
| `upgrades.json` | 6 mejoras (solo textos; el efecto está abajo) | `UpgradeSO` + clase por efecto |
| `layout.json` | Posiciones de taburetes, mesas, basura, chimenea, gato, vaso mezclador | Prefab de escena |

Campos que son **arte/render** en la web (`skin`, `hair`, `hat`, `beard`, `glasses`, `plaid`…) describen cómo se dibuja
el cliente con primitivas de canvas. En Unity se reemplazan por sprites/animaciones; consérvalos solo como referencia de diseño.

### Efectos de las mejoras (lógica, no exportable)

| id | Efecto |
|---|---|
| `fast_boots` | velocidad del jugador ×1.25 |
| `extra_tray` | +1 mano (máx. 4); no aparece si ya está en 4 |
| `eternal_ice` | la paciencia baja ×0.8 (20 % más lento) |
| `swing_bar` | permite cruzar el mostrador; no aparece si ya se tiene |
| `generous_tips` | propinas ×1.3 |
| `calm_bell` | +1 carga de campana (tecla Q): apaga peleas y restaura la paciencia de todos los clientes sentados |

## 2. Mapa de sistemas

| Web (archivo) | Unity sugerido |
|---|---|
| `core/state.js` (`state`) | `GameSession` (clase C# pura, sin MonoBehaviour) |
| `game/flow.js` | `GameStateMachine`: Start → Intro → Playing → Paused → Upgrade → Victory/GameOver |
| `game/customers.js` | `CustomerSpawner` + `Customer` (máquina de estados: caminando, sentado, saliendo) |
| `game/interaction.js` | `PlayerInteraction` (recoger, mezclar, servir, tirar) |
| `game/collisions.js` | Collider2D / NavMesh 2D o steering simple (el web hace pathing directo con colisiones círculo/rectángulo) |
| `game/update.js` | `Update()` de cada componente; reputación y reloj en `NightController` |
| `render/*` | SpriteRenderers, animaciones, partículas (`ParticleSystem`) y texto flotante (TextMeshPro) |
| `audio/soundfx.js` | **AudioClips reales** (ver §4) |
| `ui/*` + `index.html` | UI Toolkit o uGUI + TextMeshPro |
| `core/settings.js` | `PlayerPrefs` o JSON en `persistentDataPath` |
| `localStorage` (progreso) | mismo mecanismo de guardado |

## 3. Coordenadas y escala

- La web usa un canvas **1000×600, origen arriba-izquierda, Y hacia abajo**. Unity usa Y hacia arriba.
  Conversión sugerida: `unity = new Vector2((x - 500) / PPU, (300 - y) / PPU)` con `PPU` = 100 (así 1 unidad = 100 px).
- Velocidad base del jugador: **235 px/s** (≈ 2.35 u/s con PPU 100), multiplicada por `speedMult`.
- Radios de colisión (px): jugador 17, mesas 44, basura 22, vaso mezclador 20.
- `dt` se limita a 50 ms por frame; en Unity usa `Time.deltaTime` con el mismo clamp para no romper la paciencia al pausar el editor.

## 4. Audio

La web no tiene archivos: sintetiza todo con Web Audio (`audio/soundfx.js`): música de taberna (2 melodías alternadas por noche,
tempo sube con la noche), ambiente (fuego y murmullos según clientes sentados), y efectos (botella con `pitch` por ingrediente,
monedas, pelea, campana). Para producción: grabar/comprar clips y mantener estos **eventos**: `playBottle(pitch)`, `playCoin`, `playBrawl`,
`playBell`, `playVoice` (voz de cliente por tipo, campo `voice`), `playMeow`, `playTrash`, música por noche y capas de ambiente. Los subtítulos de sonido (`showCaption`) deben mantenerse como opción de accesibilidad.

## 5. Accesibilidad que conviene conservar

Alto contraste, letras en los ingredientes (no depender del color), subtítulos de sonidos, botones de acción para jugar sin ratón,
paciencia ×1/×1.5/×2/sin límite, modo sin reloj, atajos de una tecla opcionales y reducción de movimiento.
En Unity: UI navegable con teclado/mando (EventSystem), escalado de texto, y `prefers-reduced-motion` equivalente en ajustes.

## 6. Localización

Ver [TRADUCCION.md](TRADUCCION.md). La versión web ya tiene diccionarios por clave (`src/js/i18n/es.js`, `en.js`) que se pueden pasar a las String Tables del paquete **Localization** de Unity; los datos traducidos (recetas, clientes…) están en la sección `data` de `en.js`.

## 7. Orden de trabajo recomendado

1. Proyecto Unity 2D (URP 2D), PPU 100, resolución de referencia 1000×600 (o 16:9 y reencuadrar el salón).
2. Importar `export/*.json` → ScriptableObjects. Escribir pruebas de las fórmulas (pago, estrellas, `getLevel` infinito).
3. Prototipo grises: jugador, barra, mesas, 1 cliente, 1 receta. Replicar el bucle núcleo.
4. Clientes con grupos, paciencia, peleas, reputación y cuota/tiempo.
5. Mejoras roguelike y progresión de 6 noches + modo infinito.
6. UI/menús (usar `assets/ui/` como referencia de estilo), guardado y ajustes.
7. Arte final, animación, audio real y localización.

## 8. Decisiones abiertas

- ¿Móvil, PC o ambos? (la web admite teclado y clic/toque; define el input principal.)
- ¿Mantener la cámara fija de un solo salón o ampliar el mapa?
- ¿Arte 2D dibujado a mano, o conservar el estilo de la ilustración del menú?

## 9. Estado del porte

Proyecto Unity: `../CantinaRoble` (Unity 6000.6.4f1, URP 2D). Orden de §7:

| Paso | Estado |
|---|---|
| 1. Proyecto Unity 2D, PPU 100 | hecho |
| 2. Datos y reglas en C# con pruebas | **hecho**: compila sin errores y las 22 pruebas EditMode pasan (17/12/2026, Unity 6000.6.4f1) |
| 3. Prototipo en grises (jugador, barra, mesas, un cliente) | pendiente |
| 4–7 | pendiente |

**Capa de datos y reglas (paso 2)**
- `Assets/Resources/Data/*.json`: copia de `web/export/`. Se actualiza con `npm run sync-unity` (en la carpeta `web`).
- `Assets/Scripts/Data/`: modelos (`DataModels.cs`), cargador (`GameDatabase`) y conversión de coordenadas (`CanvasSpace`).
- `Assets/Scripts/Rules/GameRules.cs`: noches y modo infinito, estrellas, pago, identificar bebidas, ingredientes permitidos y pool de pedidos.
- `Assets/Tests/EditMode/`: pruebas de datos y de reglas (Window → General → Test Runner → EditMode).
- Paridad con la web: el pago redondea a 4 decimales antes de redondear, porque los multiplicadores llegan como `float` (0.9f ≠ 0.9) y la web usa `double`.
- Pendiente de localizar: el nombre y el consejo de las "Noches Eternas" están en español dentro de `GameRules`.
