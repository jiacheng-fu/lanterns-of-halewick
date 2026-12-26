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
        if (assetPath.Contains("/Resources/UI/") || assetPath.EndsWith("logo.png")) t.filterMode = FilterMode.Bilinear;
    }
    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith("Assets/RPG/Resources/Audio")) return; var a = (AudioImporter)assetImporter; bool music = assetPath.Contains("/Music/"); var s = a.defaultSampleSettings; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = music ? .55f : .7f; s.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad; a.defaultSampleSettings = s; a.loadInBackground = music;
    }
}
