using UnityEngine;
using UnityEditor;

public class AutoAndroidSpriteSettings : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        TextureImporter importer = (TextureImporter)assetImporter;

        if (importer.textureType == TextureImporterType.Sprite)
        {
            TextureImporterPlatformSettings android = new TextureImporterPlatformSettings();

            android.name = "Android";
            android.overridden = true;
            android.maxTextureSize = 2048;
            android.resizeAlgorithm = TextureResizeAlgorithm.Mitchell;
            android.format = TextureImporterFormat.ASTC_6x6;
            android.compressionQuality = (int)TextureImporterCompression.Compressed;

            importer.SetPlatformTextureSettings(android);
        }
    }
}
