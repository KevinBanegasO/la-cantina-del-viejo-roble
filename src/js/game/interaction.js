/**
 * ============================================================================
 * 6. INTERACCIÓN CON BOTELLAS, VASOS, MOSTRADOR, TABURETES Y MESAS
 * ============================================================================
 */
function identifyDrink(ingredients) {
  if (!ingredients || ingredients.length === 0) return null;
  const sorted = [...ingredients].sort().join('+');
  for (const r of RECIPES) {
    const rSorted = [...r.ingredients].sort().join('+');
    if (sorted === rSorted) return r;
  }
  return null;
}

// Solo se añade a un vaso si la mezcla sigue camino a alguna receta conocida
function canAddIngredient(currentList, ingId) {
  if (currentList.includes(ingId)) return false;
  const next = [...currentList, ingId];
  return unlockedRecipes().some(r => next.every(i => r.ingredients.includes(i)));
}

// Ejecuta la acción sobre un objetivo clicado o, con teclado, sobre lo más cercano
function interactAtPoint(px, py, explicitTarget = null) {
  if (explicitTarget) return useTarget(explicitTarget);

  const nearby = [];
  const consider = (target, d, reach) => { if (d < reach) nearby.push({ target, d }); };

  if (px < 178) {
    // Pegado a la estantería
    for (const b of BOTTLES) consider(b, Math.abs(py - b.y), 38);
  }
  consider(TRASH_CAN, dist(px, py, TRASH_CAN.x, TRASH_CAN.y), 60);
  consider(MIXING_GLASS, dist(px, py, MIXING_GLASS.x, MIXING_GLASS.y), 58);
  for (const s of state.stools) consider(s, dist(px, py, s.x, s.y), 125);
  for (const t of state.tables) consider(t, dist(px, py, t.x, t.y), t.radius + 58);

  nearby.sort((a, b) => a.d - b.d);
  return nearby.some(n => useTarget(n.target));
}

function useTarget(target) {
  const p = state.player;

  if (BOTTLES.includes(target)) {
    handleBottlePickup(target);
    return true;
  }

  if (target === TRASH_CAN) {
    if (p.hands.length > 0) {
      p.hands.pop();
      sfx.playTrash();
      addFloatingText(TRASH_CAN.x, TRASH_CAN.y - 20, t('float.discarded'), '#cbd5e1');
      return true;
    }
    if (state.counterGlass.ingredients.length > 0) {
      state.counterGlass.ingredients = [];
      sfx.playTrash();
      addFloatingText(TRASH_CAN.x, TRASH_CAN.y - 20, t('float.emptied'), '#cbd5e1');
      return true;
    }
    return false;
  }

  if (target === MIXING_GLASS) {
    if (state.counterGlass.ingredients.length > 0 && p.hands.length < p.maxHands) {
      p.hands.push({ ingredients: [...state.counterGlass.ingredients] });
      state.counterGlass.ingredients = [];
      sfx.playBottle(660);
      addFloatingText(MIXING_GLASS.x, MIXING_GLASS.y - 22, t('float.picked'), '#fde68a');
      return true;
    }
    if (p.hands.length > 0 && state.counterGlass.ingredients.length === 0) {
      state.counterGlass.ingredients = [...p.hands.pop().ingredients];
      sfx.playBottle(480);
      addFloatingText(MIXING_GLASS.x, MIXING_GLASS.y - 22, t('float.onBar'), '#e2e8f0');
      return true;
    }
    return false;
  }

  if (state.stools.includes(target)) {
    const c = target.occupant;
    return !!(c && c.state === 'SEATED' && tryServeCustomer(c));
  }

  // Mesas: limpiar pelea o servir
  if (target.brawling) {
    target.brawling = false;
    sfx.playBell(880);
    spawnParticles(target.x, target.y, '#4ade80', 14);
    addFloatingText(target.x, target.y - 30, t('float.cleaned'), '#4ade80');
    return true;
  }
  // Primero el cliente con menos paciencia
  const seated = target.chairs
    .map(ch => ch.occupant)
    .filter(c => c && c.state === 'SEATED')
    .sort((a, b) => a.patience - b.patience);
  return seated.some(c => tryServeCustomer(c));
}

