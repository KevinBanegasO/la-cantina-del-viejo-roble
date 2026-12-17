const OVERLAYS = ['start', 'intro', 'book', 'help', 'settings', 'pause', 'upgrade', 'victory', 'gameover'];

let screenOverlay = 'start'; // pantalla del juego
let modal = null;            // 'book' o 'settings', por encima de lo demás
let modalReturn = null;      // dónde estaba el foco antes de abrirlo

function showOverlay(name) {
  screenOverlay = name;
  modal = null;
  syncOverlays();
}

// Muestra solo la pantalla de arriba, bloquea el resto y mueve el foco
function syncOverlays(focusTarget = null) {
  const top = modal || screenOverlay;
  OVERLAYS.forEach(id => {
    const el = document.getElementById(`${id}-screen`);
    el.classList.toggle('hidden', id !== top);
  });
  for (const el of document.querySelectorAll('#gameCanvas, #hud-buttons, #action-panel')) {
    el.inert = !!top;
  }
  for (const k in keys) keys[k] = false;
  const target = focusTarget
    || (top ? document.querySelector(`#${top}-screen h1`) : canvas);
  target.focus({ preventScroll: true });
}

function openModal(name) {
  if (modal === name) return;
  if (!modal) modalReturn = document.activeElement;
  if (name === 'book') buildRecipeBook();
  modal = name;
  syncOverlays();
}

function closeModal() {
  if (!modal) return;
  modal = null;
  const back = modalReturn && modalReturn.isConnected && modalReturn !== document.body ? modalReturn : null;
  syncOverlays();
  if (back) back.focus({ preventScroll: true });
}

// Progreso guardado en el navegador: noche más alta alcanzada y estrellas
const SAVE_KEY = 'cantina_viejo_roble';

function loadProgress() {
  try {
    const d = JSON.parse(localStorage.getItem(SAVE_KEY));
    if (d && d.unlocked) return { unlocked: d.unlocked, stars: d.stars || {} };
  } catch (e) { /* sin guardado disponible */ }
  return { unlocked: 1, stars: {} };
}

const progress = loadProgress();

function saveProgress() {
  try { localStorage.setItem(SAVE_KEY, JSON.stringify(progress)); } catch (e) { /* ignorar */ }
}

function starsFor(money, quota) {
  if (money >= quota * 1.6) return 3;
  if (money >= quota * 1.3) return 2;
  return 1;
}

function goToMenu() {
  state.screen = 'START';
  state.night = 1;
  initEntitiesForNight();
  buildLevelButtons();
  showOverlay('start');
}

function startNewGame(level = 1) {
  sfx.init();
  state.money = 0;
  state.totalServed = 0;
  state.bellCharges = 0;
  state.modifiers = {
    patienceDecayMult: 1.0,
    canCrossCounter: false,
    tipMult: 1.0
  };
  state.player.speedMult = 1.0;
  state.player.maxHands = 2;
  openIntro(level);
}

function openIntro(level) {
  state.night = level;
  initEntitiesForNight();
  state.screen = 'INTRO';

  // Copia para poder reintentar la noche con las mismas mejoras
  state.snapshot = {
    money: state.money,
    totalServed: state.totalServed,
    bellCharges: state.bellCharges,
    modifiers: { ...state.modifiers },
    speedMult: state.player.speedMult,
    maxHands: state.player.maxHands
  };

  const lv = getLevel(level);
  document.getElementById('intro-title').textContent = `🌙 Noche ${level}: ${lv.name}`;
  document.getElementById('intro-subtitle').textContent = lv.tip;
  document.getElementById('intro-stats').innerHTML =
    `⏳ Paciencia: <b>${lv.patience}s</b> &nbsp; ⏱️ Duración: <b>${lv.time}s</b> &nbsp; 💰 Cuota: <b>$${lv.quota}</b>`;

  const list = document.getElementById('intro-recipes');
  list.innerHTML = '';
  RECIPES.filter(r => r.level === level).forEach(r => {
    const pill = document.createElement('div');
    pill.className = 'recipe-pill';
    pill.innerHTML = `<b>¡Nueva! ${r.icon} ${r.name}:</b> <span>${ingredientText(r)}</span> <b style="color:#fbbf24;">($${r.price})</b>`;
    list.appendChild(pill);
  });

  CUSTOMER_TYPES.filter(t => t.level === level).forEach(t => {
    const pill = document.createElement('div');
    pill.className = 'recipe-pill';
    pill.innerHTML = `<b>${t.icon} Llega: ${t.label}</b> <span>${t.blurb}</span>`;
    list.appendChild(pill);
  });

  showOverlay('intro');
}

