// ----- Ajustes -----
function applySettings() {
  document.documentElement.style.fontSize = `${Number(settings.textScale) * 100}%`;
  document.documentElement.style.setProperty('--ts', settings.textScale);
  document.body.classList.toggle('contrast', settings.contrast);
  document.body.classList.toggle('calm', settings.calm);
  document.body.classList.toggle('with-panel', settings.panel);
  applyLanguage();
  document.getElementById('action-panel').classList.toggle('hidden', !settings.panel);
  if (sfx.out) sfx.out.gain.value = settings.volume / 100;
  if (!settings.captions) document.getElementById('captions').textContent = '';

  for (const input of document.querySelectorAll('[data-setting]')) {
    const value = settings[input.dataset.setting];
    if (input.type === 'checkbox') input.checked = value; else input.value = value;
  }
  try { localStorage.setItem(SETTINGS_KEY, JSON.stringify(settings)); } catch (e) { /* ignorar */ }
}

for (const input of document.querySelectorAll('[data-setting]')) {
  input.addEventListener(input.type === 'range' ? 'input' : 'change', () => {
    const key = input.dataset.setting;
    settings[key] = input.type === 'checkbox' ? input.checked
      : input.type === 'range' ? Number(input.value) : input.value;
    applySettings();
    if (key === 'volume') sfx.playBottle(600);
  });
}
