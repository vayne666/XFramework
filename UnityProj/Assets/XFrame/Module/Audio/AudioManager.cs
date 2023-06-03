using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public class AudioManager : Manager<AudioManager>, ILog {
        public const string SoundVolumeKey = "SoundVolumeKey";
        public const string MusicVolumeKey = "MusicVolumeKey";
        public string Tag => nameof(AudioManager);
        IResLoader resLoader;

        #region Volume

        private float soundVolume;
        private float musicVolume;
        public float SoundVolume {
            get => soundVolume;
            set {
                soundVolume = value <= 0 ? 0 : value;
                //foreach (var item in useAudioItems) {
                //    item.Volume = value;
                //}

                //PlayerPrefs.SetFloat(SoundVolumeKey, value);
            }
        }
        public float MusicVolume {
            get => musicVolume;
            set {
                musicVolume = value <= 0 ? 0 : value;
                //musicAudioItem.Volume = value;
                PlayerPrefs.SetFloat(MusicVolumeKey, value);
            }
        }

        #endregion


        private GameObject root;

        Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        Queue<AudioItem> unUseAudioItems = new Queue<AudioItem>();
        public override void Init() {

        }

        public override void UnInit() {
        }



        public void PlayAudio(string assetName, int layer = 0) {
            if (soundVolume == 0) return;
        }

        public void PlayAudio(string assetName, GameObject go, int layer = 0) {

        }

        public void StopAudio(string assetName) {

        }

        public void PlayMusic(string assetName) {

        }

        public void StopMusic() {

        }



        private AudioItem GetAudioItem() {
            AudioItem item = null;
            if (unUseAudioItems.Count > 0) {
                item = unUseAudioItems.Dequeue();
            } else {
                item = new AudioItem(root.AddComponent<AudioSource>());
            }
            return item;
        }


        private void GetAudioClipAsync(string assetName, Action<AudioClip> onComplete) {
            if (clips.TryGetValue(assetName, out var clip)) {
                onComplete?.Invoke(clip);
            } else {
                resLoader.LoadAssetAsync<AudioClip>(assetName, (t) => {
                    clips[assetName] = t;
                    onComplete?.Invoke(clip);
                });
            }

        }


    }











    public class AudioItem {


        public string assetName;
        public AudioSource audioSource;

        public bool IsCompleted;

        public bool IsPlaying => audioSource.isPlaying;

        public float Volume {
            set {
                if (audioSource != null) {
                    audioSource.volume = value;
                    if (value == 0) {
                        audioSource.Stop();
                    }

                }
            }
        }

        public AudioItem() {

        }

        public AudioItem(AudioSource audioSource) {
            this.audioSource = audioSource;
        }


        public void Play(string assetName, AudioClip clip, float volume) {
            this.assetName = assetName;
            audioSource.clip = clip;
            Volume = volume;
            audioSource.Play();
        }

        public void Stop() {
            audioSource.Stop();
        }
        public void Pause() {
            audioSource.Pause();
        }

        public void UnPause() {
            audioSource.UnPause();
        }

        public void Reset() {
            assetName = string.Empty;
            audioSource.Stop();
            audioSource.clip = null;
        }

        public virtual void Clear() {
            GameObject.Destroy(audioSource);
        }


    }


    public class FollowAudioItem : AudioItem, ITick {

        private GameObject go;
        private Transform transform;
        private Transform target;
        Vector3 offSet;

        public FollowAudioItem(Transform target) {
            this.target  = target;
            go = new GameObject(target.gameObject.name+"_audio");
            transform = go.transform;
            audioSource = go.AddComponent<AudioSource>();
        }

        public void Tick() {
            if (target != null) {
                transform.position = target.position + offSet;
            }
        }
    }
}
