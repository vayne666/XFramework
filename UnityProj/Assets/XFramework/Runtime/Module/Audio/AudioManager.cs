using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {

    [Manager]
    public class AudioManager : Manager<AudioManager>, IManager, ILog {
        public const string SoundVolumeKey = "SoundVolumeKey";
        public const string MusicVolumeKey = "MusicVolumeKey";
        public string Tag => nameof(AudioManager);
        private IResLoader resLoader;

        #region Volume

        private float soundVolume;
        private float musicVolume;

        public float SoundVolume {
            get => soundVolume;
            set {
                soundVolume = value <= 0 ? 0 : value;
                foreach (var item in useItemList) {
                    item.Volume = value;
                }
                PlayerPrefs.SetFloat(SoundVolumeKey,value);
            }
        }

        public float MusicVolume {
            get => musicVolume;
            set {
                musicVolume = value <= 0 ? 0 : value;
                musicItem.Volume = value;
                PlayerPrefs.SetFloat(MusicVolumeKey,value);
            }
        }

        #endregion Volume

        private long audioGuid = 0;

        private long AudioGuid {
            get { return audioGuid++; }
        }

        private GameObject root;
        public int poolMaxCount = 5;   //缓存池最大缓存个数
        private Dictionary<int,Dictionary<string,AudioClip>> layerClips = new();    //原始资源
        private Dictionary<string,AudioClip> clips = new();
        private Queue<AudioItem> unUseAudioItems = new();   //缓存池子
        private List<AudioItem> useItemList = new();    //播放中

        private string musicName;
        private AudioItem musicItem;

        public void OnCreate() {
            root = new GameObject("AudioManager");
            GameObject.DontDestroyOnLoad(root);
            resLoader = XEngine.ResLoader;
            soundVolume = PlayerPrefs.HasKey(SoundVolumeKey) ? PlayerPrefs.GetFloat(SoundVolumeKey) : 50;
            musicVolume = PlayerPrefs.HasKey(MusicVolumeKey) ? PlayerPrefs.GetFloat(MusicVolumeKey) : 50;
            musicItem = new AudioItem(root.AddComponent<AudioSource>());
            XEngine.Tick.OnTick10 += Update;
        }

        public long PlayAudio(string name,int layer = 0) {
            if (soundVolume == 0) return -1;
            var item = GetAudioItem();
            item.layer = layer;
            item.id = AudioGuid;
            LoadClip(name,layer,(t) => {
                item.Play(t,soundVolume);
            });
            useItemList.Add(item);
            return item.id;
        }

        public void StopAudio(int id) {
            foreach (var item in useItemList) {
                if (item.id == id) {
                    item.Stop();
                }
            }
        }

        public void StopLayer(int layer) {
            foreach (var item in useItemList) {
                if (item.layer == layer) {
                    item.Stop();
                }
            }
        }

        public void PlayMusic(string name) {
            resLoader.LoadAsync<AudioClip>(name,(t) => {
                resLoader.UnLoad(musicName);
                if (t != null) {
                    musicItem.Play(t,musicVolume);
                    musicName = name;
                }
            });
        }

        public void StopMusic() {
            musicItem?.Stop();
        }

        public void PlayFollowAudio(string name,GameObject go,int layer = 0) {
            if (soundVolume == 0) return;
            if (string.IsNullOrEmpty(name) || go == null) return;
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        /// <param name="layer"></param>
        public void ClearLayer(int layer) {
            if (layerClips.TryGetValue(layer,out Dictionary<string,AudioClip> layerDic)) {
                foreach (var item in layerDic) {
                    resLoader.UnLoad(item.Key);
                }
                layerDic.Clear();
            }
        }

        private float curtime = 0;
        private float maxTime = 1;  //限制遍历频率

        private void Update() {
            curtime += Time.deltaTime;
            if (curtime < maxTime) return;
            curtime = 0;
            if (useItemList.Count > 0) {
                for (int i = useItemList.Count - 1; i >= 0; i--) {
                    if (useItemList[i].IsCompleted) {
                        RemoveAudioItem(useItemList[i]);
                        useItemList.RemoveAt(i);
                    }
                }
            }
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

        private void RemoveAudioItem(AudioItem item) {
            item.Reset();
            if (unUseAudioItems.Count >= poolMaxCount) {
                item.Clear();
            } else {
                unUseAudioItems.Enqueue(item);
            }
        }

        private void LoadClip(string name,int layer,Action<AudioClip> onComplete) {
            Dictionary<string,AudioClip> layerDic;
            if (!layerClips.TryGetValue(layer,out layerDic)) {
                layerDic = new();
                layerClips[layer] = layerDic;
            }
            if (layerDic.TryGetValue(name,out var clip)) {
                onComplete?.Invoke(clip);
            } else {
                resLoader.LoadAsync<AudioClip>(name,(t) => {
                    layerDic[name] = t;
                    onComplete?.Invoke(t);
                });
            }
        }

        private void GetAudioClipAsync(string name,Action<AudioClip> onComplete) {
            if (clips.TryGetValue(name,out var clip)) {
                onComplete?.Invoke(clip);
            } else {
                resLoader.LoadAsync<AudioClip>(name,(t) => {
                    clips[name] = t;
                    onComplete?.Invoke(clip);
                });
            }
        }
    }

    public class AudioInfo {
        public string name;
        public int layer;
        public AudioClip audioClip;
    }

    public class AudioItem {
        public AudioSource audioSource;
        public long id;
        public int layer;
        private bool isLoaded = false;
        public bool IsPlaying => audioSource.isPlaying;
        public bool IsCompleted => isLoaded && !audioSource.isPlaying;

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

        public void Play(AudioClip clip,float volume) {
            audioSource.clip = clip;
            Volume = volume;
            isLoaded = true;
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
            isLoaded = false;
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
        private Vector3 offSet;

        public FollowAudioItem(Transform target) {
            this.target = target;
            go = new GameObject(target.gameObject.name + "_audio");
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