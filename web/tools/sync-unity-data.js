// Copia export/*.json al proyecto de Unity (Assets/Resources/Data) para que GameDatabase los cargue en runtime.
// Uso: npm run sync-unity   (regenera export/ -datos e idiomas- antes de copiar)
// Ruta del proyecto Unity: ../CantinaRoble, o la variable de entorno UNITY_PROJECT.
const fs = require('fs');
const path = require('path');
const { execFileSync } = require('child_process');

const root = path.join(__dirname, '..');
const unity = process.env.UNITY_PROJECT || path.join(root, '..', 'CantinaRoble');
if (!fs.existsSync(path.join(unity, 'ProjectSettings'))) {
  console.error('No encuentro el proyecto Unity en ' + unity + ' (usa UNITY_PROJECT=ruta).');
  process.exit(1);
}
execFileSync(process.execPath, [path.join(__dirname, 'export-data.js')], { stdio: 'ignore' });
execFileSync(process.execPath, [path.join(__dirname, 'export-i18n.js')], { stdio: 'ignore' });

const out = path.join(unity, 'Assets', 'Resources', 'Data');
fs.mkdirSync(out, { recursive: true });
for (const f of fs.readdirSync(path.join(root, 'export')).filter(f => f.endsWith('.json'))) {
  fs.copyFileSync(path.join(root, 'export', f), path.join(out, f));
  console.log('-> ' + path.join('Assets/Resources/Data', f));
}
