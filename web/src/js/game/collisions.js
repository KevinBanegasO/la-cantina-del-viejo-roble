/**
 * ============================================================================
 * 7. COLISIONES CON EL ESCENARIO EXACTO (1000x600)
 * ============================================================================
 */
function resolveCollisions(x, y, radius) {
  let nx = x;
  let ny = y;

  // Límites exteriores (dejando estantería izquierda x: 0-145 como sólido)
  nx = Math.max(148 + radius, Math.min(CANVAS_W - 25 - radius, nx));
  ny = Math.max((nx > 215 ? WALL_BOTTOM + 1 : 66) + radius, Math.min(CANVAS_H - 20 - radius, ny));

  // Mostrador largo vertical: x: 210-260, y: 160-580 (pasillo abierto arriba y: 60-160)
  if (!state.modifiers.canCrossCounter) {
    nx = pushOutOfRect(nx, ny, radius, 210, 160, 50, 420).x;
    ny = pushOutOfRect(nx, ny, radius, 210, 160, 50, 420).y;
  }

  // Chimenea
  const fp = pushOutOfRect(nx, ny, radius, FIREPLACE.x, FIREPLACE.y, FIREPLACE.w, FIREPLACE.h);
  nx = fp.x;
  ny = fp.y;

  // Mesas redondas grandes del salón derecho
  for (const t of state.tables) {
    const dx = nx - t.x;
    const dy = ny - t.y;
    const d = Math.hypot(dx, dy);
    const minD = radius + t.radius;
    if (d < minD && d > 0.001) {
      nx = t.x + (dx / d) * minD;
      ny = t.y + (dy / d) * minD;
    }
  }

  return { x: nx, y: ny };
}

function pushOutOfRect(cx, cy, cr, rx, ry, rw, rh) {
  const closestX = Math.max(rx, Math.min(cx, rx + rw));
  const closestY = Math.max(ry, Math.min(cy, ry + rh));
  const dx = cx - closestX;
  const dy = cy - closestY;
  const distSq = dx * dx + dy * dy;

  if (distSq < cr * cr) {
    const d = Math.sqrt(distSq) || 0.001;
    const overlap = cr - d;
    return {
      x: cx + (dx / d) * overlap,
      y: cy + (dy / d) * overlap
    };
  }
  return { x: cx, y: cy };
}
