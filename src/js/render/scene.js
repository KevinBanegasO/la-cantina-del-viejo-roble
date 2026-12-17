/**
 * ============================================================================
 * 10. RENDERIZADO ESTÉTICO DE TABERNA CÁLIDA (1000x600)
 * ============================================================================
 */
function render() {
  ctx.save();

  // Temblor sutil de cámara si ocurre una pelea
  if (state.shakeTimer > 0 && !settings.calm) {
    const mag = state.shakeTimer * 12;
    ctx.translate((Math.random() - 0.5) * mag, (Math.random() - 0.5) * mag);
  }

  drawTavernFloor();
  drawRugs();
  drawWall();
  drawFireplace();
  drawCat();
  if (!settings.contrast) drawWarmLights();
  drawLeftShelf();
  drawBarCounter();
  drawStools();
  drawTables();
  drawCustomers();
  drawPlayer();
  drawParticlesAndTexts();
  drawAtmosphere();
  drawHint();
  drawTopHUD();

  ctx.restore();
}

function drawTavernFloor() {
  // Tablones de madera cálida oscura
  ctx.fillStyle = settings.contrast ? '#000' : '#2a180d';
  ctx.fillRect(0, 0, CANVAS_W, CANVAS_H);

  const plankH = 38;
  for (let y = 56; y < CANVAS_H && !settings.contrast; y += plankH) {
    ctx.fillStyle = (Math.floor(y / plankH) % 2 === 0) ? '#311c0f' : '#29170c';
    ctx.fillRect(0, y, CANVAS_W, plankH - 2);
    ctx.fillStyle = '#1b0e07';
    ctx.fillRect(0, y + plankH - 2, CANVAS_W, 2);
  }

  // Zona detrás de la barra (alfombra/tarima de servicio)
  ctx.fillStyle = 'rgba(18, 9, 4, 0.45)';
  ctx.fillRect(145, 56, 70, CANVAS_H - 56);

  // Alfombra acogedora en la entrada derecha
  ctx.fillStyle = '#5c1d18';
  roundRect(ctx, CANVAS_W - 35, 220, 35, 160, 8, true, false);
  ctx.strokeStyle = '#d97706';
  ctx.lineWidth = 2;
  roundRect(ctx, CANVAS_W - 31, 225, 27, 150, 6, false, true);
}

// Parpadeo suave de la luz (quieto si se reduce el movimiento)
function flicker(seed) {
  return settings.calm ? 1 : 1 + Math.sin(animT * 9 + seed) * 0.05 + Math.sin(animT * 23 + seed * 2) * 0.03;
}

function drawWarmLights() {
  const lightSources = [
    { x: 235, y: 340, r: 190, alpha: 0.14 },
    { x: FIREPLACE.x + FIREPLACE.w / 2, y: 110, r: 210, alpha: 0.26 },
    ...[250, 560, 810].map(x => ({ x, y: 72, r: 120, alpha: 0.2 })),
    ...state.tables.map(t => ({ x: t.x, y: t.y, r: 145, alpha: 0.16 }))
  ];

  for (const ls of lightSources) {
    const k = flicker(ls.x);
    const grad = ctx.createRadialGradient(ls.x, ls.y, 10, ls.x, ls.y, ls.r * k);
    grad.addColorStop(0, `rgba(255, 195, 95, ${ls.alpha * k})`);
    grad.addColorStop(1, 'rgba(255, 150, 40, 0)');
    ctx.fillStyle = grad;
    ctx.beginPath();
    ctx.arc(ls.x, ls.y, ls.r * k, 0, Math.PI * 2);
    ctx.fill();
  }
}

