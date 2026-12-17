function drawPerson(x, y, t, mood, seed) {
  ctx.fillStyle = 'rgba(0,0,0,0.4)';
  ctx.beginPath();
  ctx.ellipse(x, y + 15, 15, 5, 0, 0, Math.PI * 2);
  ctx.fill();

  // Ropa
  ctx.fillStyle = t.body;
  ctx.beginPath();
  ctx.ellipse(x, y + 5, 15, 11, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#1e1b18';
  ctx.lineWidth = 2;
  ctx.stroke();
  ctx.strokeStyle = 'rgba(0,0,0,0.35)';
  ctx.lineWidth = 2;
  ctx.beginPath();
  if (t.plaid) {
    ctx.moveTo(x - 6, y + 0); ctx.lineTo(x - 6, y + 14);
    ctx.moveTo(x + 6, y + 0); ctx.lineTo(x + 6, y + 14);
    ctx.moveTo(x - 12, y + 8); ctx.lineTo(x + 12, y + 8);
  } else {
    ctx.moveTo(x - 10, y + 8); ctx.lineTo(x + 10, y + 8);
  }
  ctx.stroke();

  if (t.longHair) {
    ctx.fillStyle = t.hair;
    ctx.beginPath();
    ctx.ellipse(x, y - 3, 12.5, 12, 0, 0, Math.PI * 2);
    ctx.fill();
  }

  // Cabeza
  ctx.fillStyle = t.skin;
  ctx.beginPath();
  ctx.arc(x, y - 6, 10, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#1e1b18';
  ctx.lineWidth = 1.5;
  ctx.stroke();

  if (t.beard === 'full') {
    ctx.fillStyle = t.hair;
    ctx.beginPath();
    ctx.ellipse(x, y + 1.5, 9, 7.5, 0, 0, Math.PI);
    ctx.fill();
  }
  if (t.beard === 'stache') {
    ctx.fillStyle = t.hair;
    ctx.beginPath();
    ctx.ellipse(x - 3.2, y - 2.5, 3.6, 1.8, 0.3, 0, Math.PI * 2);
    ctx.ellipse(x + 3.2, y - 2.5, 3.6, 1.8, -0.3, 0, Math.PI * 2);
    ctx.fill();
  }

  // Ojos y cejas
  const blink = ((animT * 0.8 + seed) % 4) > 3.88 && !settings.calm;
  ctx.strokeStyle = '#1c1917';
  ctx.fillStyle = '#1c1917';
  ctx.lineWidth = 1.4;
  for (const ex of [-3.6, 3.6]) {
    if (blink) {
      ctx.beginPath(); ctx.moveTo(x + ex - 1.6, y - 7); ctx.lineTo(x + ex + 1.6, y - 7); ctx.stroke();
    } else {
      ctx.beginPath(); ctx.arc(x + ex, y - 7, 1.6, 0, Math.PI * 2); ctx.fill();
    }
  }
  if (mood === 'angry') {
    ctx.lineWidth = 1.8;
    ctx.beginPath();
    ctx.moveTo(x - 6.5, y - 11.5); ctx.lineTo(x - 1.5, y - 9);
    ctx.moveTo(x + 6.5, y - 11.5); ctx.lineTo(x + 1.5, y - 9);
    ctx.stroke();
  }
  if (t.glasses) {
    ctx.strokeStyle = '#f8fafc';
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.arc(x - 3.6, y - 7, 3.4, 0, Math.PI * 2);
    ctx.moveTo(x + 7, y - 7);
    ctx.arc(x + 3.6, y - 7, 3.4, 0, Math.PI * 2);
    ctx.stroke();
  }
  if (t.patch) {
    ctx.fillStyle = '#0c0a09';
    ctx.beginPath(); ctx.arc(x - 3.6, y - 7, 3.2, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#0c0a09';
    ctx.lineWidth = 1;
    ctx.beginPath(); ctx.moveTo(x - 9, y - 12); ctx.lineTo(x + 8, y - 3); ctx.stroke();
  }

  // Boca
  ctx.strokeStyle = t.beard === 'full' ? '#fde68a' : '#7c2d12';
  ctx.lineWidth = 1.5;
  ctx.beginPath();
  if (mood === 'happy') ctx.arc(x, y - 3.5, 3.4, 0.15 * Math.PI, 0.85 * Math.PI);
  else if (mood === 'angry') ctx.arc(x, y + 0.5, 3, 1.15 * Math.PI, 1.85 * Math.PI);
  else { ctx.moveTo(x - 2.5, y - 0.5); ctx.lineTo(x + 2.5, y - 0.5); }
  ctx.stroke();

  // Sombreros
  ctx.strokeStyle = '#1e1b18';
  ctx.lineWidth = 1.5;
  ctx.fillStyle = t.hatColor || '#444';
  switch (t.hat) {
    case 'helm':
      ctx.fillStyle = '#9ca3af';
      ctx.beginPath(); ctx.arc(x, y - 8, 10.8, Math.PI, 0); ctx.closePath(); ctx.fill(); ctx.stroke();
      ctx.fillStyle = '#e5e7eb';
      ctx.fillRect(x - 1.5, y - 18, 3, 9);
      break;
    case 'feather':
      ctx.beginPath(); ctx.arc(x, y - 8, 10.8, Math.PI, 0); ctx.closePath(); ctx.fill(); ctx.stroke();
      ctx.strokeStyle = '#f43f5e';
      ctx.lineWidth = 2.5;
      ctx.beginPath(); ctx.moveTo(x + 5, y - 15); ctx.quadraticCurveTo(x + 16, y - 20, x + 12, y - 31); ctx.stroke();
      break;
    case 'witch':
      ctx.beginPath(); ctx.ellipse(x, y - 12, 14, 4, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      ctx.beginPath(); ctx.moveTo(x - 8, y - 12); ctx.lineTo(x + 4, y - 37); ctx.lineTo(x + 8, y - 12); ctx.closePath(); ctx.fill(); ctx.stroke();
      ctx.fillStyle = '#fbbf24';
      ctx.fillRect(x - 8, y - 16, 16, 3);
      break;
    case 'cap':
      ctx.beginPath(); ctx.arc(x, y - 8, 10.8, Math.PI, 0); ctx.closePath(); ctx.fill(); ctx.stroke();
      ctx.beginPath(); ctx.ellipse(x, y - 8, 11, 3, 0, 0, Math.PI); ctx.fill(); ctx.stroke();
      break;
    case 'tricorn':
      ctx.fillStyle = '#111827';
      ctx.beginPath(); ctx.moveTo(x - 15, y - 8); ctx.lineTo(x, y - 24); ctx.lineTo(x + 15, y - 8);
      ctx.quadraticCurveTo(x, y - 13, x - 15, y - 8); ctx.closePath(); ctx.fill();
      ctx.strokeStyle = '#fbbf24'; ctx.stroke();
      break;
    case 'merchant':
      ctx.fillStyle = '#14532d';
      ctx.beginPath(); ctx.ellipse(x, y - 12, 12, 3.5, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      ctx.fillRect(x - 7, y - 27, 14, 15); ctx.strokeRect(x - 7, y - 27, 14, 15);
      ctx.fillStyle = '#fbbf24';
      ctx.fillRect(x - 7, y - 18, 14, 3);
      break;
    case 'bun':
      ctx.fillStyle = t.hair;
      ctx.beginPath(); ctx.arc(x, y - 8, 10.5, Math.PI, 0); ctx.closePath(); ctx.fill();
      ctx.beginPath(); ctx.arc(x, y - 19, 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      break;
  }
}

function drawSpeech(c) {
  const text = c.say.text;
  ctx.font = font(11, true);
  const w = Math.min(190, ctx.measureText(text).width + 16);
  const side = c.x > 740 ? -1 : 1;
  const bx = side > 0 ? c.x + 22 : c.x - 22 - w;
  const by = Math.max(60, c.y - 44);
  ctx.globalAlpha = Math.min(1, c.say.t * 2);
  ctx.fillStyle = settings.contrast ? '#000' : '#fff7ea';
  roundRect(ctx, bx, by, w, 22, 8, true, false);
  ctx.strokeStyle = settings.contrast ? '#fff' : c.type.body;
  ctx.lineWidth = 2;
  roundRect(ctx, bx, by, w, 22, 8, false, true);
  ctx.fillStyle = settings.contrast ? '#fff' : '#2a180d';
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText(text, bx + w / 2, by + 11, w - 10);
  ctx.globalAlpha = 1;
}

function drawCustomers() {
  for (const c of state.customers) {
    const ratio = Math.max(0, c.patience / c.maxPatience);
    const seated = c.state === 'SEATED';
    const bounce = !settings.calm && !seated ? Math.sin(c.bob) * 3 : 0;
    const shake = seated && ratio < 0.28 && !settings.calm ? Math.sin(animT * 40) * 1.2 : 0;
    const mood = c.angry ? 'angry' : !seated || ratio > 0.55 ? 'happy' : ratio > 0.28 ? 'flat' : 'angry';
    drawPerson(c.x + shake, c.y + bounce, c.type, mood, c.seed);

    // Burbuja con pedido y anillo de paciencia cuando está sentado
    if (seated) {
      drawOrderBubble(c.x, c.y - 50, c.recipe, ratio);
      if (settings.alwaysHints || getLevel(state.night).showHints) drawIngredientDots(c.x, c.y + 24, c.recipe);
    }
  }
  for (const c of state.customers) if (c.say) drawSpeech(c);
}

function drawOrderBubble(x, y, recipe, ratio) {
  const r = 19;
  // Fondo de la burbuja
  ctx.fillStyle = '#1f130b';
  ctx.beginPath();
  ctx.arc(x, y, r, 0, Math.PI * 2);
  ctx.fill();

  // Puntero inferior de la burbuja
  ctx.beginPath();
  ctx.moveTo(x - 5, y + r - 2);
  ctx.lineTo(x + 5, y + r - 2);
  ctx.lineTo(x, y + r + 6);
  ctx.closePath();
  ctx.fill();

  // Anillo de paciencia (verde -> amarillo -> rojo)
  let ringColor = '#22c55e';
  if (ratio < 0.55) ringColor = '#facc15';
  if (ratio < 0.28) ringColor = '#ef4444';

  ctx.strokeStyle = '#3f2a1d';
  ctx.lineWidth = 3.5;
  ctx.beginPath();
  ctx.arc(x, y, r, 0, Math.PI * 2);
  ctx.stroke();

  ctx.strokeStyle = ringColor;
  ctx.lineWidth = 3.5;
  ctx.beginPath();
  ctx.arc(x, y, r, -Math.PI / 2, -Math.PI / 2 + Math.PI * 2 * Math.max(0, ratio));
  ctx.stroke();

  // Ícono del trago pedido
  ctx.font = font(18);
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText(recipe.icon, x, y + 1);

  // Aviso de urgencia que no depende del color
  if (ratio < 0.28) {
    ctx.fillStyle = '#fff';
    ctx.beginPath();
    ctx.arc(x + 20, y - 12, 8, 0, Math.PI * 2);
    ctx.fill();
    ctx.fillStyle = '#000';
    ctx.font = font(13, true);
    ctx.fillText('!', x + 20, y - 11);
  }
}

function drawIngredientDot(x, y, id, radius) {
  const b = BOTTLES.find(item => item.id === id);
  ctx.fillStyle = b.color;
  ctx.beginPath();
  ctx.arc(x, y, radius, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#000';
  ctx.lineWidth = 1.2;
  ctx.stroke();
  if (settings.letters) {
    ctx.fillStyle = '#000';
    ctx.font = `bold ${radius + 1}px sans-serif`;
    ctx.textAlign = 'center';
    ctx.textBaseline = 'middle';
    ctx.fillText(b.short, x, y + 0.5);
  }
}

function drawIngredientDots(cx, y, recipe) {
  const radius = settings.letters ? 8 : 4.5;
  const gap = radius * 2 + 1;
  let x = cx - ((recipe.ingredients.length - 1) * gap) / 2;
  for (const id of recipe.ingredients) {
    drawIngredientDot(x, y, id, radius);
    x += gap;
  }
}

function waitingCustomers() {
  return state.customers
    .filter(c => c.state === 'SEATED')
    .sort((a, b) => a.patience - b.patience);
}

// Ayuda de aprendizaje de la primera noche
function drawHint() {
  if (state.night !== 1 || state.screen !== 'PLAYING') return;
  const next = waitingCustomers()[0];
  let text = 'Espera a que se siente el primer cliente…';
  if (next) {
    const ready = state.player.hands.some(g => identifyDrink(g.ingredients) === next.recipe);
    text = ready
      ? `💡 ¡Listo! Haz clic en el cliente que pide ${next.recipe.name}`
      : `💡 Pide ${next.recipe.name}: toma ${ingredientText(next.recipe)}`;
  }
  ctx.font = font(13, true);
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillStyle = 'rgba(20, 11, 6, 0.9)';
  roundRect(ctx, 272, 566, 380, 28, 8, true, false);
  ctx.fillStyle = '#fde68a';
  ctx.fillText(text, 462, 581, 366);
}

function drawPlayer() {
  const p = state.player;
  const bob = settings.calm ? 0 : Math.sin(p.walkBob) * 2.2;

  // Indicador de destino por clic
  if (p.target) {
    ctx.strokeStyle = 'rgba(251, 191, 36, 0.65)';
    ctx.lineWidth = 2;
    ctx.beginPath();
    ctx.arc(p.target.x, p.target.y, 12, 0, Math.PI * 2);
    ctx.stroke();
  }

  const px = p.x, py = p.y + bob;
  const fx = Math.cos(p.facing) * 1.5, fy = Math.sin(p.facing) * 1;
  ctx.fillStyle = 'rgba(0,0,0,0.45)';
  ctx.beginPath();
  ctx.ellipse(px, p.y + 16, 16, 5, 0, 0, Math.PI * 2);
  ctx.fill();

  // Camisa, delantal y manos
  ctx.fillStyle = '#d97706';
  ctx.beginPath();
  ctx.ellipse(px, py + 5, 17, 12, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#fef3c7';
  ctx.lineWidth = 2.5;
  ctx.stroke();
  ctx.fillStyle = '#f5f5f4';
  roundRect(ctx, px - 8, py + 3, 16, 13, 3, true, false);
  ctx.strokeStyle = '#b91c1c';
  ctx.lineWidth = 1.5;
  ctx.beginPath();
  ctx.moveTo(px - 3, py + 4); ctx.lineTo(px - 3, py + 15);
  ctx.moveTo(px + 3, py + 4); ctx.lineTo(px + 3, py + 15);
  ctx.stroke();
  ctx.fillStyle = '#fed7aa';
  ctx.beginPath();
  ctx.arc(px - 17, py + 5, 4, 0, Math.PI * 2);
  ctx.arc(px + 17, py + 5, 4, 0, Math.PI * 2);
  ctx.fill();

  // Cabeza calva con pañuelo rojo y bigote canoso
  ctx.fillStyle = '#fed7aa';
  ctx.beginPath();
  ctx.arc(px, py - 6, 10.5, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#7c2d12';
  ctx.lineWidth = 1.5;
  ctx.stroke();
  ctx.fillStyle = '#b91c1c';
  ctx.beginPath();
  ctx.arc(px, py - 8, 10.8, Math.PI, 0);
  ctx.closePath();
  ctx.fill();
  ctx.beginPath();
  ctx.moveTo(px + 9, py - 11); ctx.lineTo(px + 16, py - 8); ctx.lineTo(px + 10, py - 5);
  ctx.fill();
  ctx.fillStyle = '#1c1917';
  ctx.beginPath();
  ctx.arc(px - 3.5 + fx, py - 6 + fy, 1.6, 0, Math.PI * 2);
  ctx.arc(px + 3.5 + fx, py - 6 + fy, 1.6, 0, Math.PI * 2);
  ctx.fill();
  ctx.fillStyle = '#d6d3d1';
  ctx.beginPath();
  ctx.ellipse(px - 4.5 + fx, py - 1.5 + fy, 5, 2.4, 0.25, 0, Math.PI * 2);
  ctx.ellipse(px + 4.5 + fx, py - 1.5 + fy, 5, 2.4, -0.25, 0, Math.PI * 2);
  ctx.fill();

  // Espacios de inventario visibles sobre el personaje (2 a 4 manos)
  const slotSpacing = 28;
  const totalW = (p.maxHands - 1) * slotSpacing;
  const startX = p.x - totalW / 2;
  const slotY = p.y - 34;

  for (let i = 0; i < p.maxHands; i++) {
    const sx = startX + i * slotSpacing;
    ctx.fillStyle = 'rgba(20, 11, 6, 0.85)';
    ctx.beginPath();
    ctx.arc(sx, slotY, 12, 0, Math.PI * 2);
    ctx.fill();
    ctx.strokeStyle = p.hands[i] ? '#fbbf24' : '#784b26';
    ctx.lineWidth = 1.8;
    ctx.stroke();

    if (p.hands[i]) {
      drawDrinkGlass(sx, slotY, p.hands[i].ingredients, 0.82);
    }
  }
}

function drawDrinkGlass(x, y, ingredients, scale = 1) {
  const matched = identifyDrink(ingredients);
  ctx.save();
  ctx.translate(x, y);
  ctx.scale(scale, scale);

  if (matched) {
    ctx.font = font(18);
    ctx.textAlign = 'center';
    ctx.textBaseline = 'middle';
    ctx.fillText(matched.icon, 0, 1);
  } else {
    // Mezcla parcial: dibujar puntos de colores de los ingredientes actuales
    const offset = ingredients.length === 1 ? 0 : 6;
    ingredients.forEach((ingId, idx) => {
      const angle = (idx * Math.PI * 2) / ingredients.length;
      drawIngredientDot(Math.cos(angle) * offset, Math.sin(angle) * offset, ingId, settings.letters ? 7 : 5);
    });
  }
  ctx.restore();
}
