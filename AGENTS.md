# Guía para agentes y colaboradores

Proyecto: **La Cantina del Viejo Roble**, roguelike de gestión 2D. Existe una versión web completa (`web/`) y se está portando a Unity (`CantinaRoble/`).

## Protocolo de cada sesión

1. **Lee [Estado.md](Estado.md)** entero: fase activa, siguiente paso, bloqueos y decisiones.
2. Trabaja en la fase activa. Si el usuario pide otra cosa, hazlo y deja anotado en Estado.md que se salió del plan.
3. **Verifica** antes de declarar algo hecho: compilar, correr pruebas, ver el resultado. Si no pudiste verificar, dilo claramente.
4. **Actualiza Estado.md** al terminar: casillas, «Ahora mismo», fecha y una línea en el Registro (qué y cómo se verificó). Nunca marques ✅ sin verificación.
5. **Commit y push al cerrar cada fase** (permiso permanente del usuario, dado el 2026-12-17): cuando una fase quede verificada y Estado.md actualizado, haz `git commit` y `git push` a `main` para no perder progreso. Mensajes claros en español (`Fase N: …`; `Estado: …` si solo cambia el estado). Fuera de ese momento (a mitad de fase, ramas, `--force`, borrar o publicar otra cosa) no hagas commit ni push sin que el usuario lo pida.

## Estructura del repo

```
Estado.md             plan por fases y registro (archivo vivo)
AGENTS.md / CLAUDE.md esta guía
web/                  juego original en JavaScript (referencia de reglas); ver web/README.md y web/docs/
CantinaRoble/         proyecto Unity 6000.6.4f1, URP 2D
recursos-originales/  HTML y arte de partida, solo como referencia
herramientas/arte/    generadores en Python de los esqueletos y del arte de Unity; ver su LEEME.md
.github/workflows/    publicación de web/ en GitHub Pages
```

Carpeta de trabajo local: `D:\WORK\Unity\la-cantina-del-viejo-roble` (Windows, PowerShell). La antigua del Escritorio ya no existe.

## Reglas del proyecto

- **La web es la referencia.** Si una regla de Unity difiere de la web, es un fallo salvo que Estado.md diga lo contrario.
- **Flujo de datos:** edita `web/src/js/data/*.js` → `npm run sync-unity` (en `web/`) → `CantinaRoble/Assets/Resources/Data/*.json`. No edites los JSON a mano.
- **Reglas en C# puras y probadas:** la lógica va en `Assets/Scripts/Rules/` con pruebas en `Assets/Tests/EditMode/`. Los `MonoBehaviour` solo conectan la escena con las reglas.
- **Textos por clave:** en la web usa `t('clave')` o `data-i18n` y ejecuta `npm run check-i18n`; en Unity usa `Loc.T("clave")` (`Assets/Scripts/Data/Loc.cs`; las claves nuevas solo de Unity van en `web/tools/unity-strings.js`). Nada de texto fijo.
- **Unity:** commitea los `.meta`; no commitees `Library/`, `Temp/`, `Logs/`, `UserSettings/` (ya están en `.gitignore`).
- **Idioma:** documentación y mensajes de commit en español; el código y los identificadores, como ya están.

## Comandos útiles

```powershell
# En web/
npm run serve            # juego web en http://localhost:8080
npm run check-i18n       # idiomas completos y coherentes
npm run export-data      # regenera web/export/*.json
npm run sync-unity       # copia los datos a Unity (Assets/Resources/Data)
```

Pruebas de Unity: *Window → General → Test Runner → EditMode → Run All*. Estado de referencia: 102/102 en verde (2026-12-24).

Con el editor **cerrado**, un agente puede compilar y pasar las pruebas sin abrir la ventana (tarda un par de minutos; código de salida 0 = todo en verde):

```powershell
Start-Process -Wait -FilePath "C:\Program Files\Unity\Hub\Editor\6000.6.4f1\Editor\Unity.exe" -ArgumentList "-batchmode","-nographics","-projectPath","D:\WORK\Unity\la-cantina-del-viejo-roble\CantinaRoble","-runTests","-testPlatform","EditMode","-testResults","$env:TEMP\cantina-tests.xml","-logFile","$env:TEMP\cantina-tests.log"
```

Ojo: al ejecutarse así, Unity puede reescribir `ProjectSettings/ProjectSettings.asset` (el 2026-12-24 quitó `SENTIS_ANALYTICS_ENABLED` de los símbolos). Revisa `git diff` al terminar y deshaz lo que no sea tuyo.

## Unity MCP

El MCP de Unity permite a un agente crear escenas, objetos y scripts dentro del editor.
1. Abre `CantinaRoble/` en Unity (*Project Settings → AI → Unity MCP Server*: **Unity Bridge = Running**; activa las herramientas `ManageScene`, `ManageGameObject`, `ManageAsset`, `ManageScript`, `ApplyTextEdits`, `ScriptApplyEdits`, `ValidateScript`).
2. Copia `CantinaRoble/.mcp.json.example` a `CantinaRoble/.mcp.json` (ese archivo está en `.gitignore`: lleva rutas de tu PC) y abre la sesión del agente con `CantinaRoble/` como carpeta de trabajo.
3. Acepta la **Pending Connection** en Unity.
Sin MCP también se puede trabajar: escribir C# y datos directamente en `Assets/` y dejar que Unity importe al recuperar el foco.

## Trampas conocidas

- **Unity no importa hasta que la ventana del editor tiene foco.** Para ver si compiló: `CantinaRoble/Logs/Editor.log` (buscar `error CS`) y que existan `Library/ScriptAssemblies/Cantina*.dll`.
- **`float` vs `double`:** los multiplicadores llegan como `float` en C# y como `double` en JS; `GameRules.Payout` redondea a 4 decimales para igualar a la web.
- **Web:** los scripts son clásicos y **el orden en `index.html` importa**; una variable local llamada `t` tapa la función de traducción `t()`; un `url()` dentro de una variable CSS se resuelve respecto a `src/css/styles.css`.
- **Coordenadas:** la web usa Y hacia abajo (1000×600 px); Unity, Y hacia arriba. Convierte siempre con `CanvasSpace`.
- **Registros `[Balance]`:** al jugar en el editor salen en `CantinaRoble/Logs/Editor.log`; al jugar el `.exe`, en `%USERPROFILE%\AppData\LocalLow\DefaultCompany\CantinaRoble\Player.log` (y `Player-prev.log`). Ahí mismo están `progress.json` y `settings.json`.
