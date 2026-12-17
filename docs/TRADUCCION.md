# Traducción (i18n)

El juego ya tiene sistema de idiomas. Idioma original: **español**. Idiomas incluidos: **español** y **inglés**.
El jugador elige idioma en **Ajustes → 🌐 Idioma / Language** (se guarda en el navegador; por defecto usa el idioma del navegador si está disponible).

## Cómo funciona

| Qué | Dónde |
|---|---|
| Núcleo (`t()`, traducción del HTML y de los datos) | `src/js/i18n/i18n.js` |
| Español: textos de interfaz y mensajes | `src/js/i18n/es.js` (`ui`) |
| Inglés: interfaz **y** datos | `src/js/i18n/en.js` (`ui` + `data`) |
| Español de los datos (recetas, ingredientes, noches, mejoras, clientes) | `src/js/data/*.js` (es la fuente; los otros idiomas lo sobreescriben) |
| HTML estático | atributos `data-i18n`, `data-i18n-html`, `data-i18n-attr` en `index.html` |

- `t('clave', { variable: valor })` busca en el idioma actual, si falta cae al español y si tampoco existe devuelve la clave.
- Las variables se escriben `{asi}` y **deben conservarse** en la traducción. Los textos `*-html` pueden llevar `<b>`.
- **Datos**: `en.js` → `data` solo lista los campos que traduce (`name`, `desc`, `tip`, `greet`…). Lo que falte queda en español.
  Los nombres propios de clientes (`names`) no se traducen. Las noches se identifican por posición (`1` a `6`).
- Al cambiar de idioma se reaplican los datos, el HTML y el menú; las pantallas ya construidas (p. ej. una noche en curso)
  muestran el cambio en lo siguiente que se genere.

## Añadir un idioma (p. ej. portugués)

1. Copia `src/js/i18n/en.js` a `src/js/i18n/pt.js`, cambia `I18N.en` por `I18N.pt` y traduce `name`, `data` y `ui`.
2. Añade `<script src="src/js/i18n/pt.js"></script>` en `index.html`, junto a `es.js` y `en.js`.
3. Añade `<option value="pt">Português</option>` al `<select data-setting="lang">` de Ajustes.
4. Ejecuta la comprobación:

```powershell
npm run check-i18n
```

Verifica que no falten ni sobren claves, que las `{variables}` coincidan con el español, que todos los ingredientes, recetas, noches,
mejoras y clientes tengan traducción, que cada cliente tenga el mismo número de frases y que las letras de ingredientes no se repitan.

## Cosas a tener en cuenta al traducir

- **Letras de ingredientes** (`short`): sirven para no depender del color; deben ser únicas por idioma.
- **Plurales y género**: no hay plurales automáticos; los textos con números ("{n} segundos") hay que redactarlos de forma neutra.
- **Ancho de texto**: parte del texto se dibuja en el canvas con ancho fijo; las traducciones largas se comprimen o se cortan.
- **Emojis**: están dentro de las cadenas; se pueden cambiar por idioma.
- **Lector de pantalla**: `announce.*` y los `aria-label` también son texto traducible y ya están en los diccionarios.

## Detectar textos sueltos

```powershell
npm run extract-strings
```

Busca textos en español que sigan escritos en el código fuera de `i18n/` y `data/` y los lista en `docs/textos-pendientes.csv`.
Hoy solo queda ruido (formatos como `"${n}%"` y la cabecera por defecto del HTML).

## En Unity

Si el destino final es Unity, usa el paquete **Localization**: crea las String Tables a partir de `es.js`/`en.js` (clave → texto)
y de `export/*.json` para los datos. Las claves (`menu.start`, `float.brawl`…) pueden mantenerse tal cual.
