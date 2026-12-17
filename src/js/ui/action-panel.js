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

  const orderAt = (list) => list.map(c => c.recipe.name).join(', ') || t('panel.noOrder');
  STOOLS_CONFIG.forEach((_, i) => addPanelButton('serve-buttons', () => state.stools[i], () => {
    const c = state.stools[i].occupant;
    return t('panel.bar', { n: i + 1, order: orderAt(c && c.state === 'SEATED' ? [c] : []) });
  }));
  TABLES_CONFIG.forEach((_, i) => addPanelButton('serve-buttons', () => state.tables[i], () => {
    const tb = state.tables[i];
    if (tb.brawling) return t('panel.tableClean', { n: i + 1 });
    return t('panel.table', { n: i + 1, order: orderAt(tb.chairs.map(ch => ch.occupant).filter(c => c && c.state === 'SEATED')) });
  }));
  addPanelButton('serve-buttons', () => MIXING_GLASS, () => t('panel.glass'));
  addPanelButton('serve-buttons', () => TRASH_CAN, () => t('panel.trash'));
  addPanelButton('serve-buttons', null,
    () => (state.bellCharges > 0 ? t('panel.bell', { n: state.bellCharges }) : null),
    activateCalmBell);
}

function describeGlass(ingredients) {
  const drink = identifyDrink(ingredients);
  return drink ? drink.name : t('panel.mix', { ingredients: ingredientNames(ingredients) });
}

// Solo cambia lo que cambió, para no perder el foco
function refreshActionPanel() {
  if (!settings.panel) return;
  for (const { btn, getLabel } of panelButtons) {
    const label = getLabel();
    btn.hidden = label === null;
    if (label !== null && btn.textContent !== label) btn.textContent = label;
  }
  const hands = state.player.hands.map(g => describeGlass(g.ingredients)).join(t('panel.and')) || t('panel.nothing');
  const bar = state.counterGlass.ingredients.length
    ? t('panel.onBar', { glass: describeGlass(state.counterGlass.ingredients) }) : '';
  const text = t('panel.holding', { hands, bar });
  const el = document.getElementById('hands-status');
  if (el.textContent !== text) el.textContent = text;
}
