# La Cantina del Viejo Roble

Roguelike de gestión en 2D: sirve tragos combinando ingredientes, atiende a clientes con personalidades distintas,
evita que las mesas se líen a golpes y haz famosa tu taberna a lo largo de 6 noches (y un modo infinito).

- **`web/`** — versión jugable en el navegador (JavaScript puro, español e inglés, con accesibilidad).
- **`CantinaRoble/`** — porte a Unity 6 en curso.
- **[Estado.md](Estado.md)** — plan por fases y estado actual. Empieza aquí.
- **[AGENTS.md](AGENTS.md)** — guía de trabajo para colaboradores y agentes.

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

## Licencia

Pendiente de definir por el autor. Hasta entonces, todos los derechos reservados.
