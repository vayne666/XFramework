using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
namespace XEditor {
    public class AudioSetting : ImportSetting {
        public bool forceToMono = false;
        public bool loadInBackGround = false;
        public bool ambisonic = false;

        [TabGroup("Android")]
        [HideLabel]
        public AudioPlatformSetting android;
        [TabGroup("IOS")]
        [HideLabel]
        public AudioPlatformSetting ios;
        [TabGroup("Windows")]
        [HideLabel]
        public AudioPlatformSetting windows;

        public override void OnImport(string path) {
            OnImport(GetImporter(path));
        }
        public override void OnImport(AssetImporter assetImporter) {
            if (assetImporter == null) return;
            AudioImporter importer = assetImporter as AudioImporter;
            if (importer == null) return;

            importer.forceToMono = forceToMono;
            importer.loadInBackground = loadInBackGround;
            importer.ambisonic = ambisonic;
            importer.preloadAudioData = false;
            if (android.overridden) SetPlatformSetting(importer, AssetImportConst.Android, android);
            if (ios.overridden) SetPlatformSetting(importer, AssetImportConst.IPhone, ios);
            if (windows.overridden) SetPlatformSetting(importer, AssetImportConst.Standalone, windows);
        }

        private static void SetPlatformSetting(AudioImporter importer, string name, AudioPlatformSetting setting) {
            AudioImporterSampleSettings settings = new AudioImporterSampleSettings();
            settings.loadType = setting.loadType;
            settings.compressionFormat = setting.compressionFormat;
            settings.sampleRateSetting = setting.rateSetting;
            settings.quality = setting.quality;
            importer.SetOverrideSampleSettings(name, settings);
        }
    }

    [System.Serializable]
    public class AudioPlatformSetting {
        public bool overridden = false;
        public AudioClipLoadType loadType = AudioClipLoadType.DecompressOnLoad;
        public bool preloadAudioData = false;
        public AudioCompressionFormat compressionFormat = AudioCompressionFormat.PCM;
        [ShowIf("compressionFormat", AudioCompressionFormat.Vorbis)]
        [Range(0, 100)]
        public int quality;
        public AudioSampleRateSetting rateSetting = AudioSampleRateSetting.PreserveSampleRate;
    }
}