// Alfombras bajo cada mesa
function drawRugs() {
  if (settings.contrast) return;
  const palettes = [['#6b1d1d', '#d6a461'], ['#1e3a5f', '#93c5fd'], ['#14532d', '#bbf7d0'], ['#581c87', '#e9d5ff']];
  state.tables.forEach((t, i) => {
    const [base, trim] = palettes[i % palettes.length];
    ctx.fillStyle = 'rgba(0,0,0,0.3)';
    ctx.beginPath();
    ctx.arc(t.x + 3, t.y + 4, 80, 0, Math.PI * 2);
    ctx.fill();
    ctx.fillStyle = base;
    ctx.beginPath();
    ctx.arc(t.x, t.y, 78, 0, Math.PI * 2);
    ctx.fill();
    ctx.strokeStyle = trim;
    ctx.lineWidth = 2;
    ctx.setLineDash([6, 5]);
    ctx.beginPath();
    ctx.arc(t.x, t.y, 70, 0, Math.PI * 2);
    ctx.stroke();
    ctx.setLineDash([]);
  });
}

// Pared del fondo con ventana, letrero, barriles y decoración que cambia por noche
function drawWall() {
  const night = state.night;
  const top = 56;
  ctx.fillStyle = '#3a2113';
  ctx.fillRect(0, top, CANVAS_W, WALL_BOTTOM - top);
  ctx.fillStyle = '#2b180c';
  for (let x = 0; x < CANVAS_W; x += 26) ctx.fillRect(x, top, 2, WALL_BOTTOM - top);
  ctx.fillStyle = '#5c381c';
  ctx.fillRect(0, top, CANVAS_W, 4);
  ctx.fillStyle = '#1b0e07';
  ctx.fillRect(0, WALL_BOTTOM - 4, CANVAS_W, 4);

  // Ventana con luna que crece a lo largo de las noches
  ctx.fillStyle = '#5c381c';
  ctx.fillRect(331, 61, 70, 30);
  ctx.fillStyle = '#0b1230';
  ctx.fillRect(335, 65, 62, 22);
  ctx.fillStyle = '#e2e8f0';
  for (const [sx, sy] of [[342, 70], [352, 82], [384, 69], [390, 80], [372, 85]]) ctx.fillRect(sx, sy, 1.5, 1.5);
  ctx.fillStyle = '#fef9c3';
  ctx.beginPath();
  ctx.arc(366, 76, 7, 0, Math.PI * 2);
  ctx.fill();
  const cut = night <= 2 ? 4 : night <= 4 ? 8 : 0;
  if (cut) {
    ctx.fillStyle = '#0b1230';
    ctx.beginPath();
    ctx.arc(366 + cut, 76 - 1, 7, 0, Math.PI * 2);
    ctx.fill();
  }
  if (night >= 6) { // fuegos artificiales
    const colors = ['#f472b6', '#facc15', '#38bdf8'];
    for (let i = 0; i < 3; i++) {
      const ph = settings.calm ? 0.5 : (animT * 0.7 + i / 3) % 1;
      ctx.strokeStyle = colors[i];
      ctx.lineWidth = 1.5;
      ctx.globalAlpha = 1 - ph;
      const fx = 346 + i * 22, fy = 74 + (i % 2) * 4;
      for (let a = 0; a < 8; a++) {
        const ang = (a / 8) * Math.PI * 2;
        ctx.beginPath();
        ctx.moveTo(fx + Math.cos(ang) * ph * 3, fy + Math.sin(ang) * ph * 3);
        ctx.lineTo(fx + Math.cos(ang) * (ph * 8 + 2), fy + Math.sin(ang) * (ph * 8 + 2));
        ctx.stroke();
      }
    }
    ctx.globalAlpha = 1;
  }
  ctx.strokeStyle = '#5c381c';
  ctx.lineWidth = 2;
  ctx.beginPath();
  ctx.moveTo(366, 65); ctx.lineTo(366, 87);
  ctx.stroke();

  // Letrero colgante
  ctx.strokeStyle = '#a8a29e';
  ctx.lineWidth = 1.5;
  ctx.beginPath();
  ctx.moveTo(615, top + 4); ctx.lineTo(615, 64);
  ctx.moveTo(715, top + 4); ctx.lineTo(715, 64);
  ctx.stroke();
  ctx.fillStyle = '#6b3e21';
  roundRect(ctx, 600, 64, 130, 24, 5, true, false);
  ctx.strokeStyle = '#d6a461';
  ctx.lineWidth = 1.5;
  roundRect(ctx, 600, 64, 130, 24, 5, false, true);
  ctx.fillStyle = '#fde68a';
  ctx.font = font(11, true);
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText(t('scene.sign'), 665, 77, 120);

  // Barriles
  for (const bx of [472, 506]) {
    ctx.fillStyle = '#6b3410';
    roundRect(ctx, bx - 14, 62, 28, 28, 7, true, false);
    ctx.strokeStyle = '#1c1917';
    ctx.lineWidth = 2;
    ctx.beginPath();
    ctx.moveTo(bx - 14, 71); ctx.lineTo(bx + 14, 71);
    ctx.moveTo(bx - 14, 82); ctx.lineTo(bx + 14, 82);
    ctx.stroke();
    ctx.fillStyle = '#d6a461';
    ctx.fillRect(bx - 2, 75, 4, 5);
  }

  // Faroles sobre las mesas y la barra
  for (const lx of [250, 560, 810]) {
    ctx.strokeStyle = '#78716c';
    ctx.lineWidth = 1.5;
    ctx.beginPath();
    ctx.moveTo(lx, top + 4); ctx.lineTo(lx, 64);
    ctx.stroke();
    ctx.fillStyle = '#78350f';
    roundRect(ctx, lx - 8, 64, 16, 18, 4, true, false);
    ctx.fillStyle = `rgba(253, 224, 71, ${0.85 * Math.min(1, flicker(lx))})`;
    roundRect(ctx, lx - 5, 67, 10, 12, 3, true, false);
  }

  if (night >= 4) { // hachas cruzadas
    ctx.strokeStyle = '#78350f';
    ctx.lineWidth = 3;
    ctx.beginPath();
    ctx.moveTo(420, 64); ctx.lineTo(444, 86);
    ctx.moveTo(444, 64); ctx.lineTo(420, 86);
    ctx.stroke();
    ctx.fillStyle = '#cbd5e1';
    ctx.fillRect(416, 62, 9, 6);
    ctx.fillRect(439, 62, 9, 6);
  }

  if (night >= 5) { // tarros de miel y una abeja
    ctx.fillStyle = '#5c381c';
    ctx.fillRect(760, 80, 96, 4);
    for (let i = 0; i < 3; i++) {
      ctx.fillStyle = '#d97706';
      roundRect(ctx, 768 + i * 30, 66, 18, 14, 4, true, false);
      ctx.fillStyle = '#fde68a';
      ctx.fillRect(771 + i * 30, 62, 12, 5);
    }
    const bx = 800 + (settings.calm ? 0 : Math.sin(animT * 2) * 20);
    const by = 70 + (settings.calm ? 0 : Math.sin(animT * 5) * 3);
    ctx.font = font(12);
    ctx.fillText('🐝', bx, by);
  }

  if (night >= 6) { // banderines de fiesta
    const flags = ['#f43f5e', '#facc15', '#38bdf8', '#4ade80', '#c084fc'];
    ctx.strokeStyle = '#d6d3d1';
    ctx.lineWidth = 1;
    ctx.beginPath();
    for (let x = 150; x <= 870; x += 20) {
      const y = top + 8 + Math.sin(((x - 150) / 720) * Math.PI * 6) * 3;
      if (x === 150) ctx.moveTo(x, y); else ctx.lineTo(x, y);
    }
    ctx.stroke();
    for (let x = 160, i = 0; x < 860; x += 40, i++) {
      const y = top + 8 + Math.sin(((x - 150) / 720) * Math.PI * 6) * 3;
      ctx.fillStyle = flags[i % flags.length];
      ctx.beginPath();
      ctx.moveTo(x, y); ctx.lineTo(x + 14, y); ctx.lineTo(x + 7, y + 11);
      ctx.closePath();
      ctx.fill();
    }
  }
}

