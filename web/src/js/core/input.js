/**
 * ============================================================================
 * 8. CONTROLES DE TECLADO Y CLIC / TOQUE INTELIGENTE
 * ============================================================================
 */
window.addEventListener('keydown', (e) => {
  if (e.ctrlKey || e.metaKey || e.altKey) return;
  const onControl = !!(e.target.closest && e.target.closest('button, input, select'));
  const letter = /^Key/.test(e.code);

  if (e.code === 'Escape' && !e.repeat) {
    if (modal) closeModal(); else togglePause();
    return;
  }
  if (letter && !settings.shortcuts) return;
  if (e.code === 'KeyR' && !e.repeat) { if (modal === 'book') closeModal(); else openModal('book'); return; }
  if (modal) return;
  if (e.code === 'KeyP' && !e.repeat) { togglePause(); return; }
  if (state.screen !== 'PLAYING') return;
  // Sobre un botón, Espacio y flechas conservan su función normal
  if (onControl && !letter) return;

  keys[e.code] = true;

  // Cancelar movimiento automático si el jugador usa teclas direccionales
  if (['KeyW', 'KeyA', 'KeyS', 'KeyD', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'].includes(e.code)) {
    e.preventDefault();
    state.player.target = null;
  }

  if (e.code === 'Space' || e.code === 'KeyE') {
    e.preventDefault();
    interactAtPoint(state.player.x, state.player.y);
  }

  if (e.code === 'KeyQ') {
    activateCalmBell();
  }
});

window.addEventListener('keyup', (e) => {
  keys[e.code] = false;
});

window.addEventListener('blur', () => {
  for (const k in keys) keys[k] = false;
  if (state.screen === 'PLAYING' && !modal) togglePause();
});

function walkTo(target) {
  let x, y;
  if (state.tables.includes(target)) {
    // Punto de aproximación en el lado más cercano al jugador
    const ang = Math.atan2(state.player.y - target.y, state.player.x - target.x);
    x = target.x + Math.cos(ang) * (target.radius + 32);
    y = target.y + Math.sin(ang) * (target.radius + 32);
  } else {
    x = BOTTLES.includes(target) ? 175 : 185;
    y = target.y;
  }
  state.player.target = { x, y, onArrive: () => interactAtPoint(x, y, target) };
}

canvas.addEventListener('pointerdown', (e) => {
  if (state.screen !== 'PLAYING') return;
  sfx.init();

  const rect = canvas.getBoundingClientRect();
  const clickX = ((e.clientX - rect.left) / rect.width) * CANVAS_W;
  const clickY = ((e.clientY - rect.top) / rect.height) * CANVAS_H;

  // Clic en botón HUD de Campana de Calma (x: 875..985, y: 12..46)
  if (state.bellCharges > 0 && clickX >= 870 && clickX <= 990 && clickY >= 10 && clickY <= 48) {
    activateCalmBell();
    return;
  }

  const hit =
    BOTTLES.find(b => dist(clickX, clickY, b.x, b.y) < 34) ||
    (dist(clickX, clickY, TRASH_CAN.x, TRASH_CAN.y) < 32 && TRASH_CAN) ||
    (dist(clickX, clickY, MIXING_GLASS.x, MIXING_GLASS.y) < 30 && MIXING_GLASS) ||
    state.stools.find(s => dist(clickX, clickY, s.x, s.y) < 38) ||
    state.tables.find(t => dist(clickX, clickY, t.x, t.y) < t.radius + 32);
  if (!hit && dist(clickX, clickY, CAT.x, CAT.y) < 30) {
    petCat();
    return;
  }
  if (hit) {
    walkTo(hit);
    return;
  }

  // 6. Caminar libremente al punto clicado
  state.player.target = {
    x: clickX,
    y: clickX > FIREPLACE.x - 20 && clickY < FIREPLACE.y + FIREPLACE.h + 20
      ? FIREPLACE.y + FIREPLACE.h + 24 : clickY,
    onArrive: null
  };
});
