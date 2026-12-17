/**
 * ============================================================================
 * 2. CONFIGURACIÓN DEL ESCENARIO, INGREDIENTES, RECETAS Y MEJORAS
 * ============================================================================
 */
const CANVAS_W = 1000;
const CANVAS_H = 600;

// Taburetes de barra en x: 300, y: 220, 350, 480
const STOOLS_CONFIG = [
  { id: 'stool_0', x: 300, y: 220 },
  { id: 'stool_1', x: 300, y: 350 },
  { id: 'stool_2', x: 300, y: 480 }
];

// 4 Mesas redondas grandes en (560, 170), (810, 220), (590, 420) y (830, 450)
const TABLES_CONFIG = [
  { id: 'table_0', x: 560, y: 200, radius: 44, seats: 3 },
  { id: 'table_1', x: 810, y: 220, radius: 44, seats: 4 },
  { id: 'table_2', x: 590, y: 420, radius: 44, seats: 4 },
  { id: 'table_3', x: 830, y: 450, radius: 44, seats: 3 }
];

// Bote de basura en esquina inferior del mostrador (y: 550)
const TRASH_CAN = { x: 235, y: 555, radius: 22 };

// Chimenea en la esquina superior derecha (es un obstáculo) y el gato de la casa
const FIREPLACE = { x: 870, y: 56, w: 105, h: 78 };
const CAT = { x: 915, y: 176 };
const WALL_BOTTOM = 92;
let animT = 0;

// Vaso mezclador permanente sobre el mostrador (para preparar tragos en la barra)
const MIXING_GLASS = { x: 235, y: 285, radius: 20 };