function drawFireplace() {
  const f = FIREPLACE;
  ctx.fillStyle = '#57534e';
  roundRect(ctx, f.x, f.y, f.w, f.h, 6, true, false);
  ctx.strokeStyle = '#292524';
  ctx.lineWidth = 1.5;
  for (let y = f.y + 12; y < f.y + f.h; y += 12) {
    ctx.beginPath(); ctx.moveTo(f.x, y); ctx.lineTo(f.x + f.w, y); ctx.stroke();
  }
  ctx.fillStyle = '#78350f';
  roundRect(ctx, f.x - 6, f.y, f.w + 12, 10, 3, true, false);
  ctx.fillStyle = '#1c1917';
  roundRect(ctx, f.x + 16, f.y + 26, f.w - 32, f.h - 26, 8, true, false);

  // Troncos y llamas
  ctx.fillStyle = '#5c3a1c';
  roundRect(ctx, f.x + 24, f.y + f.h - 8, 58, 7, 3, true, false);
  const cx = f.x + f.w / 2;
  const flames = [[-14, 26, '#ea580c'], [0, 36, '#f97316'], [14, 24, '#ea580c']];
  flames.forEach(([dx, h, color], i) => {
    const sway = settings.calm ? 0 : Math.sin(animT * 8 + i * 2) * 3;
    const hh = h + (settings.calm ? 0 : Math.sin(animT * 11 + i) * 4);
    ctx.fillStyle = color;
    ctx.beginPath();
    ctx.moveTo(cx + dx - 9, f.y + f.h - 7);
    ctx.quadraticCurveTo(cx + dx - 6 + sway, f.y + f.h - hh * 0.6, cx + dx + sway, f.y + f.h - 7 - hh);
    ctx.quadraticCurveTo(cx + dx + 6 + sway, f.y + f.h - hh * 0.6, cx + dx + 9, f.y + f.h - 7);
    ctx.closePath();
    ctx.fill();
    ctx.fillStyle = '#fde047';
    ctx.beginPath();
    ctx.ellipse(cx + dx, f.y + f.h - 13, 3.5, hh * 0.28, 0, 0, Math.PI * 2);
    ctx.fill();
  });

  if (!settings.calm) { // chispas
    ctx.fillStyle = '#fbbf24';
    for (let i = 0; i < 4; i++) {
      const ph = (animT * 0.6 + i * 0.25) % 1;
      ctx.globalAlpha = 1 - ph;
      ctx.fillRect(cx - 16 + i * 11 + Math.sin(animT * 3 + i) * 5, f.y + f.h - 30 - ph * 34, 2, 2);
    }
    ctx.globalAlpha = 1;
  }
}

