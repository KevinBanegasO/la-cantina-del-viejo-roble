function ingredientText(recipe) {
  return recipe.ingredients
    .map(id => BOTTLES.find(b => b.id === id))
    .map(b => `${b.icon}${b.name}`)
    .join(' + ');
}

function buildRecipeBook() {
  // En el menú se muestra lo desbloqueado hasta ahora; en partida, lo de la noche actual
  const known = state.screen === 'START' ? progress.unlocked : state.night;
  const container = document.getElementById('recipe-book');
  container.innerHTML = '';
  RECIPES.forEach(r => {
    const locked = r.level > known;
    const card = document.createElement('div');
    card.className = 'recipe-card' + (locked ? ' locked' : r.level === known && known > 1 ? ' fresh' : '');
    card.innerHTML = locked
      ? `<h3><span>🔒 ???</span></h3><em>${t('book.locked', { n: r.level })}</em>`
      : `<h3><span>${r.icon} ${r.name}</span><span>$${r.price}</span></h3><em>${r.desc}</em>${ingredientText(r)}`;
    container.appendChild(card);
  });
}

function togglePause() {
  if (state.screen === 'PLAYING') {
    state.screen = 'PAUSED';
    showOverlay('pause');
  } else if (state.screen === 'PAUSED') {
    state.screen = 'PLAYING';
    showOverlay(null);
  }
}

// Menú principal: fichas de noche (bloqueadas o disponibles) y texto del botón principal
function buildLevelButtons() {
  const grid = document.getElementById('level-grid');
  grid.innerHTML = '';
  LEVELS.forEach((lv, i) => {
    const n = i + 1;
    const btn = document.createElement('button');
    btn.type = 'button';
    btn.className = 'token';
    btn.disabled = n > progress.unlocked;
    const stars = progress.stars[n] || 0;
    // Ojo: url() dentro de una variable CSS se resuelve respecto a src/css/styles.css, no a index.html
    btn.style.setProperty('--img', `url(../../assets/ui/${btn.disabled ? 'bloqueada' : 'ficha'}${n}.png)`);
    btn.innerHTML = btn.disabled ? ''
      : `<span class="num">${n}</span><span class="stars" aria-hidden="true">${'★'.repeat(stars)}${'☆'.repeat(3 - stars)}</span>`;
    btn.title = btn.disabled ? t('token.locked.title', { n }) : t('token.title', { n, name: lv.name });
    btn.setAttribute('aria-label', btn.disabled
      ? t('token.locked.aria', { n, prev: n - 1 })
      : t('token.aria', { n, name: lv.name, stars }));
    btn.onclick = () => startNewGame(n);
    grid.appendChild(btn);
  });
  const next = Math.min(progress.unlocked, LEVELS.length);
  document.getElementById('start-btn').textContent =
    progress.unlocked > 1 ? t('menu.continue', { n: next }) : t('menu.start');
}

// Cargar de antemano las imágenes de los botones para que no parpadeen
['placa1', 'placa2', 'placa3'].forEach(p => ['hover', 'pressed'].forEach(st => {
  new Image().src = `assets/ui/${p}_${st}.png`;
}));
['hover', 'pressed'].forEach(st => { new Image().src = `assets/ui/boton_${st}.png`; });

function ingredientNames(ids) {
  return ids.map(id => BOTTLES.find(b => b.id === id).name).join(', ');
}

function placeName(c) {
  return c.seatType === 'stool'
    ? t('place.stool', { n: state.stools.indexOf(c.stool) + 1 })
    : t('place.table', { n: state.tables.indexOf(c.table) + 1 });
}
