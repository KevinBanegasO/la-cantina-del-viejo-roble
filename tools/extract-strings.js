// Inventario aproximado de textos visibles en espanol, para traduccion.
// Uso: node tools/extract-strings.js  ->  escribe docs/textos.csv  (archivo,linea,texto)
// Es una busqueda por patrones: puede traer algo de ruido y perderse textos armados con variables.
const fs = require('fs');
const path = require('path');
const root = path.join(__dirname, '..');
const rows = [];
const looksSpanish = s => /[áéíóúñÁÉÍÓÚÑ¡¿]/.test(s) || (/\s/.test(s) && /[a-záéíóúñ]{3,}/i.test(s));
const skip = s => /^(#|rgba?\(|\d+(\.\d+)?px|bold |italic |[\d.]+px )/.test(s) || /^[\w\- .#:>\[\]=,()%]+$/.test(s) && !/[áéíóúñ¡¿]/.test(s) && !/\s[a-z]{4,}/i.test(s);

function walk(dir) {
  return fs.readdirSync(dir, { withFileTypes: true }).flatMap(e =>
    e.isDirectory() ? walk(path.join(dir, e.name)) : [path.join(dir, e.name)]);
}
const targets = [path.join(root, 'index.html'), ...walk(path.join(root, 'src/js'))];
for (const file of targets) {
  const rel = path.relative(root, file).replace(/\\/g, '/');
  fs.readFileSync(file, 'utf8').split('\n').forEach((line, i) => {
    if (/^\s*(\/\/|\*|\/\*)/.test(line)) return;                       // comentarios
    if (file.endsWith('.html')) {
      for (const m of line.matchAll(/>([^<>]*[A-Za-záéíóúñÁÉÍÓÚÑ¡¿][^<>]*)</g)) rows.push([rel, i + 1, m[1].trim()]);
      for (const m of line.matchAll(/(?:aria-label|title)="([^"]+)"/g)) rows.push([rel, i + 1, m[1]]);
      return;
    }
    for (const m of line.matchAll(/(['"`])((?:\\.|(?!\1).)+)\1/g)) {
      const t = m[2];
      if (t.length >= 3 && looksSpanish(t) && !skip(t)) rows.push([rel, i + 1, t]);
    }
  });
}
const csv = ['archivo,linea,texto', ...rows.filter(r => r[2]).map(r => `${r[0]},${r[1]},"${r[2].replace(/"/g, '""')}"`)].join('\n');
fs.mkdirSync(path.join(root, 'docs'), { recursive: true });
fs.writeFileSync(path.join(root, 'docs/textos.csv'), csv + '\n');
console.log(rows.length + ' textos -> docs/textos.csv');