// El gato de la taberna, dormido sobre un cojín (haz clic para acariciarlo)
function drawCat() {
  const awake = state.catWake > 0;
  if (awake && state.screen === 'PLAYING') state.catWake -= 1 / 60;
  const { x, y } = CAT;
  ctx.fillStyle = 'rgba(0,0,0,0.3)';
  ctx.beginPath();
  ctx.ellipse(x + 2, y + 6, 27, 14, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.fillStyle = '#7f1d1d';
  ctx.beginPath();
  ctx.ellipse(x, y + 3, 25, 13, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#fbbf24';
  ctx.lineWidth = 1.5;
  ctx.stroke();

  const breathe = settings.calm || awake ? 1 : 1 + Math.sin(animT * 2) * 0.05;
  ctx.fillStyle = '#ea8a2c';
  ctx.beginPath();
  ctx.ellipse(x, y, 16, 9 * breathe, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#9a4a0c';
  ctx.lineWidth = 2;
  for (const dx of [-5, 1, 7]) {
    ctx.beginPath(); ctx.moveTo(x + dx, y - 7 * breathe); ctx.lineTo(x + dx + 2, y - 2); ctx.stroke();
  }
  ctx.lineWidth = 3;
  ctx.beginPath();
  ctx.arc(x + 4, y + 3, 15, 0.2, 1.7);
  ctx.stroke();

  const hx = x - 13, hy = awake ? y - 9 : y - 2;
  ctx.fillStyle = '#ea8a2c';
  ctx.beginPath(); ctx.arc(hx, hy, 8, 0, Math.PI * 2); ctx.fill();
  ctx.beginPath();
  ctx.moveTo(hx - 7, hy - 3); ctx.lineTo(hx - 5, hy - 12); ctx.lineTo(hx - 1, hy - 6);
  ctx.moveTo(hx + 7, hy - 3); ctx.lineTo(hx + 5, hy - 12); ctx.lineTo(hx + 1, hy - 6);
  ctx.fill();
  ctx.strokeStyle = '#1c1917';
  ctx.lineWidth = 1.5;
  if (awake) {
    ctx.fillStyle = '#1c1917';
    ctx.beginPath(); ctx.arc(hx - 3, hy - 1, 1.6, 0, Math.PI * 2); ctx.arc(hx + 3, hy - 1, 1.6, 0, Math.PI * 2); ctx.fill();
  } else {
    ctx.beginPath(); ctx.arc(hx - 3, hy - 1, 2, 0.2, Math.PI - 0.2); ctx.arc(hx + 3, hy - 1, 2, 0.2, Math.PI - 0.2); ctx.stroke();
    if (!settings.calm) {
      const ph = (animT * 0.5) % 1;
      ctx.globalAlpha = 1 - ph;
      ctx.fillStyle = '#e2e8f0';
      ctx.font = font(12, true);
      ctx.textAlign = 'center';
      ctx.fillText('z', x - 4 + ph * 10, y - 18 - ph * 16);
      ctx.globalAlpha = 1;
    }
  }
}

// Viñeta y tono de color de cada noche
function drawAtmosphere() {
  if (settings.contrast) return;
  const g = ctx.createRadialGradient(500, 340, 260, 500, 340, 680);
  g.addColorStop(0, 'rgba(0,0,0,0)');
  g.addColorStop(1, 'rgba(0,0,0,0.42)');
  ctx.fillStyle = g;
  ctx.fillRect(0, 56, CANVAS_W, CANVAS_H - 56);

  const tints = ['rgba(255,170,60,0.04)', 'rgba(90,120,255,0.05)', 'rgba(150,80,220,0.05)',
                 'rgba(40,160,80,0.05)', 'rgba(255,190,40,0.07)', 'rgba(255,80,140,0.06)'];
  ctx.fillStyle = tints[Math.min(state.night, tints.length) - 1];
  ctx.fillRect(0, 56, CANVAS_W, CANVAS_H - 56);
}

function drawLeftShelf() {
  // Estantería vertical izquierda (x: 0-150)
  ctx.fillStyle = '#1e1008';
  ctx.fillRect(0, 56, 150, CANVAS_H - 56);

  ctx.fillStyle = '#472714';
  ctx.fillRect(138, 56, 12, CANVAS_H - 56);

  // Repisas y las 5 botellas interactivas
  for (const b of BOTTLES) {
    const locked = b.level > state.night;
    ctx.save();
    if (locked) ctx.globalAlpha = settings.contrast ? 0.6 : 0.35;

    // Repisa de madera
    ctx.fillStyle = '#361d0e';
    roundRect(ctx, 12, b.y - 34, 122, 68, 10, true, false);
    ctx.strokeStyle = settings.contrast ? '#fff' : '#6b3e21';
    ctx.lineWidth = 1.5;
    roundRect(ctx, 12, b.y - 34, 122, 68, 10, false, true);

    // Resplandor suave del color de la botella
    const glow = ctx.createRadialGradient(b.x, b.y, 4, b.x, b.y, 32);
    glow.addColorStop(0, b.color + '55');
    glow.addColorStop(1, 'transparent');
    ctx.fillStyle = glow;
    ctx.beginPath();
    ctx.arc(b.x, b.y, 32, 0, Math.PI * 2);
    ctx.fill();

    // Silueta de botella codificada por color
    ctx.fillStyle = b.color;
    roundRect(ctx, b.x - 13, b.y - 14, 26, 32, 6, true, false);
    ctx.fillStyle = b.dark;
    roundRect(ctx, b.x - 6, b.y - 24, 12, 11, 3, true, false);

    // Ícono y etiqueta clara
    ctx.font = font(18);
    ctx.textAlign = 'center';
    ctx.textBaseline = 'middle';
    ctx.fillText(b.icon, b.x, b.y + 3);

    ctx.fillStyle = '#f8e9d6';
    ctx.font = font(11, true);
    ctx.fillText(settings.letters ? `${b.name} (${b.short})` : b.name, b.x, b.y + 26, 118);
    ctx.restore();

    if (locked) {
      ctx.font = font(20);
      ctx.fillText('🔒', b.x + 40, b.y);
    }
  }
}

function drawBarCounter() {
  // Mostrador largo vertical: x: 210-260, y: 160-580
  // Pasillo abierto arriba: y: 60 a y: 160
  ctx.fillStyle = 'rgba(0, 0, 0, 0.45)';
  roundRect(ctx, 214, 164, 52, 420, 10, true, false);

  const barGrad = ctx.createLinearGradient(210, 160, 260, 160);
  barGrad.addColorStop(0, '#6e3d1e');
  barGrad.addColorStop(0.5, '#8a4f28');
  barGrad.addColorStop(1, '#542d15');

  ctx.fillStyle = barGrad;
  roundRect(ctx, 210, 160, 50, 420, 10, true, false);

  ctx.strokeStyle = settings.contrast ? '#fff' : '#b46936';
  ctx.lineWidth = 2;
  roundRect(ctx, 210, 160, 50, 420, 10, false, true);

  // Si tiene la mejora "Barra Abatible", dibujar marcas de compuerta
  if (state.modifiers.canCrossCounter) {
    ctx.strokeStyle = '#fbbf24';
    ctx.setLineDash([5, 5]);
    ctx.strokeRect(213, 255, 44, 190);
    ctx.setLineDash([]);
  }

  // Vaso mezclador permanente sobre la barra (y: 285)
  ctx.fillStyle = 'rgba(255, 255, 255, 0.14)';
  ctx.beginPath();
  ctx.arc(MIXING_GLASS.x, MIXING_GLASS.y, 17, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#cbd5e1';
  ctx.lineWidth = 1.5;
  ctx.stroke();

  if (state.counterGlass.ingredients.length > 0) {
    drawDrinkGlass(MIXING_GLASS.x, MIXING_GLASS.y, state.counterGlass.ingredients, 1.05);
  } else {
    ctx.fillStyle = '#d6c1a9';
    ctx.font = font(10);
    ctx.textAlign = 'center';
    ctx.fillText(t('scene.glass'), MIXING_GLASS.x, MIXING_GLASS.y + 3);
  }

  // Bote de basura en esquina inferior del mostrador (y: 555)
  ctx.fillStyle = '#334155';
  ctx.beginPath();
  ctx.arc(TRASH_CAN.x, TRASH_CAN.y, 18, 0, Math.PI * 2);
  ctx.fill();
  ctx.strokeStyle = '#94a3b8';
  ctx.lineWidth = 2;
  ctx.stroke();
  ctx.font = font(16);
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText('🗑️', TRASH_CAN.x, TRASH_CAN.y);
}

function drawStools() {
  // 3 taburetes individuales en x: 300, y: 220, 350, 480
  for (const s of state.stools) {
    ctx.fillStyle = 'rgba(0,0,0,0.4)';
    ctx.beginPath();
    ctx.arc(s.x + 2, s.y + 3, 18, 0, Math.PI * 2);
    ctx.fill();

    ctx.fillStyle = '#7c2d12';
    ctx.beginPath();
    ctx.arc(s.x, s.y, 17, 0, Math.PI * 2);
    ctx.fill();

    ctx.strokeStyle = '#d97706';
    ctx.lineWidth = 2.5;
    ctx.stroke();
  }
}

function drawTables() {
  const cleanLabel = t('scene.clean'); // fuera del bucle: dentro, `t` es la mesa
  for (const t of state.tables) {
    // Sillas alrededor
    for (const c of t.chairs) {
      ctx.fillStyle = '#4a2813';
      ctx.beginPath();
      ctx.arc(c.x, c.y, 13, 0, Math.PI * 2);
      ctx.fill();
      ctx.strokeStyle = '#854d27';
      ctx.lineWidth = 2;
      ctx.stroke();
    }

    // Sombra de la mesa
    ctx.fillStyle = 'rgba(0, 0, 0, 0.48)';
    ctx.beginPath();
    ctx.arc(t.x + 4, t.y + 5, t.radius, 0, Math.PI * 2);
    ctx.fill();

    // Tablero redondo de madera
    const tGrad = ctx.createRadialGradient(t.x - 10, t.y - 10, 6, t.x, t.y, t.radius);
    tGrad.addColorStop(0, '#8c5027');
    tGrad.addColorStop(1, '#4f2a12');
    ctx.fillStyle = tGrad;
    ctx.beginPath();
    ctx.arc(t.x, t.y, t.radius, 0, Math.PI * 2);
    ctx.fill();

    ctx.strokeStyle = t.brawling ? '#ef4444' : settings.contrast ? '#fff' : '#b86e38';
    ctx.lineWidth = t.brawling ? 4 : 2.5;
    ctx.stroke();

    // Número de mesa
    ctx.fillStyle = 'rgba(255, 235, 200, 0.55)';
    ctx.font = font(13, true);
    ctx.textAlign = 'center';
    ctx.textBaseline = 'middle';
    ctx.fillText(state.tables.indexOf(t) + 1, t.x, t.y + 18);

    // Vela cálida en el centro de la mesa (o nube de pelea)
    if (t.brawling) {
      const pulse = settings.calm ? 1 : 1 + Math.sin(t.brawlTimer * 16) * 0.14;
      ctx.save();
      ctx.translate(t.x, t.y);
      ctx.scale(pulse, pulse);
      ctx.fillStyle = 'rgba(239, 68, 68, 0.88)';
      ctx.beginPath();
      ctx.arc(0, 0, 32, 0, Math.PI * 2);
      ctx.fill();
      ctx.font = font(26);
      ctx.textAlign = 'center';
      ctx.textBaseline = 'middle';
      ctx.fillText('💥🥊', 0, -2);
      ctx.fillStyle = '#fff';
      ctx.font = font(10, true);
      ctx.fillText(cleanLabel, 0, 20);
      ctx.restore();
    } else {
      ctx.fillStyle = '#f5f5f4';
      ctx.fillRect(t.x - 3, t.y - 2, 6, 8);
      const fl = settings.calm ? 1 : 1 + Math.sin(animT * 12 + t.x) * 0.25;
      ctx.fillStyle = '#fde047';
      ctx.beginPath();
      ctx.ellipse(t.x, t.y - 6, 3, 5 * fl, 0, 0, Math.PI * 2);
      ctx.fill();
      ctx.fillStyle = '#fb923c';
      ctx.beginPath();
      ctx.ellipse(t.x, t.y - 4, 1.5, 2.5, 0, 0, Math.PI * 2);
      ctx.fill();
    }
  }
}
