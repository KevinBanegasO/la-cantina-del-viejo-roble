using UnityEditor;
using UnityEngine;

namespace Cantina.EditorTools
{
    /// <summary>
    /// Ajustes de importacion del arte generado por herramientas/ (esqueletos y piezas dibujadas por codigo):
    /// Resources/Rig son atlas que se reducen mucho en pantalla, asi que llevan mipmaps para no parpadear al moverse.
    /// Al resto solo se le aplican la primera vez (sin .meta): los cambios hechos a mano en el inspector se respetan.
    /// </summary>
    public class ArtImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            var t = (TextureImporter)assetImporter;
            if (assetPath.Contains("/Resources/Rig/"))
            {
                t.textureType = TextureImporterType.Default;
                t.alphaIsTransparency = true;
                t.npotScale = TextureImporterNPOTScale.None;
                t.mipmapEnabled = true;
                t.mipMapBias = -0.6f;
                t.filterMode = FilterMode.Trilinear;
                t.wrapMode = TextureWrapMode.Clamp;
                t.textureCompression = TextureImporterCompression.CompressedHQ;
                t.maxTextureSize = 2048;
                return;
            }
            bool ours = assetPath.Contains("/Resources/Art/") || assetPath.Contains("/Resources/UI/Art/");
            if (!ours || !t.importSettingsMissing) return;
            t.textureType = TextureImporterType.Sprite;
            t.spriteImportMode = SpriteImportMode.Single;
            t.spritePixelsPerUnit = 100f;
            t.alphaIsTransparency = true;
            t.mipmapEnabled = false;
            t.wrapMode = TextureWrapMode.Clamp;
            t.maxTextureSize = 2048;
            // Los fondos van comprimidos en alta calidad; las piezas pequenas, sin comprimir (los contornos quedan limpios)
            t.textureCompression = assetPath.Contains("_fondo") ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        }
    }
}
