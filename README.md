# La Cantina del Viejo Roble

Roguelike de gestión en 2D: sirve tragos combinando ingredientes, atiende a clientes con personalidades distintas,
evita que las mesas se líen a golpes y haz famosa tu taberna a lo largo de 6 noches (y un modo infinito).

- 6 noches · 7 ingredientes · 13 recetas · 7 tipos de cliente · 6 mejoras permanentes
- Idiomas: español e inglés (se cambia en Ajustes)
- Pensado con accesibilidad: alto contraste, subtítulos de sonido, botones de acción en pantalla, paciencia ajustable
- Hecho con JavaScript puro y `<canvas>`; sin dependencias ni instalación

## Jugar

Abre `index.html` en el navegador, o con servidor local:

```powershell
npm run serve
```

Luego entra a http://localhost:8080.

Con GitHub Pages activado (Settings → Pages → `main` / root) el juego queda en
`https://TU-USUARIO.github.io/la-cantina-del-viejo-roble/`.

## Controles

| Acción | Teclas |
|---|---|
| Moverse | WASD / Flechas |
| Interactuar | Espacio / E (o clic en botellas, vaso, basura, clientes y mesas) |
| Campana de calma (si la tienes) | Q |
| Recetario / Pausa | R / P (o Escape para pausar) |

## Estructura del proyecto

```
index.html          pantallas + carga de scripts
src/css/            estilos
src/js/             código (core, game, render, ui, audio), src/js/data (reglas en datos) y src/js/i18n (idiomas)
assets/ui/          imágenes del menú
export/             datos en JSON para Unity (generados)
docs/               arquitectura, guía de porte a Unity, guía de traducción
tools/              scripts de Node (export-data, extract-strings)
```

## Documentación

- [Arquitectura y reglas](docs/ARQUITECTURA.md)
- [Guía de porte a Unity](docs/UNITY.md)
- [Traducción / localización](docs/TRADUCCION.md)

## Herramientas

```powershell
npm run export-data       # regenera export/*.json desde src/js/data
npm run check-i18n        # comprueba que los idiomas estén completos
npm run extract-strings   # busca textos en español que sigan escritos en el código
```

## Licencia

Pendiente de definir por el autor. Hasta entonces, todos los derechos reservados.