function handleBottlePickup(bottle) {
  const p = state.player;
  if (bottle.level > state.night) {
    addFloatingText(p.x + 30, p.y - 38, t('float.locked', { name: bottle.name, level: bottle.level }), '#cbd5e1');
    return;
  }
  sfx.playBottle(bottle.pitch);
  spawnParticles(bottle.x + 15, bottle.y, bottle.color, 7);

  // Si el jugador tiene un vaso en mano con menos de 3 ingredientes y no tiene ese ingrediente, mezclarlo ahí
  if (p.hands.length > 0) {
    const activeGlass = p.hands[p.hands.length - 1];
    if (canAddIngredient(activeGlass.ingredients, bottle.id)) {
      activeGlass.ingredients.push(bottle.id);
      const match = identifyDrink(activeGlass.ingredients);
      addFloatingText(p.x, p.y - 38, match ? t('float.discovered', { name: match.name }) : t('float.added', { name: bottle.name }), bottle.color);
      return;
    }
  }

  // Si tiene espacio libre en las manos, crea un nuevo vaso con ese ingrediente
  if (p.hands.length < p.maxHands) {
    p.hands.push({ ingredients: [bottle.id] });
    const match = identifyDrink([bottle.id]);
    addFloatingText(p.x, p.y - 38, match ? t('float.discovered', { name: match.name }) : t('float.added', { name: bottle.name }), bottle.color);
    return;
  }

  // Si manos llenas, intenta mezclar en el vaso del mostrador
  if (canAddIngredient(state.counterGlass.ingredients, bottle.id)) {
    state.counterGlass.ingredients.push(bottle.id);
    addFloatingText(MIXING_GLASS.x, MIXING_GLASS.y - 25, t('float.addedBar', { name: bottle.name }), bottle.color);
  } else {
    addFloatingText(p.x, p.y - 38, t('float.full'), '#f87171');
  }
}

function tryServeCustomer(customer) {
  const p = state.player;
  const reqId = customer.recipe.id;

  // Buscar en el inventario del jugador un vaso que coincida con la receta pedida
  const handIdx = p.hands.findIndex(glass => {
    const drink = identifyDrink(glass.ingredients);
    return drink && drink.id === reqId;
  });

  if (handIdx !== -1) {
    p.hands.splice(handIdx, 1);
    completeCustomerOrder(customer);
    return true;
  }

  // También permitir servir si el vaso está listo en el mostrador y es un taburete
  if (customer.seatType === 'stool') {
    const barDrink = identifyDrink(state.counterGlass.ingredients);
    if (barDrink && barDrink.id === reqId) {
      state.counterGlass.ingredients = [];
      completeCustomerOrder(customer);
      return true;
    }
  }

  return false;
}

function completeCustomerOrder(customer) {
  const patienceBonus = customer.patience / customer.maxPatience > 0.5 ? 5 : 0;
  const earned = Math.round((customer.recipe.price + patienceBonus) * state.modifiers.tipMult * customer.type.tip);

  state.money += earned;
  state.levelMoney += earned;
  state.totalServed += 1;
  state.reputation = Math.min(100, state.reputation + 2);

  sfx.playCoin();
  say(customer, pick(customer.type.thanks), true);
  spawnParticles(customer.x, customer.y, '#fbbf24', 15);
  addFloatingText(customer.x, customer.y - 32, `+$${earned} ${customer.recipe.icon}`, '#fde047');

  if (customer.stool) customer.stool.occupant = null;
  if (customer.chair) customer.chair.occupant = null;

  customer.state = 'LEAVING';
  customer.targetX = CANVAS_W + 45;
  customer.targetY = customer.y;
}
