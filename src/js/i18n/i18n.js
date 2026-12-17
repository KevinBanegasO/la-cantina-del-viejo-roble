/**
 * INTERNACIONALIZACIÓN (i18n)
 *
 * - Cada idioma vive en src/js/i18n/<codigo>.js y rellena I18N.<codigo> = { name, ui, data }.
 * - ui:   textos de interfaz y mensajes, por clave plana ("menu.start"). Usa t('clave', {var: valor}).
 * - data: traducciones de los DATOS del juego (recetas, ingredientes, noches, mejoras, clientes).
 *         El español original vive en src/js/data/*.js; un idioma solo sobreescribe los campos que traduce.
 * - El idioma se elige en Ajustes (settings.lang) y se guarda en el navegador.
 * - Para añadir un idioma: copia en.js, tradúcelo, regístralo en index.html y en el <select> de idioma.
 *   Comprueba con: npm run check-i18n
 */
const I18N = {};
const DEFAULT_LANG = 'es';
let currentLang = DEFAULT_LANG;
let appliedLang = null;

// Idioma por defecto: el del navegador si lo tenemos; si no, español
function detectLang() {
  const nav = String(navigator.language || DEFAULT_LANG).slice(0, 2).toLowerCase();
  return I18N[nav] ? nav : DEFAULT_LANG;
}

// Traduce una clave. Si falta en el idioma actual cae al español; si tampoco existe, devuelve la clave.
// Las variables se escriben {asi} en el texto.
function t(key, vars) {
  const pack = I18N[currentLang];
  let text = pack && pack.ui[key] !== undefined ? pack.ui[key] : I18N[DEFAULT_LANG].ui[key];
  if (text === undefined) return key;
  return vars ? text.replace(/\{(\w+)\}/g, (m, k) => (k in vars ? vars[k] : m)) : text;
}

// Campos de los datos que se traducen. El identificador es item.id (en LEVELS, la posición 1, 2, 3…)
const DATA_TEXT = [
  { group: 'ingredients', list: () => BOTTLES,        fields: ['name', 'short'] },
  { group: 'recipes',     list: () => RECIPES,        fields: ['name', 'desc'] },
  { group: 'levels',      list: () => LEVELS,         fields: ['name', 'tip'] },
  { group: 'upgrades',    list: () => UPGRADES_POOL,  fields: ['title', 'desc', 'tag'] },
  { group: 'customers',   list: () => CUSTOMER_TYPES, fields: ['label', 'names', 'blurb', 'greet', 'thanks', 'angry'] }
];

// Aplica el idioma actual sobre los objetos de datos (restaura el español si falta una traducción)
function localizeData() {
  const pack = (I18N[currentLang] && I18N[currentLang].data) || {};
  for (const { group, list, fields } of DATA_TEXT) {
    list().forEach((item, i) => {
      const key = item.id !== undefined ? item.id : String(i + 1);
      if (!item.__es) item.__es = Object.fromEntries(fields.map(f => [f, item[f]]));
      const over = (pack[group] && pack[group][key]) || {};
      for (const f of fields) item[f] = over[f] !== undefined ? over[f] : item.__es[f];
    });
  }
}

// Traduce el HTML estático:
//   data-i18n="clave"                    -> textContent
//   data-i18n-html="clave"               -> innerHTML (el texto puede llevar <b>)
//   data-i18n-attr="aria-label:clave;title:otra"  -> atributos
function translateDOM() {
  for (const el of document.querySelectorAll('[data-i18n]')) el.textContent = t(el.dataset.i18n);
  for (const el of document.querySelectorAll('[data-i18n-html]')) el.innerHTML = t(el.dataset.i18nHtml);
  for (const el of document.querySelectorAll('[data-i18n-attr]')) {
    for (const pair of el.dataset.i18nAttr.split(';')) {
      const [attr, key] = pair.split(':');
      if (attr && key) el.setAttribute(attr.trim(), t(key.trim()));
    }
  }
}

// Se llama desde applySettings(); solo trabaja cuando el idioma cambió
function applyLanguage() {
  currentLang = I18N[settings.lang] ? settings.lang : DEFAULT_LANG;
  if (appliedLang === currentLang) return;
  appliedLang = currentLang;
  localizeData();
  document.documentElement.lang = currentLang;
  document.title = t('app.title');
  translateDOM();
  document.getElementById('settings-letters-help').textContent =
    t('settings.letters.help', { letters: BOTTLES.map(b => b.short).join(', ') });
  document.getElementById('mute-btn').textContent = sfx.muted ? t('hud.mute.btn') : t('hud.sound.btn');
  buildLevelButtons();
  if (modal === 'book') buildRecipeBook();
}
