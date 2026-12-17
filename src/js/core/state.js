/**
 * ============================================================================
 * 3. ESTADO GLOBAL DEL JUEGO
 * ============================================================================
 */
const canvas = document.getElementById('gameCanvas');
const ctx = canvas.getContext('2d');

const state = {
  screen: 'START', // START, INTRO, PLAYING, PAUSED, UPGRADE, VICTORY, GAMEOVER
  night: 1,
  levelMoney: 0,
  snapshot: null,
  timeLeft: 60,
  money: 0,
  quota: 90,
  reputation: 100,
  totalServed: 0,
  bellCharges: 0,

  modifiers: {
    patienceDecayMult: 1.0,
    canCrossCounter: false,
    tipMult: 1.0
  },

  player: {
    x: 180,
    y: 320,
    radius: 17,
    baseSpeed: 235,
    speedMult: 1.0,
    maxHands: 2,
    hands: [], // Cada elemento es un vaso: { ingredients: ['beer', ...] }
    target: null, // { x, y, onArrive: fn }
    facing: 0,
    walkBob: 0
  },

  counterGlass: {
    ingredients: [] // Vaso de mezcla sobre la barra
  },

  stools: [],
  tables: [],
  customers: [], // Entidades clientes (caminando o sentados)
  particles: [],
  floatingTexts: [],

  spawnTimer: 2.0,
  shakeTimer: 0
};

const keys = {};

/**
 * ============================================================================
 * 4. INICIALIZACIÓN Y GESTIÓN DE RONDAS
 * ============================================================================
 */
function initEntitiesForNight() {
  const lv = getLevel(state.night);
  state.timeLeft = lv.time;
  state.quota = lv.quota;
  state.levelMoney = 0;
  state.reputation = 100;
  state.shakeTimer = 0;
  state.catWake = 0;
  state.particles = [];
  state.floatingTexts = [];
  state.spawnTimer = 1.2;
  state.customers = [];
  state.counterGlass.ingredients = [];
  state.player.hands = [];
  state.player.target = null;
  state.player.x = 180;
  state.player.y = 320;

  // Inicializar taburetes
  state.stools = STOOLS_CONFIG.map(s => ({
    ...s,
    occupant: null
  }));

  // Inicializar mesas con posiciones de sillas alrededor
  state.tables = TABLES_CONFIG.map(t => {
    const chairs = [];
    for (let i = 0; i < t.seats; i++) {
      const angle = (Math.PI * 2 * i) / t.seats - Math.PI / 4;
      chairs.push({
        index: i,
        x: t.x + Math.cos(angle) * (t.radius + 22),
        y: t.y + Math.sin(angle) * (t.radius + 22),
        angle,
        occupant: null
      });
    }
    return {
      ...t,
      chairs,
      brawling: false,
      brawlTimer: 0
    };
  });
}
