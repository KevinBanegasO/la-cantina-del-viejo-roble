// Comprueba los idiomas: claves usadas en el codigo/HTML, claves que faltan o sobran, variables {x} y datos.
// Uso: node tools/check-i18n.js   (sale con codigo 1 si hay errores)
const fs = require('fs');
const path = require('path');
const vm = require('vm');
const root = path.join(__dirname, '..');
const read = f => fs.readFileSync(path.join(root, f), 'utf8');
const walk = d => fs.readdirSync(path.join(root, d), { withFileTypes: true })
  .flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name).replace(/\\/g, '/')]);

// 1) Cargar los diccionarios y los datos en un contexto aislado
const langFiles = walk('src/js/i18n').filter(f => !f.endsWith('i18n.js'));
const dataFiles = ['ingredients', 'recipes', 'levels', 'upgrades', 'customers'].map(n => `src/js/data/${n}.js`);
const ctx = vm.createContext({ I18N: {} });
vm.runInContext(langFiles.map(read).join('\n'), ctx);
const exposed = vm.runInContext(`${dataFiles.map(read).join('\n')}
({ BOTTLES, RECIPES, LEVELS, UPGRADES_POOL, CUSTOMER_TYPES })`, vm.createContext({ t: k => k }));
const langs = ctx.I18N;
const errors = [];
const vars = s => [...String(s).matchAll(/\{(\w+)\}/g)].map(m => m[1]).sort().join(',');

// 2) Claves usadas en JS (t('...')) y en HTML (data-i18n*)
const used = new Map();
const addUse = (key, where) => used.set(key, (used.get(key) || []).concat(where));
for (const f of walk('src/js').filter(f => f.endsWith('.js') && !f.includes('/i18n/'))) {
  read(f).split('\n').forEach((line, i) => {
    for (const m of line.matchAll(/\bt\(\s*['"`]([\w.]+)['"`]/g)) addUse(m[1], `${f}:${i + 1}`);
  });
}
// claves compuestas (gameover.tip1..6)
for (let i = 1; i <= 6; i++) addUse(`gameover.tip${i}`, 'src/js/game/flow.js');
read('index.html').split('\n').forEach((line, i) => {
  for (const m of line.matchAll(/data-i18n(?:-html)?="([\w.]+)"/g)) addUse(m[1], `index.html:${i + 1}`);
  for (const m of line.matchAll(/data-i18n-attr="([^"]+)"/g))
    for (const pair of m[1].split(';')) addUse(pair.split(':')[1].trim(), `index.html:${i + 1}`);
});

const es = langs.es.ui;
for (const [key, where] of used) if (es[key] === undefined) errors.push(`Falta en es: "${key}" (usada en ${where[0]})`);

// 3) Cada idioma debe tener las mismas claves y variables que es
for (const [code, pack] of Object.entries(langs)) {
  if (code === 'es') continue;
  for (const key of Object.keys(es)) {
    if (pack.ui[key] === undefined) errors.push(`[${code}] falta la clave "${key}"`);
    else if (vars(pack.ui[key]) !== vars(es[key])) errors.push(`[${code}] variables distintas en "${key}": {${vars(es[key])}} vs {${vars(pack.ui[key])}}`);
  }
  for (const key of Object.keys(pack.ui)) if (es[key] === undefined) errors.push(`[${code}] clave sobrante "${key}"`);

  // 4) Datos: ids validos y campos conocidos
  const groups = {
    ingredients: [exposed.BOTTLES, ['name', 'short']], recipes: [exposed.RECIPES, ['name', 'desc']],
    levels: [exposed.LEVELS, ['name', 'tip']], upgrades: [exposed.UPGRADES_POOL, ['title', 'desc', 'tag']],
    customers: [exposed.CUSTOMER_TYPES, ['label', 'names', 'blurb', 'greet', 'thanks', 'angry']]
  };
  for (const [g, [list, fields]] of Object.entries(groups)) {
    const ids = list.map((x, i) => x.id !== undefined ? String(x.id) : String(i + 1));
    const tr = (pack.data || {})[g] || {};
    for (const id of ids) {
      if (!tr[id]) { errors.push(`[${code}] data.${g}: falta "${id}"`); continue; }
      for (const f of fields.filter(f => f !== 'names')) {
        if (tr[id][f] === undefined) errors.push(`[${code}] data.${g}.${id}: falta "${f}"`);
      }
      const item = list[ids.indexOf(id)];
      for (const f of ['greet', 'thanks', 'angry']) {
        if (item[f] && tr[id][f] && item[f].length !== tr[id][f].length)
          errors.push(`[${code}] data.${g}.${id}.${f}: ${tr[id][f].length} frases, el original tiene ${item[f].length}`);
      }
    }
    for (const id of Object.keys(tr)) if (!ids.includes(id)) errors.push(`[${code}] data.${g}: id desconocido "${id}"`);
  }
  // letras de ingredientes unicas
  const shorts = Object.values((pack.data.ingredients) || {}).map(x => x.short);
  if (new Set(shorts).size !== shorts.length) errors.push(`[${code}] letras de ingredientes repetidas: ${shorts}`);
}

console.log(`Idiomas: ${Object.keys(langs).join(', ')} · claves es: ${Object.keys(es).length} · claves usadas: ${used.size}`);
if (errors.length) { console.error(errors.join('\n')); process.exit(1); }
console.log('i18n OK');
