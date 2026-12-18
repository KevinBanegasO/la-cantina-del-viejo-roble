// Exporta los textos de la web (src/js/i18n/*.js) mas los propios de Unity (tools/unity-strings.js) a JSON para Unity.
// Uso: node tools/export-i18n.js  ->  escribe export/i18n_es.json y export/i18n_en.json
// Formato (JsonUtility no lee diccionarios): { code, name, ui: [{k, v}], data: [{k, v, list}] }
//   - ui:   clave plana -> texto. Se quitan emojis y simbolos que la fuente de Unity no dibuja; se conserva <b>.
//   - data: "grupo.id.campo" -> texto, o "list" si el campo es una lista (frases de clientes). Solo lo que el idioma traduce.
// La fuente de verdad sigue siendo es.js / en.js: no edites export/ ni Resources/Data a mano.
const fs = require('fs');
const path = require('path');
const vm = require('vm');

const root = path.join(__dirname, '..');
const read = f => fs.readFileSync(path.join(root, 'src/js/i18n', f), 'utf8');
const I18N = vm.runInNewContext(`const I18N = {};\n${read('es.js')}\n${read('en.js')}\nI18N`);
const extra = require('./unity-strings.js');

// Emojis, selectores de variacion y notas musicales: la fuente por defecto de Unity no los dibuja
const clean = s => s
  .replace(/[\p{Extended_Pictographic}️‍♪♫]/gu, '')
  .replace(/&nbsp;/g, ' ')
  .replace(/[ \t]{2,}/g, ' ')
  .trim();

function flattenData(data) {
  const out = [];
  for (const [group, items] of Object.entries(data || {})) {
    for (const [id, fields] of Object.entries(items)) {
      for (const [field, value] of Object.entries(fields)) {
        const k = `${group}.${id}.${field}`;
        if (Array.isArray(value)) out.push({ k, v: '', list: value.map(clean) });
        else out.push({ k, v: clean(String(value)), list: [] });
      }
    }
  }
  return out;
}

fs.mkdirSync(path.join(root, 'export'), { recursive: true });
for (const code of ['es', 'en']) {
  const pack = I18N[code];
  const ui = { ...pack.ui, ...extra[code] };
  const file = {
    code,
    name: pack.name,
    ui: Object.entries(ui).map(([k, v]) => ({ k, v: clean(String(v)) })),
    data: flattenData(pack.data)
  };
  const name = `i18n_${code}.json`;
  fs.writeFileSync(path.join(root, 'export', name), JSON.stringify(file, null, 2) + '\n');
  console.log(`export/${name}  (${file.ui.length} textos, ${file.data.length} datos)`);
}
