// ----- Botones de acción (alternativa al ratón y al movimiento manual) -----
const panelButtons = [];

function addPanelButton(rowId, getTarget, getLabel, run = null) {
  const btn = document.createElement('button');
  btn.type = 'button';
  btn.className = 'btn-secondary';
  btn.onclick = () => {
    if (state.screen !== 'PLAYING') return;
    sfx.init();
    if (run) run(); else walkTo(getTarget());
  };
  document.getElementById(rowId).appendChild(btn);
  panelButtons.push({ btn, getLabel });
}

function buildActionPanel() {
  BOTTLES.forEach(b => addPanelButton('ingredient-buttons', () => b,
    () => (b.level > state.night ? null : `${b.icon} ${b.name}`)));

  const orderAt = (list) => list.map(c => c.recipe.name).join(', ') || 'sin pedido';
  STOOLS_CONFIG.forEach((_, i) => addPanelButton('serve-buttons', () => state.stools[i], () => {
    const c = state.stools[i].occupant;
    return `Barra ${i + 1}: ${orderAt(c && c.state === 'SEATED' ? [c] : [])}`;
  }));
  TABLES_CONFIG.forEach((_, i) => addPanelButton('serve-buttons', () => state.tables[i], () => {
    const t = state.tables[i];
    if (t.brawling) return `Mesa ${i + 1}: limpiar pelea`;
    return `Mesa ${i + 1}: ${orderAt(t.chairs.map(ch => ch.occupant).filter(c => c && c.state === 'SEATED'))}`;
  }));
  addPanelButton('serve-buttons', () => MIXING_GLASS, () => 'Dejar o tomar vaso de la barra');
  addPanelButton('serve-buttons', () => TRASH_CAN, () => 'Tirar último vaso');
  addPanelButton('serve-buttons', null,
    () => (state.bellCharges > 0 ? `🔔 Campana de calma (${state.bellCharges})` : null),
    activateCalmBell);
}

function describeGlass(ingredients) {
  const drink = identifyDrink(ingredients);
  return drink ? drink.name : `mezcla de ${ingredientNames(ingredients)}`;
}

// Solo cambia lo que cambió, para no perder el foco
function refreshActionPanel() {
  if (!settings.panel) return;
  for (const { btn, getLabel } of panelButtons) {
    const label = getLabel();
    btn.hidden = label === null;
    if (label !== null && btn.textContent !== label) btn.textContent = label;
  }
  const hands = state.player.hands.map(g => describeGlass(g.ingredients)).join(' y ') || 'nada';
  const bar = state.counterGlass.ingredients.length
    ? ` · En la barra: ${describeGlass(state.counterGlass.ingredients)}` : '';
  const text = `Llevas: ${hands}${bar}`;
  const el = document.getElementById('hands-status');
  if (el.textContent !== text) el.textContent = text;
}
