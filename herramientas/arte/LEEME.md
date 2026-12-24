# Generadores de arte

Python 3 con `numpy`, `scipy`, `opencv-python` y `Pillow`. `arte.py` dibuja con Edge o Chrome sin ventana.

| Archivo | Qué hace | Destino de lo que genera |
|---|---|---|
| `defs.py` | Zonas, pivotes y ojos de cada personaje en sus tres vistas | (lo usa `cortar.py`) |
| `cortar.py` | Corta los PNG de los personajes en piezas y rellena lo que queda tapado | `*.png` y `esqueletos.json` → `Resources/Rig/`; `llama.png` → `Resources/Art/` |
| `arte.py` | Dibuja fondos, globos, efectos, piezas de la interfaz y retratos | `art/` → `Resources/Art/`; `ui/` → `Resources/UI/Art/` |

Desde la raíz del repo, con una carpeta de salida cualquiera (no se escribe nada en Unity; se revisa y se copia a mano):

```powershell
python herramientas/arte/cortar.py CantinaRoble/Assets/Resources $env:TEMP/cantina-rig
python herramientas/arte/arte.py CantinaRoble/Assets/Resources $env:TEMP/cantina-arte
```

**Cambiar o añadir un personaje:** guarda sus tres PNG en `Resources/Art/` (`<id>`, `<id>_lado`, `<id>_espalda`), marca sus zonas en `defs.py`, ejecuta `cortar.py` y copia el resultado. `RigTests` avisa si falta un personaje, una vista o una pieza.
