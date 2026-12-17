/**
 * ESPAÑOL (idioma original).
 * Los textos de los DATOS (recetas, ingredientes, noches, mejoras, clientes) están en src/js/data/*.js,
 * por eso aquí no hay sección "data": este idioma no sobreescribe nada.
 */
I18N.es = {
  name: 'Español',
  data: {},
  ui: {
    // ---- General ----
    'app.title': 'La Cantina del Viejo Roble — Roguelike de Gestión',
    'app.name': 'La Cantina del Viejo Roble',
    'common.close': 'Cerrar',
    'canvas.aria': 'Salón de la cantina. Muévete con las flechas y actúa con Espacio. En Ajustes puedes activar botones de acción.',

    // ---- Botones superiores ----
    'hud.settings.btn': '⚙️ Ajustes',
    'hud.settings.title': 'Ajustes y accesibilidad',
    'hud.pause.btn': '⏸️ Pausa',
    'hud.pause.title': 'Pausa (Escape o P)',
    'hud.book.btn': '📖 Recetas',
    'hud.book.title': 'Libro de recetas (R)',
    'hud.sound.btn': '🔊 Sonido',
    'hud.mute.btn': '🔇 Silencio',
    'hud.sound.title': 'Silenciar / Activar sonido',

    // ---- Menú principal ----
    'menu.title1': 'La Cantina',
    'menu.title2': 'del Viejo Roble',
    'menu.how': '❔ Cómo jugar',
    'menu.start': '¡Abrir la Cantina!',
    'menu.continue': 'Continuar: Noche {n}',
    'menu.book': 'Ver recetario',
    'menu.settings': 'Ajustes y accesibilidad',
    'menu.pick': 'Elige tu noche',
    'token.locked.title': 'Noche {n}: bloqueada',
    'token.title': 'Noche {n}: {name}',
    'token.locked.aria': 'Noche {n}, bloqueada. Supera la noche {prev} para abrirla',
    'token.aria': 'Noche {n}, {name}, {stars} de 3 estrellas',

    // ---- Cómo se juega ----
    'help.title': '❔ Cómo se juega',
    'help.sub': 'Seis noches, trece recetas y una clientela cada vez con menos paciencia',
    'help.controls.h': '🕹️ Controles',
    'help.controls.p': 'Muévete con <b>WASD / Flechas</b> y actúa con <b>Espacio / E</b>, o haz <b>Clic</b> en botellas, vaso, basura, clientes y mesas. <b>R</b> abre el recetario y <b>P</b> pausa.',
    'help.mix.h': '🍹 Mezcla y Servicio',
    'help.mix.p': 'Toma ingredientes de la estantería para armar la receta. Arriba ves los <b>pedidos más urgentes</b> con lo que lleva cada uno. La basura descarta el último vaso.',
    'help.fight.h': '⚔️ Paciencia y Peleas',
    'help.fight.p': 'En la primera noche los clientes esperan mucho; cada noche esperan menos. Si una mesa se harta, hay <b>pelea</b>: límpiala. Alcanza la <b>cuota</b> antes de cerrar.',

    // ---- Presentación de la noche ----
    'intro.title': '🌙 Noche {n}: {name}',
    'intro.stats': '⏳ Paciencia: <b>{patience}s</b> &nbsp; ⏱️ Duración: <b>{time}s</b> &nbsp; 💰 Cuota: <b>${quota}</b>',
    'intro.newRecipe': "<b>¡Nueva! {icon} {name}:</b> <span>{ingredients}</span> <b style='color:#fbbf24;'>(${price})</b>",
    'intro.newCustomer': '<b>{icon} Llega: {label}</b> <span>{blurb}</span>',
    'intro.go': 'Empezar la noche',
    'intro.menu': 'Menú',

    // ---- Recetario ----
    'book.title': '📖 Recetario del Viejo Roble',
    'book.sub': 'El juego queda en pausa mientras lees',
    'book.locked': 'Se descubre en la noche {n}',

    // ---- Ajustes ----
    'settings.title': '⚙️ Ajustes y accesibilidad',
    'settings.sub': 'Los cambios se aplican al momento y quedan guardados. El juego espera mientras estás aquí.',
    'settings.lang': '🌐 Idioma / Language',
    'settings.see': '👁️ Ver',
    'settings.textsize': 'Tamaño del texto',
    'settings.size.normal': 'Normal',
    'settings.size.large': 'Grande',
    'settings.size.xlarge': 'Muy grande',
    'settings.contrast': 'Alto contraste',
    'settings.letters': 'Letras en los ingredientes',
    'settings.letters.help': 'Para no depender solo del color: {letters}.',
    'settings.hints': 'Ver ingredientes en todas las noches',
    'settings.calm': 'Reducir movimiento y destellos',
    'settings.hear': '🔊 Oír',
    'settings.volume': 'Volumen',
    'settings.music': 'Música de taberna',
    'settings.ambience': 'Ambiente (fuego y murmullos)',
    'settings.captions': 'Subtítulos de los sonidos',
    'settings.control': '🕹️ Manejar',
    'settings.panel': 'Botones de acción en pantalla',
    'settings.panel.help': 'Permite jugar solo con Tab y Enter, por voz o con lector de pantalla.',
    'settings.shortcuts': 'Atajos de una tecla (WASD, E, Q, R, P)',
    'settings.shortcuts.help': 'Flechas, Espacio y Escape funcionan siempre.',
    'settings.pace': '⏳ Ritmo',
    'settings.patience': 'Paciencia de los clientes',
    'settings.pat.normal': 'Normal',
    'settings.pat.more': '50 % más',
    'settings.pat.double': 'El doble',
    'settings.pat.none': 'Sin límite',
    'settings.noclock': 'Jugar sin reloj',
    'settings.noclock.help': 'Sin reloj, la noche termina cuando alcanzas la cuota.',
    'settings.done': 'Listo',
    'settings.reset': 'Restablecer ajustes',
    'settings.progress': 'Borrar progreso',
    'settings.reset.done': 'Ajustes restablecidos',
    'settings.progress.done': 'Progreso borrado',
    'settings.progress.confirm': '¿Borrar las noches desbloqueadas y las estrellas? No se puede deshacer.',

    // ---- Pausa ----
    'pause.title': '⏸️ Pausa',
    'pause.resume': 'Continuar',
    'pause.settings': '⚙️ Ajustes',
    'pause.book': '📖 Recetario',
    'pause.menu': 'Salir al menú',
    'pause.menu.confirm': '¿Salir al menú? Se perderá la noche en curso.',

    // ---- Mejoras entre noches ----
    'upgrade.title': '🌙 ¡Noche {n} Completada! {stars}',
    'upgrade.sub': 'Recaudado: ${money} / Cuota: ${quota} — Elige 1 mejora para la Noche {next}',
    'upgrade.sub.default': 'Elige una mejora permanente para tu cantina antes de la siguiente ronda',
    'upgrade.heading': '🌙 ¡Noche Superada!',

    // ---- Victoria ----
    'victory.aria': 'Leyenda del Viejo Roble',
    'victory.title1': '¡Leyenda!',
    'victory.title2': 'del Viejo Roble',
    'victory.text': '¡Superaste las {n} noches! La Cantina del Viejo Roble ya es una leyenda.',
    'victory.tip': 'Desbloqueaste el modo infinito: cada noche será más difícil que la anterior.',
    'victory.endless': 'Seguir en modo infinito',
    'victory.menu': 'Volver al menú',

    // ---- Game over ----
    'gameover.aria': 'Cantina clausurada',
    'gameover.title1': 'Cantina',
    'gameover.title2': 'Clausurada',
    'gameover.reason.default': 'La reputación cayó al 0% por demasiados disturbios.',
    'gameover.retry': 'Reintentar esta noche',
    'gameover.menu': 'Volver al menú',
    'gameover.brawls': 'Las peleas en el salón arruinaron la fama de tu cantina.',
    'gameover.left': 'Demasiados clientes se marcharon sin ser atendidos.',
    'gameover.quota': 'No alcanzaste la cuota de la Noche {n} (${money} / ${quota}).',
    'gameover.tip1': 'Consejo: toma los pedidos con el anillo en rojo primero.',
    'gameover.tip2': 'Consejo: lleva dos vasos a la vez para ahorrar viajes.',
    'gameover.tip3': 'Consejo: una mesa en pelea no paga; límpiala antes de que crezca el problema.',
    'gameover.tip4': 'Consejo: el recetario (R) muestra todos los ingredientes.',
    'gameover.tip5': 'Consejo: las mejoras de Hielo Eterno y Botas Rápidas dan más margen.',
    'gameover.tip6': 'Consejo: en Ajustes puedes dar más paciencia a los clientes.',

    // ---- Estadísticas (victoria y game over) ----
    'stat.nights': '🌙 Noches superadas',
    'stat.stars': '⭐ Estrellas conseguidas',
    'stat.starsValue': '{n} de {total}',
    'stat.served': '🍹 Tragos servidos',
    'stat.gold': '🪙 Oro acumulado',
    'stat.nightFell': '🌙 Noche en que caíste',
    'stat.raised': '💰 Recaudado esta noche',
    'stat.raisedValue': '${money} de ${quota}',

    // ---- Noches infinitas ----
    'level.endless.name': 'Noche Eterna {n}',
    'level.endless.tip': 'Modo infinito: aguanta todo lo que puedas.',

    // ---- Panel de acciones (accesibilidad) ----
    'panel.aria': 'Botones de acción',
    'panel.take': 'Tomar ingrediente',
    'panel.serve': 'Servir y otras acciones',
    'panel.noOrder': 'sin pedido',
    'panel.bar': 'Barra {n}: {order}',
    'panel.tableClean': 'Mesa {n}: limpiar pelea',
    'panel.table': 'Mesa {n}: {order}',
    'panel.glass': 'Dejar o tomar vaso de la barra',
    'panel.trash': 'Tirar último vaso',
    'panel.bell': '🔔 Campana de calma ({n})',
    'panel.mix': 'mezcla de {ingredients}',
    'panel.holding': 'Llevas: {hands}{bar}',
    'panel.nothing': 'nada',
    'panel.and': ' y ',
    'panel.onBar': ' · En la barra: {glass}',

    // ---- Lugares (para lectores de pantalla) ----
    'place.stool': 'barra {n}',
    'place.table': 'mesa {n}',

    // ---- Anuncios para lector de pantalla ----
    'announce.timeLeft': 'Quedan {n} segundos',
    'announce.order': '{type} {customer} pide {recipe} en {place}: {ingredients}. Dice: {line}',
    'announce.urgent': 'Urgente: {recipe} en {place}',

    // ---- Subtítulos de sonidos ----
    'caption.pour': 'Líquido al servir',
    'caption.coins': 'Monedas',
    'caption.bell': 'Campana',
    'caption.brawl': 'Golpe y gritos',
    'caption.meow': 'Miau',
    'caption.trash': 'Vaso a la basura',

    // ---- Textos flotantes en el salón ----
    'float.purr': '💗 Prrr…',
    'float.brawl': '💥 ¡PELEA! -{penalty}% Rep.',
    'float.bell': '🔔 ¡Campana de Calma!',
    'float.left': '😠 ¡Se marchó! -{penalty}% Rep.',
    'float.discarded': '🗑️ Descartado',
    'float.emptied': '🗑️ Vaso vaciado',
    'float.picked': '🥂 Vaso recogido',
    'float.onBar': 'En barra',
    'float.cleaned': '✨ ¡Mesa limpia!',
    'float.locked': '🔒 {name}: noche {level}',
    'float.discovered': '✨ {name}',
    'float.added': '+ {name}',
    'float.addedBar': '+ {name} (Barra)',
    'float.full': '¡Manos llenas!',

    // ---- Dibujado en el canvas ----
    'hud.night': '🌙 Noche {n}',
    'hud.noClock': '⏱️ Sin reloj',
    'hud.noOrders': 'Sin pedidos pendientes · pulsa R para ver el recetario',
    'hud.bar': 'Barra',
    'hud.table': 'Mesa {n}',
    'hud.bell': '🔔 Calma ({n}) [Q]',
    'scene.sign': '🌳 EL VIEJO ROBLE',
    'scene.glass': 'Vaso',
    'scene.clean': '¡LIMPIAR!',
    'hint.wait': 'Espera a que se siente el primer cliente…',
    'hint.ready': '💡 ¡Listo! Haz clic en el cliente que pide {recipe}',
    'hint.ask': '💡 Pide {recipe}: toma {ingredients}'
  }
};
