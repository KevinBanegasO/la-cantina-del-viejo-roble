function drawParticlesAndTexts() {
  for (const pt of state.particles) {
    ctx.globalAlpha = Math.max(0, pt.life / pt.maxLife);
    ctx.fillStyle = pt.color;
    ctx.beginPath();
    ctx.arc(pt.x, pt.y, pt.size, 0, Math.PI * 2);
    ctx.fill();
  }
  ctx.globalAlpha = 1;

  for (const ft of state.floatingTexts) {
    ctx.globalAlpha = Math.max(0, Math.min(1, ft.life * 1.4));
    ctx.font = font(14, true);
    ctx.textAlign = 'center';
    ctx.fillStyle = '#000';
    ctx.fillText(ft.text, ft.x + 1, ft.y + 1);
    ctx.fillStyle = ft.color;
    ctx.fillText(ft.text, ft.x, ft.y);
  }
  ctx.globalAlpha = 1;
}

function drawTopHUD() {
  // Barra superior discreta (y: 0..56) con estadísticas y las 5 recetas
  ctx.fillStyle = '#170d06';
  ctx.fillRect(0, 0, CANVAS_W, 56);
  ctx.fillStyle = '#5c381c';
  ctx.fillRect(0, 54, CANVAS_W, 2);

  // Bloque izquierdo: Noche, Tiempo, Dinero/Cuota, Reputación
  ctx.textAlign = 'left';
  ctx.textBaseline = 'middle';
  ctx.font = font(13, true);

  ctx.fillStyle = '#fbbf24';
  ctx.fillText(`🌙 Noche ${state.night}`, 14, 18);

  const timeColor = state.timeLeft <= 10 ? '#ef4444' : '#f8fafc';
  ctx.fillStyle = timeColor;
  ctx.fillText(settings.noClock ? '⏱️ Sin reloj' : `⏱️ ${Math.ceil(state.timeLeft)}s`, 105, 18, 90);

  const moneyColor = state.levelMoney >= state.quota ? '#4ade80' : '#fde047';
  ctx.fillStyle = moneyColor;
  ctx.fillText(`💰 $${state.levelMoney}/$${state.quota}`, 14, 39);

  const repColor = state.reputation > 40 ? '#38bdf8' : '#ef4444';
  ctx.fillStyle = repColor;
  ctx.fillText(`⭐ ${state.reputation}%`, 122, 39);

  // Bloque central: los 4 pedidos más urgentes
  const orders = waitingCustomers().slice(0, 4);
  let rx = 200;
  const rw = 165;
  if (orders.length === 0) {
    ctx.fillStyle = '#b99d7e';
    ctx.fillText('Sin pedidos pendientes · pulsa R para ver el recetario', rx + 10, 28);
  }
  for (const c of orders) {
    const r = c.recipe;
    const ratio = Math.max(0, c.patience / c.maxPatience);
    ctx.fillStyle = '#29170c';
    roundRect(ctx, rx, 5, rw - 6, 46, 7, true, false);
    ctx.strokeStyle = ratio < 0.28 ? '#ef4444' : '#633c1e';
    ctx.lineWidth = 1.2;
    roundRect(ctx, rx, 5, rw - 6, 46, 7, false, true);

    ctx.font = font(13);
    ctx.fillStyle = '#fff';
    ctx.fillText(r.icon, rx + 7, 17);
    ctx.fillStyle = '#f5e6d3';
    ctx.font = font(10.5, true);
    ctx.fillText(r.name, rx + 27, 17, rw - 40);

    // Ingredientes y dónde está el cliente
    ctx.font = font(12);
    ctx.fillStyle = '#fff';
    ctx.fillText(r.ingredients.map(id => BOTTLES.find(b => b.id === id).icon).join(' '), rx + 8, 33);
    ctx.fillStyle = '#b99d7e';
    ctx.font = font(10, true);
    ctx.fillText(c.seatType === 'stool' ? 'Barra' : `Mesa ${state.tables.indexOf(c.table) + 1}`, rx + rw - 48, 34);

    ctx.fillStyle = ratio < 0.28 ? '#ef4444' : ratio < 0.55 ? '#facc15' : '#22c55e';
    ctx.fillRect(rx + 8, 44, (rw - 22) * ratio, 3);

    rx += rw;
  }

  // Botón derecho: Campana de Calma (si el jugador la desbloqueó)
  if (state.bellCharges > 0) {
    ctx.fillStyle = '#78350f';
    roundRect(ctx, 868, 9, 120, 38, 8, true, false);
    ctx.strokeStyle = '#fbbf24';
    ctx.lineWidth = 1.5;
    roundRect(ctx, 868, 9, 120, 38, 8, false, true);

    ctx.fillStyle = '#fef08a';
    ctx.font = font(12, true);
    ctx.textAlign = 'center';
    ctx.fillText(`🔔 Calma (${state.bellCharges}) [Q]`, 928, 28);
  }
}
