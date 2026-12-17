/**
 * ENGLISH (first translation, also the template for new languages).
 * ui:   every key of es.js (keep the {variables} and the <b> tags).
 * data: only the fields that change; anything missing falls back to Spanish. Proper names are left as they are.
 */
I18N.en = {
  name: 'English',
  data: {
    ingredients: {
      beer:   { name: 'Beer',   short: 'Be' },
      liquor: { name: 'Liquor', short: 'Lq' },
      soda:   { name: 'Soda',   short: 'So' },
      lemon:  { name: 'Lemon',  short: 'Lm' },
      ice:    { name: 'Ice',    short: 'Ic' },
      mint:   { name: 'Mint',   short: 'Mt' },
      honey:  { name: 'Honey',  short: 'Hn' }
    },
    recipes: {
      jarra_dorada:  { name: 'Golden Tankard',  desc: 'The usual. Ready in a second.' },
      clara_citrica: { name: 'Citrus Shandy',   desc: 'Beer with a tart twist for the heat.' },
      cuba_fuego:    { name: 'Red Fire',        desc: 'Strong liquor over ice.' },
      limonada:      { name: 'Fresh Lemonade',  desc: 'For those who still have a ride ahead.' },
      chispa_roja:   { name: 'Red Spark',       desc: 'Liquor with bubbles.' },
      laguna_azul:   { name: 'Blue Lagoon',     desc: "A traveler's favorite." },
      tonico_fresco: { name: 'Royal Tonic',     desc: 'They say a king once tasted this.' },
      agua_bosque:   { name: 'Forest Water',    desc: 'Tastes like a mountain morning.' },
      mojito_roble:  { name: 'Oak Mojito',      desc: 'Four ingredients and a good tip.' },
      hidromiel:     { name: 'Mead',            desc: 'The drink of old warriors.' },
      abrazo_abuelo: { name: "Grandpa's Hug",   desc: 'Cures the cold and almost everything else.' },
      nectar_reina:  { name: "Queen's Nectar",  desc: 'The priciest drink in the house.' },
      trueno_roble:  { name: 'Oak Thunder',     desc: 'Few ask for a second.' }
    },
    levels: {
      1: { name: 'The Apprentice',  tip: "Customers are extremely patient. Learn to mix at your own pace: we'll tell you what to do below." },
      2: { name: 'First Rounds',    tip: 'Soda arrives. Try carrying two glasses before heading to the tables.' },
      3: { name: 'Market Night',    tip: 'Three-ingredient drinks and bigger groups.' },
      4: { name: 'The Lumberjacks', tip: "Mint arrives. You'll no longer see the ingredients above each customer." },
      5: { name: 'Honey Fair',      tip: 'Honey arrives. Watch the urgent orders at the top.' },
      6: { name: 'The Grand Party', tip: 'The final night: a packed room and the full recipe book.' }
    },
    upgrades: {
      fast_boots:    { title: 'Quick Boots',     tag: 'Mobility',     desc: "Increases the bartender's movement speed by +25%." },
      extra_tray:    { title: 'Extra Tray',      tag: 'Capacity',     desc: 'Adds +1 hand slot to your inventory (up to a maximum of 4).' },
      eternal_ice:   { title: 'Eternal Ice',     tag: 'Patience',     desc: "Drinks stay cold: customers' patience drains 20% slower." },
      swing_bar:     { title: 'Swing Bar',       tag: 'Shortcut',     desc: 'Installs hidden gates: you can cross the counter at any point.' },
      generous_tips: { title: 'Generous Tips',   tag: 'Economy',      desc: 'Customers reward good service by paying +30% gold per drink.' },
      calm_bell:     { title: 'Calming Bell',    tag: 'Active Skill', desc: 'Grants a bell you can ring (Q key or click the HUD) that stops brawls and calms every table.' }
    },
    customers: {
      abuela: {
        label: 'Granny', blurb: 'very patient, modest tips',
        greet: ['Take your time, dear.', 'The usual, sweetheart.', 'Is there soup too?'],
        thanks: ['How kind.', 'God bless you.'],
        angry: ['In my day it was better!', 'What disrespect!']
      },
      lenador: {
        label: 'Lumberjack', blurb: 'no rush, no surprises',
        greet: ['A drink after the axe.', 'Thirsty as a forest!', 'My throat has gone dry.'],
        thanks: ["That's how it's done!", 'Good drink, old man.'],
        angry: ["I'm off to chop wood!", 'What a delay!']
      },
      bardo: {
        label: 'Bard', blurb: 'tips well and sings',
        greet: ['A drink for inspiration?', "I already wrote your song…", "One round and I'll dedicate a verse to you!"],
        thanks: ["I'll compose a ballad!", '♪ Oh, dear tavern ♪'],
        angry: ["This doesn't rhyme!", 'Such a sad ending…']
      },
      enano: {
        label: 'Dwarf', blurb: 'impatient, but pays very well',
        greet: ['Something strong, barkeep!', "Quick, I've got a mine to get to!", 'Make it a double!'],
        thanks: ['By my beard!', "Now that's drinking!"],
        angry: ['This is an insult!', "I'm going back to the mine!"]
      },
      mercader: {
        label: 'Merchant', blurb: 'the best tips, little time',
        greet: ['Time is money.', "I'm in a hurry, good man.", "Serve me and there'll be a tip."],
        thanks: ['Good business.', 'First-class service.'],
        angry: ["I'm losing money here!", 'What bad business!']
      },
      bruja: {
        label: 'Witch', blurb: 'orders odd things, generous tips',
        greet: ['Something… mysterious.', 'Make it bubble, please.', 'Make it a full-moon one.'],
        thanks: ['A delicious potion.', "It'll bring you luck."],
        angry: ["I'll give you the evil eye.", 'Frogs for you!']
      },
      pirata: {
        label: 'Pirate', blurb: 'demanding, good tips',
        greet: ['Rum, matey!', 'Land ahead… and thirst!', 'Serve me before I set sail.'],
        thanks: ['Arrr, well served!', 'By a thousand tides!'],
        angry: ['Overboard with him!', "I'm sailing without paying!"]
      }
    }
  },
  ui: {
    // ---- General ----
    'app.title': 'The Old Oak Tavern — Management Roguelike',
    'app.name': 'The Old Oak Tavern',
    'common.close': 'Close',
    'canvas.aria': 'The tavern hall. Move with the arrow keys and act with Space. In Settings you can turn on action buttons.',

    // ---- Top buttons ----
    'hud.settings.btn': '⚙️ Settings',
    'hud.settings.title': 'Settings and accessibility',
    'hud.pause.btn': '⏸️ Pause',
    'hud.pause.title': 'Pause (Escape or P)',
    'hud.book.btn': '📖 Recipes',
    'hud.book.title': 'Recipe book (R)',
    'hud.sound.btn': '🔊 Sound',
    'hud.mute.btn': '🔇 Muted',
    'hud.sound.title': 'Mute / Unmute sound',

    // ---- Main menu ----
    'menu.title1': 'The Tavern',
    'menu.title2': 'of the Old Oak',
    'menu.how': '❔ How to play',
    'menu.start': 'Open the Tavern!',
    'menu.continue': 'Continue: Night {n}',
    'menu.book': 'View recipes',
    'menu.settings': 'Settings and accessibility',
    'menu.pick': 'Choose your night',
    'token.locked.title': 'Night {n}: locked',
    'token.title': 'Night {n}: {name}',
    'token.locked.aria': 'Night {n}, locked. Beat night {prev} to unlock it',
    'token.aria': 'Night {n}, {name}, {stars} of 3 stars',

    // ---- How to play ----
    'help.title': '❔ How to play',
    'help.sub': 'Six nights, thirteen recipes and customers with less and less patience',
    'help.controls.h': '🕹️ Controls',
    'help.controls.p': 'Move with <b>WASD / Arrows</b> and act with <b>Space / E</b>, or <b>Click</b> bottles, the glass, the trash, customers and tables. <b>R</b> opens the recipe book and <b>P</b> pauses.',
    'help.mix.h': '🍹 Mixing and Serving',
    'help.mix.p': 'Grab ingredients from the shelf to build the recipe. At the top you see the <b>most urgent orders</b> and what each one needs. The trash discards the last glass.',
    'help.fight.h': '⚔️ Patience and Brawls',
    'help.fight.p': 'On the first night customers wait a long time; each night they wait less. If a table loses its patience, a <b>brawl</b> breaks out: clean it up. Reach the <b>quota</b> before closing time.',

    // ---- Night intro ----
    'intro.title': '🌙 Night {n}: {name}',
    'intro.stats': '⏳ Patience: <b>{patience}s</b> &nbsp; ⏱️ Duration: <b>{time}s</b> &nbsp; 💰 Quota: <b>${quota}</b>',
    'intro.newRecipe': "<b>New! {icon} {name}:</b> <span>{ingredients}</span> <b style='color:#fbbf24;'>(${price})</b>",
    'intro.newCustomer': '<b>{icon} Arriving: {label}</b> <span>{blurb}</span>',
    'intro.go': 'Start the night',
    'intro.menu': 'Menu',

    // ---- Recipe book ----
    'book.title': '📖 Old Oak Recipe Book',
    'book.sub': 'The game is paused while you read',
    'book.locked': 'Discovered on night {n}',

    // ---- Settings ----
    'settings.title': '⚙️ Settings and accessibility',
    'settings.sub': 'Changes apply instantly and are saved. The game waits while you are here.',
    'settings.lang': '🌐 Idioma / Language',
    'settings.see': '👁️ See',
    'settings.textsize': 'Text size',
    'settings.size.normal': 'Normal',
    'settings.size.large': 'Large',
    'settings.size.xlarge': 'Extra large',
    'settings.contrast': 'High contrast',
    'settings.letters': 'Letters on ingredients',
    'settings.letters.help': "So you don't rely on color alone: {letters}.",
    'settings.hints': 'Show ingredients on every night',
    'settings.calm': 'Reduce motion and flashes',
    'settings.hear': '🔊 Hear',
    'settings.volume': 'Volume',
    'settings.music': 'Tavern music',
    'settings.ambience': 'Ambience (fire and murmurs)',
    'settings.captions': 'Sound captions',
    'settings.control': '🕹️ Controls',
    'settings.panel': 'On-screen action buttons',
    'settings.panel.help': 'Lets you play with Tab and Enter only, by voice, or with a screen reader.',
    'settings.shortcuts': 'One-key shortcuts (WASD, E, Q, R, P)',
    'settings.shortcuts.help': 'Arrows, Space and Escape always work.',
    'settings.pace': '⏳ Pace',
    'settings.patience': 'Customer patience',
    'settings.pat.normal': 'Normal',
    'settings.pat.more': '50% more',
    'settings.pat.double': 'Double',
    'settings.pat.none': 'Unlimited',
    'settings.noclock': 'Play without a clock',
    'settings.noclock.help': 'Without a clock, the night ends when you reach the quota.',
    'settings.done': 'Done',
    'settings.reset': 'Reset settings',
    'settings.progress': 'Erase progress',
    'settings.reset.done': 'Settings reset',
    'settings.progress.done': 'Progress erased',
    'settings.progress.confirm': 'Erase unlocked nights and stars? This cannot be undone.',

    // ---- Pause ----
    'pause.title': '⏸️ Pause',
    'pause.resume': 'Resume',
    'pause.settings': '⚙️ Settings',
    'pause.book': '📖 Recipes',
    'pause.menu': 'Quit to menu',
    'pause.menu.confirm': 'Quit to the menu? The current night will be lost.',

    // ---- Upgrades between nights ----
    'upgrade.title': '🌙 Night {n} Complete! {stars}',
    'upgrade.sub': 'Earned: ${money} / Quota: ${quota} — Pick 1 upgrade for Night {next}',
    'upgrade.sub.default': 'Pick a permanent upgrade for your tavern before the next round',
    'upgrade.heading': '🌙 Night Cleared!',

    // ---- Victory ----
    'victory.aria': 'Legend of the Old Oak',
    'victory.title1': 'Legend!',
    'victory.title2': 'of the Old Oak',
    'victory.text': 'You beat all {n} nights! The Old Oak Tavern is now a legend.',
    'victory.tip': 'You unlocked endless mode: every night will be harder than the last.',
    'victory.endless': 'Keep going in endless mode',
    'victory.menu': 'Back to menu',

    // ---- Game over ----
    'gameover.aria': 'Tavern shut down',
    'gameover.title1': 'Tavern',
    'gameover.title2': 'Shut Down',
    'gameover.reason.default': 'Your reputation fell to 0% after too many disturbances.',
    'gameover.retry': 'Retry this night',
    'gameover.menu': 'Back to menu',
    'gameover.brawls': 'The brawls in the hall ruined your tavern\'s reputation.',
    'gameover.left': 'Too many customers left without being served.',
    'gameover.quota': 'You missed the quota on Night {n} (${money} / ${quota}).',
    'gameover.tip1': 'Tip: take the orders with the red ring first.',
    'gameover.tip2': 'Tip: carry two glasses at once to save trips.',
    'gameover.tip3': "Tip: a table in a brawl doesn't pay; clean it up before the problem grows.",
    'gameover.tip4': 'Tip: the recipe book (R) shows all the ingredients.',
    'gameover.tip5': 'Tip: the Eternal Ice and Quick Boots upgrades give you more breathing room.',
    'gameover.tip6': 'Tip: in Settings you can give customers more patience.',

    // ---- Stats (victory and game over) ----
    'stat.nights': '🌙 Nights cleared',
    'stat.stars': '⭐ Stars earned',
    'stat.starsValue': '{n} of {total}',
    'stat.served': '🍹 Drinks served',
    'stat.gold': '🪙 Total gold',
    'stat.nightFell': '🌙 Night you fell',
    'stat.raised': '💰 Earned this night',
    'stat.raisedValue': '${money} of ${quota}',

    // ---- Endless nights ----
    'level.endless.name': 'Endless Night {n}',
    'level.endless.tip': 'Endless mode: hold out as long as you can.',

    // ---- Action panel (accessibility) ----
    'panel.aria': 'Action buttons',
    'panel.take': 'Take ingredient',
    'panel.serve': 'Serve and other actions',
    'panel.noOrder': 'no order',
    'panel.bar': 'Bar {n}: {order}',
    'panel.tableClean': 'Table {n}: clean up brawl',
    'panel.table': 'Table {n}: {order}',
    'panel.glass': 'Leave or take the glass on the bar',
    'panel.trash': 'Throw away last glass',
    'panel.bell': '🔔 Calming bell ({n})',
    'panel.mix': 'mix of {ingredients}',
    'panel.holding': 'Carrying: {hands}{bar}',
    'panel.nothing': 'nothing',
    'panel.and': ' and ',
    'panel.onBar': ' · On the bar: {glass}',

    // ---- Places (for screen readers) ----
    'place.stool': 'bar {n}',
    'place.table': 'table {n}',

    // ---- Screen reader announcements ----
    'announce.timeLeft': '{n} seconds left',
    'announce.order': '{type} {customer} orders {recipe} at {place}: {ingredients}. Says: {line}',
    'announce.urgent': 'Urgent: {recipe} at {place}',

    // ---- Sound captions ----
    'caption.pour': 'Liquid pouring',
    'caption.coins': 'Coins',
    'caption.bell': 'Bell',
    'caption.brawl': 'Thump and shouting',
    'caption.meow': 'Meow',
    'caption.trash': 'Glass into the trash',

    // ---- Floating texts in the hall ----
    'float.purr': '💗 Purr…',
    'float.brawl': '💥 BRAWL! -{penalty}% Rep.',
    'float.bell': '🔔 Calming Bell!',
    'float.left': '😠 Walked out! -{penalty}% Rep.',
    'float.discarded': '🗑️ Discarded',
    'float.emptied': '🗑️ Glass emptied',
    'float.picked': '🥂 Glass picked up',
    'float.onBar': 'On the bar',
    'float.cleaned': '✨ Table cleaned!',
    'float.locked': '🔒 {name}: night {level}',
    'float.discovered': '✨ {name}',
    'float.added': '+ {name}',
    'float.addedBar': '+ {name} (Bar)',
    'float.full': 'Hands full!',

    // ---- Drawn on the canvas ----
    'hud.night': '🌙 Night {n}',
    'hud.noClock': '⏱️ No clock',
    'hud.noOrders': 'No pending orders · press R to see the recipe book',
    'hud.bar': 'Bar',
    'hud.table': 'Table {n}',
    'hud.bell': '🔔 Calm ({n}) [Q]',
    'scene.sign': '🌳 THE OLD OAK',
    'scene.glass': 'Glass',
    'scene.clean': 'CLEAN UP!',
    'hint.wait': 'Wait for the first customer to sit down…',
    'hint.ready': '💡 Ready! Click the customer who ordered {recipe}',
    'hint.ask': '💡 Orders {recipe}: grab {ingredients}'
  }
};
