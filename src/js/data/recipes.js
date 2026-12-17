// Recetario completo. El orden de los ingredientes no importa.
const RECIPES = [
  { id: 'jarra_dorada',  level: 1, name: 'Jarra Dorada',      ingredients: ['beer'], price: 15, icon: '🍺', desc: 'La de siempre. Sale en un segundo.' },
  { id: 'clara_citrica', level: 1, name: 'Clara Cítrica',     ingredients: ['beer', 'lemon'], price: 24, icon: '🍋', desc: 'Cerveza con un toque ácido para el calor.' },
  { id: 'cuba_fuego',    level: 1, name: 'Fuego Rojo',        ingredients: ['liquor', 'ice'], price: 24, icon: '🥃', desc: 'Licor fuerte sobre hielo.' },
  { id: 'limonada',      level: 2, name: 'Limonada Fresca',   ingredients: ['soda', 'lemon'], price: 22, icon: '🥤', desc: 'Para quien todavía tiene que cabalgar.' },
  { id: 'chispa_roja',   level: 2, name: 'Chispa Roja',       ingredients: ['liquor', 'soda'], price: 25, icon: '🍷', desc: 'Licor con burbujas.' },
  { id: 'laguna_azul',   level: 3, name: 'Laguna Azul',       ingredients: ['liquor', 'soda', 'ice'], price: 35, icon: '🍹', desc: 'El favorito de los viajeros.' },
  { id: 'tonico_fresco', level: 3, name: 'Tónico Real',       ingredients: ['soda', 'lemon', 'ice'], price: 32, icon: '🍸', desc: 'Receta que dicen que probó un rey.' },
  { id: 'agua_bosque',   level: 4, name: 'Agua del Bosque',   ingredients: ['soda', 'mint', 'ice'], price: 34, icon: '🍃', desc: 'Sabe a mañana de montaña.' },
  { id: 'mojito_roble',  level: 4, name: 'Mojito del Roble',  ingredients: ['liquor', 'mint', 'soda', 'ice'], price: 46, icon: '🌿', desc: 'Cuatro ingredientes y buena propina.' },
  { id: 'hidromiel',     level: 5, name: 'Hidromiel',         ingredients: ['beer', 'honey'], price: 30, icon: '🍯', desc: 'La bebida de los viejos guerreros.' },
  { id: 'abrazo_abuelo', level: 5, name: 'Abrazo del Abuelo', ingredients: ['liquor', 'honey', 'lemon'], price: 40, icon: '🫖', desc: 'Cura el frío y casi todo lo demás.' },
  { id: 'nectar_reina',  level: 6, name: 'Néctar de la Reina',ingredients: ['honey', 'lemon', 'mint', 'ice'], price: 50, icon: '👑', desc: 'El trago más caro de la casa.' },
  { id: 'trueno_roble',  level: 6, name: 'Trueno del Roble',  ingredients: ['beer', 'liquor', 'honey'], price: 45, icon: '⚡', desc: 'Pocos piden un segundo.' }
];
