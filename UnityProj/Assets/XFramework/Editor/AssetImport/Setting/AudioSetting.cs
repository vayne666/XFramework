using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;

namespace XFramework.Editor {
    public class AudioSetting : ImportSetting {
        public WarpBool forceToMono;
        public WarpBool loadInBackGround;
        public WarpBool ambisonic;
        public WarpBool preloadAudioData;



        [TabGroup("Default")]
        [HideLabel]
        public AudioPlatformSetting def;

        [TabGroup(nameof(PlatformName.Android))]
        [HideLabel]
        public AudioPlatformSetting android;
        [TabGroup(nameof(PlatformName.iPhone))]
        [HideLabel]
        public AudioPlatformSetting iPhone;
        [TabGroup(nameof(PlatformName.Standalone))]
        [HideLabel]
        public AudioPlatformSetting standalone;
        [TabGroup(nameof(PlatformName.WebGL))]
        [HideLabel]
        public AudioPlatformSetting webGL;


        public override void OnImport(AssetImporter assetImporter) {
            if (assetImporter == null) return;
            AudioImporter importer = assetImporter as AudioImporter;
            if (importer == null) return;

            if (forceToMono != WarpBool.None) importer.forceToMono = GetBoolValue(forceToMono);
            if (forceToMono != WarpBool.None) importer.loadInBackground = GetBoolValue(loadInBackGround);
            if (ambisonic != WarpBool.None) importer.ambisonic = GetBoolValue(ambisonic);
            //if (preloadAudioData != WarpBool.None) importer.preloadAudioData = GetBoolValue(preloadAudioData);
            if (def.overridden) {
                SetDefaultPlatformSetting(importer,def);
                return;
            }
            if (android.overridden) SetPlatformSetting(importer,nameof(PlatformName.Android),android);
            if (iPhone.overridden) SetPlatformSetting(importer,nameof(PlatformName.iPhone),iPhone);
            if (standalone.overridden) SetPlatformSetting(importer,nameof(PlatformName.Standalone),standalone);
            if (webGL.overridden) SetPlatformSetting(importer,nameof(PlatformName.WebGL),webGL);
        }

        private void SetPlatformSetting(AudioImporter importer,string name,AudioPlatformSetting setting) {
            AudioImporterSampleSettings imp = importer.GetOverrideSampleSettings(name);
            imp.loadType = setting.loadType;
            imp.compressionFormat = setting.compressionFormat;
            imp.sampleRateSetting = setting.rateSetting;
            imp.quality = setting.quality / 100f;
            imp.preloadAudioData = setting.preloadAudioData;
            if (setting.rateSetting == AudioSampleRateSetting.OverrideSampleRate && setting.sampleRateOverride != 0) {
                imp.sampleRateOverride = setting.sampleRateOverride;
            }
            importer.SetOverrideSampleSettings(name,imp);
        }

        private void SetDefaultPlatformSetting(AudioImporter importer,AudioPlatformSetting setting) {
            AudioImporterSampleSettings imp = importer.defaultSampleSettings;
            imp.loadType = setting.loadType;
            imp.compressionFormat = setting.compressionFormat;
            imp.sampleRateSetting = setting.rateSetting;
            imp.quality = setting.quality / 100f;
            if (setting.rateSetting == AudioSampleRateSetting.OverrideSampleRate && setting.sampleRateOverride != 0) {
                imp.sampleRateOverride = setting.sampleRateOverride;
            }
            importer.defaultSampleSettings = imp;
        }

    }

    [System.Serializable]
    public class AudioPlatformSetting {
        public bool overridden = false;
        public AudioClipLoadType loadType = AudioClipLoadType.DecompressOnLoad;
        public bool preloadAudioData = false;
        public AudioCompressionFormat compressionFormat = AudioCompressionFormat.PCM;
        [ShowIf("compressionFormat",AudioCompressionFormat.Vorbis)]
        [Range(0,100)]
        public int quality;
        public AudioSampleRateSetting rateSetting = AudioSampleRateSetting.PreserveSampleRate;
        [ShowIf("rateSetting",AudioSampleRateSetting.OverrideSampleRate)]
        [ValueDropdown("SampleRate")]
        public uint sampleRateOverride;

        //settings.sampleRateOverride = 



        private static IEnumerable SampleRate = new ValueDropdownList<uint>()
        {
            0,8000,11025,22050,44100,48000,96000,192000
        };
    }
}