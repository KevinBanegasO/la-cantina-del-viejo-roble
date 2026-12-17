const onClick = (id, fn) => document.getElementById(id).addEventListener('click', fn);

onClick('start-btn', () => startNewGame(Math.min(progress.unlocked, LEVELS.length)));
onClick('start-help-btn', () => openModal('help'));
onClick('help-close-btn', closeModal);
onClick('start-book-btn', () => openModal('book'));
onClick('start-settings-btn', () => openModal('settings'));
onClick('intro-go-btn', beginNight);
onClick('intro-menu-btn', goToMenu);
onClick('book-btn', () => openModal('book'));
onClick('book-close-btn', closeModal);
onClick('settings-btn', () => openModal('settings'));
onClick('settings-close-btn', closeModal);
onClick('pause-btn', togglePause);
onClick('resume-btn', togglePause);
onClick('pause-settings-btn', () => openModal('settings'));
onClick('pause-book-btn', () => openModal('book'));
onClick('pause-menu-btn', () => {
  if (confirm('¿Salir al menú? Se perderá la noche en curso.')) goToMenu();
});
onClick('restart-btn', retryNight);
onClick('gameover-menu-btn', goToMenu);
onClick('endless-btn', openUpgradeScreen);
onClick('victory-menu-btn', goToMenu);
onClick('settings-reset-btn', () => {
  Object.assign(settings, DEFAULT_SETTINGS);
  applySettings();
  announce('Ajustes restablecidos');
});
onClick('progress-reset-btn', () => {
  if (!confirm('¿Borrar las noches desbloqueadas y las estrellas? No se puede deshacer.')) return;
  progress.unlocked = 1;
  progress.stars = {};
  saveProgress();
  buildLevelButtons();
  announce('Progreso borrado');
});
onClick('mute-btn', () => {
  const muted = sfx.toggleMute();
  document.getElementById('mute-btn').textContent = muted ? '🔇 Silencio' : '🔊 Sonido';
});
