/**
 * ============================================================================
 * 5. LÓGICA DE CLIENTES, GRUPOS, PACIENCIA Y PELEAS
 * ============================================================================
 */

function unlockedRecipes() {
  return RECIPES.filter(r => r.level <= state.night);
}


const pick = (list) => list[Math.floor(Math.random() * list.length)];

function pickType() {
  return pick(CUSTOMER_TYPES.filter(t => t.level <= state.night));
}

function say(c, text, voice = false) {
  c.say = { text, t: 2.8 };
  if (voice) sfx.playVoice(c.type.voice);
  return c.say;
}

function petCat() {
  state.catWake = 3;
  sfx.playMeow();
  addFloatingText(CAT.x, CAT.y - 30, '💗 Prrr…', '#f9a8d4');
  spawnParticles(CAT.x, CAT.y - 10, '#f9a8d4', 8);
}

function pickRecipeForNight() {
  const pool = [];
  for (const r of unlockedRecipes()) {
    pool.push(r);
    if (r.level === state.night && state.night > 1) pool.push(r); // las nuevas salen más
  }
  return pool[Math.floor(Math.random() * pool.length)];
}

function spawnCustomerOrGroup() {
  const lv = getLevel(state.night);
  const active = state.customers.filter(c => c.state !== 'LEAVING').length;
  const room = lv.maxCustomers - active;
  if (room <= 0) return;

  // Decidir si entra un cliente solo (taburete) o un grupo de 2-4 (mesa)
  const freeStools = state.stools.filter(s => !s.occupant);
  const freeTables = state.tables.filter(t => !t.brawling && t.chairs.every(c => !c.occupant));

  const preferSolo = Math.random() < 0.45;

  if ((preferSolo || room < 2) && freeStools.length > 0) {
    const stool = freeStools[Math.floor(Math.random() * freeStools.length)];
    createCustomer({
      seatType: 'stool',
      stool,
      targetX: stool.x,
      targetY: stool.y,
      entryY: stool.y + (Math.random() * 40 - 20)
    });
  } else if (freeTables.length > 0 && room >= 2) {
    const table = freeTables[Math.floor(Math.random() * freeTables.length)];
    const wanted = 2 + Math.floor(Math.random() * (lv.maxGroup - 1));
    const groupSize = Math.min(table.seats, wanted, room);
    const chosenChairs = [...table.chairs].sort(() => Math.random() - 0.5).slice(0, groupSize);

    chosenChairs.forEach((chair, idx) => {
      createCustomer({
        seatType: 'table',
        table,
        chair,
        targetX: chair.x,
        targetY: chair.y,
        entryY: table.y + (idx - 1) * 26,
        delay: idx * 0.28
      });
    });
  } else if (freeStools.length > 0) {
    const stool = freeStools[0];
    createCustomer({
      seatType: 'stool',
      stool,
      targetX: stool.x,
      targetY: stool.y,
      entryY: stool.y
    });
  }
}

function createCustomer({ seatType, stool = null, table = null, chair = null, targetX, targetY, entryY, delay = 0 }) {
  const recipe = pickRecipeForNight();
  const type = pickType();
  const maxPatience = getLevel(state.night).patience * type.patience;
  const customer = {
    id: Math.random().toString(36).slice(2),
    x: CANVAS_W + 30 + delay * 90,
    y: Math.max(95, Math.min(545, entryY)),
    targetX,
    targetY,
    seatType,
    stool,
    table,
    chair,
    state: 'ENTERING', // ENTERING, SEATED, LEAVING
    recipe,
    type,
    name: pick(type.names),
    say: null,
    angry: false,
    seed: Math.random() * 4,
    patience: maxPatience,
    maxPatience,
    color: CUSTOMER_COLORS[Math.floor(Math.random() * CUSTOMER_COLORS.length)],
    bob: Math.random() * Math.PI * 2
  };

  if (stool) stool.occupant = customer;
  if (chair) chair.occupant = customer;
  state.customers.push(customer);
}

function startTableBrawl(table) {
  if (table.brawling) return;
  table.brawling = true;
  table.brawlTimer = 0;
  sfx.playBrawl();
  state.shakeTimer = 0.45;

  // Expulsar clientes de esa mesa
  table.chairs.forEach(c => {
    if (c.occupant) {
      c.occupant.state = 'LEAVING';
      c.occupant.angry = true;
      say(c.occupant, pick(c.occupant.type.angry));
      c.occupant.targetX = CANVAS_W + 50;
      c.occupant = null;
    }
  });

  // Penalizar reputación
  const penalty = getLevel(state.night).brawlPenalty;
  state.reputation = Math.max(0, state.reputation - penalty);
  addFloatingText(table.x, table.y - 45, `💥 ¡PELEA! -${penalty}% Rep.`, '#ef4444');
  spawnParticles(table.x, table.y, '#ef4444', 18);

  if (state.reputation <= 0) {
    triggerGameOver('Las peleas en el salón arruinaron la fama de tu cantina.');
  }
}

function activateCalmBell() {
  if (state.bellCharges <= 0 || state.screen !== 'PLAYING') return;
  state.bellCharges -= 1;
  sfx.playBell(1400);

  // Calma peleas y restaura paciencia de todos los clientes
  state.tables.forEach(t => {
    if (t.brawling) {
      t.brawling = false;
      spawnParticles(t.x, t.y, '#fde047', 16);
    }
  });
  state.customers.forEach(c => {
    if (c.state === 'SEATED') {
      c.patience = c.maxPatience;
    }
  });
  addFloatingText(state.player.x, state.player.y - 35, '🔔 ¡Campana de Calma!', '#fde047');
}
