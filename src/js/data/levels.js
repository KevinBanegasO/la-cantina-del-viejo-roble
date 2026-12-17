// Niveles: la paciencia (segundos de espera) va bajando noche a noche
const LEVELS = [
  { name: 'El Aprendiz',          time: 90,  quota: 70,  patience: 75, spawn: 9.0, maxCustomers: 2,  maxGroup: 2, stoolPenalty: 6,  brawlPenalty: 10, showHints: true,  tip: 'Los clientes tienen muchísima paciencia. Aprende a mezclar sin prisa: abajo te diremos qué hacer.' },
  { name: 'Las Primeras Rondas',  time: 90,  quota: 150, patience: 55, spawn: 7.5, maxCustomers: 4,  maxGroup: 2, stoolPenalty: 8,  brawlPenalty: 14, showHints: true,  tip: 'Llega la soda. Intenta cargar dos vasos antes de salir a las mesas.' },
  { name: 'Noche de Mercado',     time: 90,  quota: 230, patience: 44, spawn: 6.5, maxCustomers: 6,  maxGroup: 3, stoolPenalty: 10, brawlPenalty: 18, showHints: true,  tip: 'Tragos de tres ingredientes y grupos más grandes.' },
  { name: 'Los Leñadores',        time: 90,  quota: 270, patience: 38, spawn: 6.0, maxCustomers: 8,  maxGroup: 3, stoolPenalty: 12, brawlPenalty: 22, showHints: false, tip: 'Llega la menta. Ya no verás los ingredientes sobre cada cliente.' },
  { name: 'Feria de la Miel',     time: 90,  quota: 320, patience: 34, spawn: 5.5, maxCustomers: 8, maxGroup: 3, stoolPenalty: 12, brawlPenalty: 22, showHints: false, tip: 'Llega la miel. Mira los pedidos urgentes de arriba.' },
  { name: 'La Gran Fiesta',       time: 100, quota: 380, patience: 31, spawn: 5.0, maxCustomers: 10, maxGroup: 4, stoolPenalty: 12, brawlPenalty: 22, showHints: false, tip: 'La última noche: salón lleno y el recetario completo.' }
];

function getLevel(n) {
  if (n <= LEVELS.length) return LEVELS[n - 1];
  const extra = n - LEVELS.length; // Modo infinito
  const last = LEVELS[LEVELS.length - 1];
  return {
    ...last,
    name: `Noche Eterna ${extra}`,
    quota: last.quota + extra * 40,
    patience: Math.max(21, last.patience - extra * 1.5),
    spawn: Math.max(3.2, last.spawn - extra * 0.2),
    tip: 'Modo infinito: aguanta todo lo que puedas.'
  };
}
