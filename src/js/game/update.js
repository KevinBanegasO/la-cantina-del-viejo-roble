/**
 * ============================================================================
 * 9. BUCLE DE ACTUALIZACIÓN (UPDATE)
 * ============================================================================
 */
function update(dt) {
  if (state.screen !== 'PLAYING' || modal) return;

  // Temporizador de la noche
  if (settings.noClock) {
    if (state.levelMoney >= state.quota) {
      finishNight();
      return;
    }
  } else {
    const before = state.timeLeft;
    state.timeLeft -= dt;
    for (const mark of [30, 10]) {
      if (before > mark && state.timeLeft <= mark) announce(t('announce.timeLeft', { n: mark }));
    }
  }
  if (state.timeLeft <= 0) {
    state.timeLeft = 0;
    if (state.levelMoney >= state.quota) {
      finishNight();
    } else {
      triggerGameOver(t('gameover.quota', { n: state.night, money: state.levelMoney, quota: state.quota }));
    }
    return;
  }

  if (state.shakeTimer > 0) state.shakeTimer -= dt;

  // Movimiento del jugador (Teclado o Autopilot por clic)
  const p = state.player;
  const speed = p.baseSpeed * p.speedMult;
  let vx = 0;
  let vy = 0;

  if (keys['KeyW'] || keys['ArrowUp']) vy -= 1;
  if (keys['KeyS'] || keys['ArrowDown']) vy += 1;
  if (keys['KeyA'] || keys['ArrowLeft']) vx -= 1;
  if (keys['KeyD'] || keys['ArrowRight']) vx += 1;

  if (vx !== 0 || vy !== 0) {
    const len = Math.hypot(vx, vy);
    vx = (vx / len) * speed;
    vy = (vy / len) * speed;
    p.facing = Math.atan2(vy, vx);
    p.walkBob += dt * 14;
  } else if (p.target) {
    // Navegación inteligente rodeando el mostrador si es necesario
    let waypointX = p.target.x;
    let waypointY = p.target.y;

    // Cruzar el mostrador en dos tramos por el pasillo superior (y: 60 a 160)
    if (!state.modifiers.canCrossCounter && (p.y > 145 || p.target.y > 145)) {
      if (p.target.x > 235 && p.x < 265) {
        waypointX = (p.y > 130 && p.x < 210) ? 185 : 285;
        waypointY = 110;
      } else if (p.target.x < 235 && p.x > 205) {
        waypointX = (p.y > 130 && p.x > 260) ? 285 : 185;
        waypointY = 110;
      }
    }

    const dx = waypointX - p.x;
    const dy = waypointY - p.y;
    const d = Math.hypot(dx, dy);

    if (d > 6) {
      vx = (dx / d) * speed;
      vy = (dy / d) * speed;
      p.facing = Math.atan2(vy, vx);
      p.walkBob += dt * 14;
    } else if (dist(p.x, p.y, p.target.x, p.target.y) <= 10) {
      const callback = p.target.onArrive;
      p.target = null;
      if (callback) callback();
    }
  }

  const nextPos = resolveCollisions(p.x + vx * dt, p.y + vy * dt, p.radius);
  p.x = nextPos.x;
  p.y = nextPos.y;

  // Aparición progresiva de clientes
  state.spawnTimer -= dt;
  if (state.spawnTimer <= 0) {
    spawnCustomerOrGroup();
    const baseInterval = getLevel(state.night).spawn;
    state.spawnTimer = baseInterval + Math.random() * 1.5;
  }

  // Actualizar clientes
  for (let i = state.customers.length - 1; i >= 0; i--) {
    const c = state.customers[i];
    c.bob += dt * 8;
    if (c.say) {
      c.say.t -= dt;
      if (c.say.t <= 0) c.say = null;
    }
    if (c.state === 'SEATED' && !settings.calm) {
      if (c.type.id === 'bardo' && Math.random() < dt * 0.12) {
        state.floatingTexts.push({ x: c.x + 16, y: c.y - 60, text: '♪', color: '#fde68a', life: 1.4 });
      }
      if (c.type.id === 'bruja' && Math.random() < dt * 0.4) spawnParticles(c.x, c.y - 20, '#a3e635', 1);
    }

    if (c.state === 'ENTERING') {
      const dx = c.targetX - c.x;
      const dy = c.targetY - c.y;
      const d = Math.hypot(dx, dy);
      if (d > 4) {
        c.x += (dx / d) * 125 * dt;
        c.y += (dy / d) * 125 * dt;
      } else {
        c.x = c.targetX;
        c.y = c.targetY;
        c.state = 'SEATED';
        const line = say(c, pick(c.type.greet), true).text;
        announce(t('announce.order', { type: c.type.label, customer: c.name, recipe: c.recipe.name, place: placeName(c), ingredients: ingredientNames(c.recipe.ingredients), line }));
      }
    } else if (c.state === 'SEATED') {
      const factor = Number(settings.patience); // 0 = sin límite
      if (factor > 0) c.patience -= (dt * state.modifiers.patienceDecayMult) / factor;
      if (!c.warned && c.patience / c.maxPatience < 0.28) {
        c.warned = true;
        if (!c.say) say(c, pick(c.type.angry));
        announce(t('announce.urgent', { recipe: c.recipe.name, place: placeName(c) }));
      }
      if (c.patience <= 0) {
        c.patience = 0;
        if (c.seatType === 'table' && c.table) {
          startTableBrawl(c.table);
        } else if (c.seatType === 'stool') {
          // Cliente en taburete se marcha enfadado y baja reputación
          if (c.stool) c.stool.occupant = null;
          c.state = 'LEAVING';
          c.angry = true;
          say(c, pick(c.type.angry), true);
          c.targetX = CANVAS_W + 45;
          const penalty = getLevel(state.night).stoolPenalty;
          state.reputation = Math.max(0, state.reputation - penalty);
          sfx.playBrawl();
          addFloatingText(c.x, c.y - 30, t('float.left', { penalty }), '#f87171');
          if (state.reputation <= 0) {
            triggerGameOver(t('gameover.left'));
          }
        }
      }
    } else if (c.state === 'LEAVING') {
      c.x += 160 * dt;
      if (c.x > CANVAS_W + 60) {
        state.customers.splice(i, 1);
      }
    }
  }

  // Actualizar peleas en mesas
  for (const t of state.tables) {
    if (t.brawling) {
      t.brawlTimer += dt;
      if (Math.random() < 0.25) {
        spawnParticles(t.x + (Math.random() * 50 - 25), t.y + (Math.random() * 50 - 25), '#f97316', 1);
      }
    }
  }

  // Actualizar partículas y textos flotantes
  for (let i = state.particles.length - 1; i >= 0; i--) {
    const pt = state.particles[i];
    pt.x += pt.vx * dt;
    pt.y += pt.vy * dt;
    pt.life -= dt;
    if (pt.life <= 0) state.particles.splice(i, 1);
  }

  for (let i = state.floatingTexts.length - 1; i >= 0; i--) {
    const ft = state.floatingTexts[i];
    ft.y -= 28 * dt;
    ft.life -= dt;
    if (ft.life <= 0) state.floatingTexts.splice(i, 1);
  }
}
