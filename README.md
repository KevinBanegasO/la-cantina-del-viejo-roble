# La Cantina del Viejo Roble

Roguelike de gestión en 2D: sirve tragos combinando ingredientes, atiende a clientes con personalidades distintas,
evita que las mesas se líen a golpes y haz famosa tu taberna. Cada noche pide más oro que la anterior y el juego no
termina: si pierdes, vuelves a la noche 1 pero conservas las mejoras, los ingredientes y las recetas que compraste.

- **`web/`** — versión jugable en el navegador (JavaScript puro, español e inglés, con accesibilidad).
- **`CantinaRoble/`** — versión de escritorio en Unity 6 (la principal).
- **[Estado.md](Estado.md)** — plan por fases y estado actual. Empieza aquí.
- **[AGENTS.md](AGENTS.md)** — guía de trabajo para colaboradores y agentes.

## Descargar el juego (Windows)

Baja el `.zip` de la última versión desde [Releases](https://github.com/KevinBanegasO/la-cantina-del-viejo-roble/releases/latest),
descomprímelo completo y abre `LaCantinaDelViejoRoble.exe` (Windows 64 bits). No hace falta instalar nada.

Lista de cambios por versión: [CHANGELOG.md](CHANGELOG.md).

## Construir la versión de Windows

1. En Unity: menú *Cantina → Construir para Windows* (sale en `CantinaRoble/Builds/Windows/`).
2. Copia **toda** la carpeta `Windows` (no solo el `.exe`) y abre `LaCantinaDelViejoRoble.exe`.
3. Para publicar una versión nueva en Releases: `.\tools\publish-release.ps1 -Version X.Y.Z -NoPublish` crea el `.zip`, y se sube a mano en la web de Releases; con GitHub CLI y sin `-NoPublish` lo publica solo (ver el encabezado del script).

## Cómo se juega (Unity)

- **Moverte:** WASD o flechas; o clic / toque en el suelo. **Usar:** Espacio, E o A del mando; o clic en botellas, vaso, basura, clientes y mesas.
- Toma ingredientes de las botellas, mézclalos en el vaso de la barra y sirve la bebida a quien la pidió (el globo de cada cliente dice qué quiere).
- Cada noche el local cobra una cuota de oro: lo primero que ganas la paga y solo es tuyo lo que pase de ella. Los clientes pierden la paciencia y las mesas pueden liarse a golpes: límpialas.
- **T:** taller del tabernero (mejoras por niveles con oro) · **M:** mercado (ingredientes y recetas con oro). Los dos pausan la noche. Al terminar la noche eliges entre mejoras grandes.
- **R:** recetario · **Q:** campana de calma · **Esc / P:** pausa.

## Accesibilidad

Ajustes → «Ajustes y accesibilidad»: alto contraste, texto en 3 tamaños, reducir movimiento, subtítulos de sonidos,
letras en los ingredientes, paciencia ajustable, modo sin reloj, español e inglés. Se maneja con teclado, mando, ratón o toque.
Lector de pantalla: el juego envía avisos (pedidos, sonidos, selección de menús) a través de `UnityEngine.Accessibility`, pero depende de que Unity lo soporte en la plataforma y no se ha probado con un lector real. Los controles no se pueden reasignar.

## Jugar la versión web

Abre `web/index.html` en el navegador, o con servidor local:

```powershell
cd web
npm run serve
```

Con GitHub Pages activado (*Settings → Pages → Source: GitHub Actions*), la web se publica sola en
`https://TU-USUARIO.github.io/NOMBRE-DEL-REPO/`.

## Trabajar en el proyecto de Unity

Necesitas Unity **6000.6.4f1** (Unity Hub → abrir la carpeta `CantinaRoble/`). Los datos del juego se generan desde la web:
ver [web/docs/UNITY.md](web/docs/UNITY.md) y [AGENTS.md](AGENTS.md).

## Licencia y créditos

Todos los derechos reservados (ver [LICENSE](LICENSE)). Créditos de arte, audio y herramientas en [CREDITOS.md](CREDITOS.md).
