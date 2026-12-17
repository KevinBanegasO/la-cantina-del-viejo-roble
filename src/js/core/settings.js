/**
 * AJUSTES Y ACCESIBILIDAD (guardados en el navegador)
 */
const SETTINGS_KEY = 'cantina_ajustes';
const reducedMotion = !!(window.matchMedia && matchMedia('(prefers-reduced-motion: reduce)').matches);
const moreContrast = !!(window.matchMedia && matchMedia('(prefers-contrast: more)').matches);
const DEFAULT_SETTINGS = {
  textScale: '1', contrast: moreContrast, letters: true, alwaysHints: false, calm: reducedMotion,
  volume: 100, music: true, ambience: true, captions: false, panel: false, shortcuts: true, patience: '1', noClock: false,
  lang: detectLang()
};

function loadSettings() {
  try {
    return { ...DEFAULT_SETTINGS, ...JSON.parse(localStorage.getItem(SETTINGS_KEY)) };
  } catch (e) {
    return { ...DEFAULT_SETTINGS };
  }
}

const settings = loadSettings();
currentLang = I18N[settings.lang] ? settings.lang : DEFAULT_LANG;

let captionTimer = null;
function showCaption(text) {
  if (!settings.captions) return;
  const el = document.getElementById('captions');
  el.textContent = `[${text}]`;
  clearTimeout(captionTimer);
  captionTimer = setTimeout(() => { el.textContent = ''; }, 2500);
}

// Mensajes para lectores de pantalla
function announce(text) {
  const log = document.getElementById('announcer');
  const line = document.createElement('div');
  line.textContent = text.replace(/[\p{Extended_Pictographic}\uFE0F]/gu, '').trim();
  log.appendChild(line);
  while (log.children.length > 6) log.firstChild.remove();
}

function font(px, bold = false) {
  const scale = Math.min(1.25, Number(settings.textScale));
  return `${bold ? 'bold ' : ''}${px * scale}px sans-serif`;
}
