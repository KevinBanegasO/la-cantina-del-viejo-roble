// Bucle principal a 60 FPS
let lastTime = performance.now();
function gameLoop(now) {
  const dt = Math.min(0.05, (now - lastTime) / 1000);
  lastTime = now;
  animT += dt;

  update(dt);
  render();
  refreshActionPanel();

  requestAnimationFrame(gameLoop);
}

window.onload = () => {
  buildLevelButtons();
  initEntitiesForNight();
  buildActionPanel();
  applySettings();
  syncOverlays();
  requestAnimationFrame(gameLoop);
};
