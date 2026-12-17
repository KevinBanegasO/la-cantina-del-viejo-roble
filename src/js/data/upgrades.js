// Catálogo de Mejoras Roguelike
const UPGRADES_POOL = [
  {
    id: 'fast_boots',
    icon: '👢',
    title: 'Botas Rápidas',
    desc: 'Aumenta la velocidad de movimiento del tabernero un +25%.',
    tag: 'Movilidad',
    apply: (state) => { state.player.speedMult *= 1.25; }
  },
  {
    id: 'extra_tray',
    icon: '🍽️',
    title: 'Bandeja Extra',
    desc: 'Añade +1 espacio de mano en tu inventario (hasta un máximo de 4).',
    tag: 'Capacidad',
    canAppear: (state) => state.player.maxHands < 4,
    apply: (state) => { state.player.maxHands = Math.min(4, state.player.maxHands + 1); }
  },
  {
    id: 'eternal_ice',
    icon: '❄️',
    title: 'Hielo Eterno',
    desc: 'Los tragos se mantienen fríos: la paciencia de los clientes baja un 20% más lento.',
    tag: 'Paciencia',
    apply: (state) => { state.modifiers.patienceDecayMult *= 0.80; }
  },
  {
    id: 'swing_bar',
    icon: '🚪',
    title: 'Barra Abatible',
    desc: 'Instala compuertas ocultas: puedes cruzar el mostrador en cualquier punto.',
    tag: 'Atajo',
    canAppear: (state) => !state.modifiers.canCrossCounter,
    apply: (state) => { state.modifiers.canCrossCounter = true; }
  },
  {
    id: 'generous_tips',
    icon: '💰',
    title: 'Propinas Generosas',
    desc: 'Los clientes agradecen el buen servicio pagando +30% de oro por cada trago.',
    tag: 'Economía',
    apply: (state) => { state.modifiers.tipMult *= 1.30; }
  },
  {
    id: 'calm_bell',
    icon: '🔔',
    title: 'Campana de Calma',
    desc: 'Te otorga una campana activable (Tecla Q o clic en HUD) que detiene peleas y calma todas las mesas.',
    tag: 'Habilidad Activa',
    apply: (state) => { state.bellCharges += 1; }
  }
];