function beginNight() {
  sfx.init();
  sfx.startAmbience();
  sfx.playBell(1080);
  state.screen = 'PLAYING';
  showOverlay(null);
}

function retryNight() {
  const s = state.snapshot;
  state.money = s.money;
  state.totalServed = s.totalServed;
  state.bellCharges = s.bellCharges;
  state.modifiers = { ...s.modifiers };
  state.player.speedMult = s.speedMult;
  state.player.maxHands = s.maxHands;
  openIntro(state.night);
}

function finishNight() {
  const stars = starsFor(state.levelMoney, state.quota);
  if (state.night <= LEVELS.length) {
    progress.stars[state.night] = Math.max(stars, progress.stars[state.night] || 0);
    progress.unlocked = Math.max(progress.unlocked, Math.min(LEVELS.length, state.night + 1));
    saveProgress();
  }

  if (state.night === LEVELS.length) {
    state.screen = 'VICTORY';
    sfx.playBell(1500);
    const totalStars = Object.values(progress.stars).reduce((a, b) => a + b, 0);
    document.getElementById('victory-text').textContent =
      `¡Superaste las ${LEVELS.length} noches! La Cantina del Viejo Roble ya es una leyenda.`;
    document.getElementById('victory-stats').innerHTML = [
      ['🌙 Noches superadas', LEVELS.length],
      ['⭐ Estrellas conseguidas', `${totalStars} de ${LEVELS.length * 3}`],
      ['🍹 Tragos servidos', state.totalServed],
      ['🪙 Oro acumulado', `$${state.money}`]
    ].map(([label, value]) => `<dt>${label}</dt><dd>${value}</dd>`).join('');
    showOverlay('victory');
  } else {
    openUpgradeScreen();
  }
}

function openUpgradeScreen() {
  state.screen = 'UPGRADE';
  sfx.playBell(1320);
  const container = document.getElementById('cards-container');
  container.innerHTML = '';

  const stars = '⭐'.repeat(starsFor(state.levelMoney, state.quota));
  document.getElementById('upgrade-title').textContent = `🌙 ¡Noche ${state.night} Completada! ${stars}`;
  document.getElementById('upgrade-subtitle').textContent =
    `Recaudado: $${state.levelMoney} / Cuota: $${state.quota} — Elige 1 mejora para la Noche ${state.night + 1}`;

  // Filtrar mejoras disponibles y elegir 3 aleatorias
  const available = UPGRADES_POOL.filter(u => !u.canAppear || u.canAppear(state));
  const shuffled = [...available].sort(() => Math.random() - 0.5).slice(0, 3);

  shuffled.forEach(upg => {
    const card = document.createElement('button');
    card.type = 'button';
    card.className = 'upgrade-card';
    card.innerHTML = `
          <span>
            <span class="upgrade-icon" aria-hidden="true">${upg.icon}</span>
            <span class="upgrade-title">${upg.title}</span>
            <span class="upgrade-desc">${upg.desc}</span>
          </span>
          <span class="upgrade-badge">${upg.tag}</span>
        `;
    card.onclick = () => {
      upg.apply(state);
      openIntro(state.night + 1);
    };
    container.appendChild(card);
  });

  showOverlay('upgrade');
}

function triggerGameOver(reason) {
  state.screen = 'GAMEOVER';
  sfx.playBrawl();
  document.getElementById('gameover-reason').textContent = reason;
  const rows = [
    ['🌙 Noche en que caíste', state.night],
    ['💰 Recaudado esta noche', `$${state.levelMoney} de $${state.quota}`],
    ['🍹 Tragos servidos', state.totalServed],
    ['🪙 Oro acumulado', `$${state.money}`]
  ];
  document.getElementById('gameover-stats').innerHTML =
    rows.map(([label, value]) => `<dt>${label}</dt><dd>${value}</dd>`).join('');
  const tips = [
    'Consejo: toma los pedidos con el anillo en rojo primero.',
    'Consejo: lleva dos vasos a la vez para ahorrar viajes.',
    'Consejo: una mesa en pelea no paga; límpiala antes de que crezca el problema.',
    'Consejo: el recetario (R) muestra todos los ingredientes.',
    'Consejo: las mejoras de Hielo Eterno y Botas Rápidas dan más margen.',
    'Consejo: en Ajustes puedes dar más paciencia a los clientes.'
  ];
  document.getElementById('gameover-tip').textContent = pick(tips);
  showOverlay('gameover');
}
