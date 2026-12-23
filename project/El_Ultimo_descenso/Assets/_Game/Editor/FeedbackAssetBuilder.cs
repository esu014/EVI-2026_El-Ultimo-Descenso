using UnityEditor;
using UnityEngine;

namespace ElUltimoDescenso.Editor
{
    public static class FeedbackAssetBuilder
    {
        public static void ConfigureAudio()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_Game/Audio" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                bool music = System.IO.Path.GetFileName(path).StartsWith("Music");
                var settings = importer.defaultSampleSettings;
                settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
                settings.quality = .75f; settings.preloadAudioData = !music; importer.defaultSampleSettings = settings;
                importer.forceToMono = false; importer.loadInBackground = music;
                importer.SaveAndReimport();
            }
            AssetDatabase.SaveAssets(); Debug.Log("FEEDBACK_AUDIO_CONFIGURED");
        }
    }
}
