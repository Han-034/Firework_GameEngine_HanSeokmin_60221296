using System.Collections.Generic;
using UnityEngine;

namespace FireworksAssignment
{
    [DefaultExecutionOrder(-100)]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        public AudioSource Music { get; private set; }
        public float BgmVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public bool BgmMuted { get; private set; }
        public bool SfxMuted { get; private set; }
        readonly List<AudioSource> voices = new List<AudioSource>();
        readonly Dictionary<AudioClip, double> lastSound = new Dictionary<AudioClip, double>();
        const string Prefix = "Fireworks.Audio.";

        public static AudioManager GetOrCreate()
        {
            if (!Instance) new GameObject("AudioManager").AddComponent<AudioManager>();
            return Instance;
        }

        void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Music = NewSource();
            BgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "BGM", .8f));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "SFX", .8f));
            BgmMuted = PlayerPrefs.GetInt(Prefix + "BGM.Mute") != 0;
            SfxMuted = PlayerPrefs.GetInt(Prefix + "SFX.Mute") != 0;
            Apply();
        }

        AudioSource NewSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            return source;
        }

        public void SetBgmVolume(float value) { BgmVolume = Mathf.Clamp01(value); Save(); }
        public void SetSfxVolume(float value) { SfxVolume = Mathf.Clamp01(value); Save(); }
        public void SetBgmMuted(bool value) { BgmMuted = value; Save(); }
        public void SetSfxMuted(bool value) { SfxMuted = value; Save(); }

        void Save()
        {
            Apply();
            PlayerPrefs.SetFloat(Prefix + "BGM", BgmVolume);
            PlayerPrefs.SetFloat(Prefix + "SFX", SfxVolume);
            PlayerPrefs.SetInt(Prefix + "BGM.Mute", BgmMuted ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "SFX.Mute", SfxMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        void Apply()
        {
            Music.volume = BgmVolume;
            Music.mute = BgmMuted;
            foreach (var voice in voices) { voice.volume = SfxVolume; voice.mute = SfxMuted; }
        }

        public void PlaySound(AudioClip clip, float pitch = 1, float gain = 1)
        {
            if (!clip || SfxMuted) return;
            // Symmetric volleys can fire fifteen copies of one recording at once.
            // Share their attack, but keep staggered launches and echoes audible.
            double now = AudioSettings.dspTime;
            if (lastSound.TryGetValue(clip, out double previous) && now - previous < .045) return;
            lastSound[clip] = now;
            var voice = voices.Find(source => !source.isPlaying);
            if (!voice) { voice = NewSource(); voices.Add(voice); }
            voice.volume = SfxVolume;
            voice.mute = false;
            voice.pitch = pitch;
            voice.clip = clip;
            voice.PlayOneShot(clip, gain);
        }

        void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
