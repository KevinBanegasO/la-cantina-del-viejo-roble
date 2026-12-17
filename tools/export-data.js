// Exporta los datos del juego (src/js/data/*.js) a JSON para importarlos en Unity u otras herramientas.
// Uso: node tools/export-data.js   ->  escribe export/*.json
// La fuente de verdad sigue siendo src/js/data/*.js; no edites export/ a mano.
const fs = require('fs');
const path = require('path');
const vm = require('vm');

const root = path.join(__dirname, '..');
const files = ['layout', 'ingredients', 'recipes', 'levels', 'upgrades', 'customers'];
const code = files.map(f => fs.readFileSync(path.join(root, 'src/js/data', `${f}.js`), 'utf8')).join('\n');

const data = vm.runInNewContext(`${code}
({ CANVAS_W, CANVAS_H, BOTTLES, RECIPES, LEVELS, STOOLS_CONFIG, TABLES_CONFIG, TRASH_CAN,
   FIREPLACE, CAT, WALL_BOTTOM, MIXING_GLASS, UPGRADES_POOL, CUSTOMER_COLORS, CUSTOMER_TYPES })`);

// Las mejoras llevan funciones (apply / canAppear): en JSON solo van los textos; el efecto se documenta en docs/UNITY.md
const upgrades = data.UPGRADES_POOL.map(({ id, icon, title, desc, tag }) => ({ id, icon, title, desc, tag }));

const out = {
  'layout.json': {
    canvas: { width: data.CANVAS_W, height: data.CANVAS_H, note: 'origen arriba-izquierda, Y hacia abajo' },
    wallBottom: data.WALL_BOTTOM,
    stools: data.STOOLS_CONFIG, tables: data.TABLES_CONFIG,
    trashCan: data.TRASH_CAN, fireplace: data.FIREPLACE, cat: data.CAT, mixingGlass: data.MIXING_GLASS
  },
  'ingredients.json': data.BOTTLES,
  'recipes.json': data.RECIPES,
  'levels.json': data.LEVELS,
  'upgrades.json': upgrades,
  'customer_types.json': { colors: data.CUSTOMER_COLORS, types: data.CUSTOMER_TYPES }
};

fs.mkdirSync(path.join(root, 'export'), { recursive: true });
for (const [name, value] of Object.entries(out)) {
  fs.writeFileSync(path.join(root, 'export', name), JSON.stringify(value, null, 2) + '\n');
  console.log('export/' + name);
}
