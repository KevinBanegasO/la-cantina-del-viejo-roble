# Traducción

Idioma original: **español**. Estado actual: los textos **siguen escritos dentro del código** (no hay sistema i18n todavía).

## Dónde están los textos

1. **`src/js/data/*.js`** — nombres y descripciones de recetas, ingredientes, noches, mejoras y clientes (frases `greet`, `thanks`, `angry`).
   Es la parte grande y ya está separada de la lógica; se exporta a `export/*.json`.
2. **`index.html`** — títulos, reglas ("Cómo se juega"), ajustes, botones y etiquetas `aria-label`.
3. **`src/js/**`** — mensajes de juego (texto flotante, anuncios para lector de pantalla, pistas, consejos de game over, HUD en canvas).

`docs/textos.csv` es un inventario **aproximado** (≈310 textos) con archivo y línea. Se regenera con:

```powershell
npm run extract-strings
```

Es búsqueda por patrones: puede traer ruido y no ve textos formados con variables (p. ej. `` `pide ${receta}` ``); úsalo como lista de trabajo, no como verdad absoluta.

## Dos caminos

**A. Seguir en web (JS):** crear `src/js/i18n/` con un diccionario por idioma (`es.js`, `en.js`…) y una función `t('clave', {vars})`;
sustituir los textos del CSV por claves; para el HTML, atributos `data-i18n`. Los datos de `data/*.js` pasarían a tener
`name` → `nameKey`. Es un cambio mecánico pero extenso (≈310 puntos).

**B. Ir directo a Unity:** no traducir en la web. Importar `export/*.json` y el CSV a **Unity Localization** (String Tables)
y hacer allí la traducción. Si el destino real es Unity, esta es la opción más barata.

## Cosas a tener en cuenta al traducir

- **Letras de ingredientes** (accesibilidad): `Ce, Lc, So, Li, Hi, Me, Mi` son abreviaturas en español (`short` en `ingredients.js`); hay que redefinirlas por idioma.
- **Género y plurales**: hay textos con "tragos servidos", "noche(s)", "estrellas"; usar formas plurales del sistema de localización.
- **Nombres propios** de clientes (`names`) y de recetas pueden dejarse o adaptarse; decídelo una vez.
- **Emojis** se usan como iconos; en Unity conviene reemplazarlos por sprites (las fuentes TMP no siempre los incluyen).
- **Ancho de texto**: algunos rótulos se dibujan en canvas con tamaño fijo; otros idiomas pueden desbordar.
- **Lector de pantalla**: los `announce(...)` y `aria-label` también son texto traducible.
