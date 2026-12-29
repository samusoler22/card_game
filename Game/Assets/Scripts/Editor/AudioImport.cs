using UnityEditor;
using UnityEngine;

namespace CardGame.EditorTools
{
    /// <summary>Los efectos se cargan enteros, para que suenen sin demora; la música se lee del disco de a poco.</summary>
    public sealed class AudioImport : AssetPostprocessor
    {
        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(ProjectSetup.AudioFolder)) return;
            var importer = (AudioImporter)assetImporter;
            bool music = assetPath.Contains("/Musica/");
            importer.forceToMono = !music && !assetPath.Contains("Victory");
            importer.loadInBackground = music;
            var settings = importer.defaultSampleSettings;
            settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = music ? 0.6f : 0.8f;
            importer.defaultSampleSettings = settings;
        }
    }
}
