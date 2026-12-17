# Arquitectura (versión web)

Juego 2D en `<canvas>` de 1000×600, JavaScript puro, sin librerías ni bundler.
Los scripts son **clásicos** (no módulos ES): se cargan en el orden de `index.html` y comparten el ámbito global.
Eso permite abrir `index.html` con doble clic, pero **el orden de los `<script>` importa**.

## Estructura

```
index.html              HTML de las pantallas (overlays) + lista ordenada de scripts
src/css/styles.css      Estilos (usa ../../assets/ui/ para las imágenes)
src/js/
  i18n/                 idiomas: núcleo t() + es.js + en.js (ver docs/TRADUCCION.md)
  core/                 settings, state, input, utils, events
  audio/soundfx.js      Sonido sintetizado con Web Audio (no hay archivos de audio)
  data/                 DATOS puros: ingredientes, recetas, niveles, mejoras, clientes, escenario
  game/                 reglas: flow (pantallas/progreso), customers, interaction, collisions, update
  render/               dibujo en canvas: scene, entities, hud
  ui/                   recetario, panel de acciones accesible, ajustes
  main.js               bucle principal y arranque
assets/ui/              imágenes del menú (fondo, letrero, placas, fichas de nivel, botones)
export/                 JSON generados desde src/js/data/ (para Unity)
tools/                  scripts de Node (export-data, extract-strings)
```

## Orden de carga (no cambiar sin revisar)

`i18n → es → en → settings → soundfx → data/* → state → flow → customers → interaction → collisions → input → update → render/* → utils → ui/* → events → main`

Los archivos de `data/` solo contienen constantes, por eso pueden ir antes que `state`.

## Bucle de juego

`main.js` → `gameLoop(now)` a ~60 FPS: `update(dt)` (lógica, `dt` limitado a 50 ms) → `render()` → `refreshActionPanel()`.
Todo el estado de una partida vive en el objeto `state` (`core/state.js`); el progreso persistente en `localStorage`
(`cantina_viejo_roble`: noches desbloqueadas y estrellas) y los ajustes en `cantina_ajustes`.

## Reglas del juego (resumen verificado en el código)

- 6 noches (`data/levels.js`) y un modo infinito (`getLevel(n)` con n > 6 sube cuota y baja paciencia).
- Meta de cada noche: alcanzar la **cuota** de oro antes de que acabe el **tiempo**.
- 7 ingredientes (se desbloquean por noche) y 13 recetas; el orden de los ingredientes no importa.
- El jugador carga hasta `maxHands` vasos (2 al inicio, máx. 4), mezcla en el vaso del mostrador y sirve.
- Pago = `(precio + 5 si le queda >50% de paciencia) × propinas × tip del tipo de cliente`. Cada servicio suma +2 de reputación.
- La paciencia baja con el tiempo sentado. Al llegar a 0: en **mesa** empieza una **pelea** (resta `brawlPenalty` de reputación
  y expulsa a la mesa; hay que limpiarla); en **taburete** el cliente se va enfadado (resta `stoolPenalty`).
- Reputación a 0 → game over. Estrellas: 1 / 2 (≥130 % de la cuota) / 3 (≥160 %).
- Entre noches se elige 1 de 3 mejoras permanentes de `data/upgrades.js`.
- Accesibilidad: subtítulos de sonido, alto contraste, letras en ingredientes, botones de acción para jugar sin ratón,
  paciencia ajustable y modo sin reloj (`core/settings.js`, `ui/action-panel.js`).

## Cómo probarlo en local

Doble clic en `index.html` funciona. Con servidor (recomendado):

```powershell
npm run serve        # o: python -m http.server 8080
```

y abrir http://localhost:8080.

## Notas para mantenedores

- `url()` dentro de una variable CSS (`--img` en `ui/menus.js`) se resuelve respecto a `src/css/styles.css`, no a `index.html`.
- Los textos visibles van por `t('clave')` o `data-i18n`, nunca escritos directamente; ver [TRADUCCION.md](TRADUCCION.md).
- Si añades un script nuevo, agrégalo en `index.html` en la posición correcta.
- Tras tocar `src/js/data/*.js`, ejecuta `npm run export-data` para regenerar `export/`.
- Tras tocar textos o añadir claves, ejecuta `npm run check-i18n`.
- Cuidado con variables locales llamadas `t` (mesa, tipo de cliente…): tapan la función `t()` de traducción.
