using UnityEditor;
using UnityEngine;
/// Keeps pixel art crisp: no blur, no compression, no resizing.
class ArtImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/RPG/Resources/")) return;
        var t = (TextureImporter)assetImporter; t.textureType = TextureImporterType.Default; t.npotScale = TextureImporterNPOTScale.None; t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed; t.mipmapEnabled = false; t.alphaIsTransparency = true; t.wrapMode = TextureWrapMode.Clamp;
    }
}
