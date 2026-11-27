using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FireworksAssignment
{
    public sealed partial class FireworksDirector : MonoBehaviour
    {
        public AudioClip music, launchSound, burstSound;
        [Tooltip("이 녹음에는 개화 시점을 직접 맞춘 전용 큐를 사용합니다.")]
        public AudioClip lachelnRecording;
        [Min(1), Tooltip("BGM이 없을 때 연출을 재생할 시간(초)")]
        public float silentDuration = 32f;
        public GameObject peony, willow, ring;
        public CanvasGroup finale;
        public Button replayButton, menuButton;
        AudioManager audioManager;
        Camera stageCamera;

        IEnumerator Start()
        {
            stageCamera = Camera.main;
            audioManager = AudioManager.GetOrCreate();
            replayButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
            menuButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenuScene"));
            finale.alpha = 0;
            finale.interactable = finale.blocksRaycasts = false;
            if (!stageCamera) yield break;
            var player = audioManager.Music;
            GameObject titleCanvas = null;
            if (music)
            {
                music.LoadAudioData();
                while (music.loadState == AudioDataLoadState.Loading) yield return null;
                player.clip = music;
                player.loop = false;
                player.Play();
                if (player.isPlaying) titleCanvas = ShowMusicTitle(music.name);
            }
            if (music && music == lachelnRecording)
                yield return PlayLacheln(player);
            else
                yield return PlayByProgress(player);

            if (titleCanvas) titleCanvas.SetActive(false);
            while (finale.alpha < 1)
            {
                finale.alpha = Mathf.MoveTowards(finale.alpha, 1, Time.unscaledDeltaTime / .65f);
                yield return null;
            }
            finale.interactable = finale.blocksRaycasts = true;
        }

        GameObject ShowMusicTitle(string title)
        {
            var overlay = new GameObject("Music title", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            overlay.transform.SetParent(transform, false);
            overlay.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = overlay.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = .25f;
            var label = new GameObject("Track", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            var rect = label.rectTransform;
            rect.SetParent(overlay.transform, false);
            rect.anchorMin = new Vector2(.05f, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.offsetMin = new Vector2(0, 18);
            rect.offsetMax = new Vector2(-30, 60);
            label.font = replayButton.GetComponentInChildren<TMP_Text>().font;
            label.fontSize = 21;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14;
            label.fontSizeMax = 21;
            label.color = new Color32(210, 228, 255, 255);
            label.alignment = TextAlignmentOptions.MidlineRight;
            label.raycastTarget = false;
            label.richText = false;
            label.text = title;
            return overlay;
        }

        IEnumerator PlayByProgress(AudioSource player)
        {
            float duration = music ? music.length : Mathf.Max(1, silentDuration);
            double start = Time.timeAsDouble;
            float nextCue = 0;
            int volley = 0;
            bool ringShown = false, willowShown = false;
            bool firedFinale = false;
            // Short shows use the entire outro for the final volley. Longer tracks
            // keep a sparse coda before the volley so the sky does not empty early.
            float finaleTime = Mathf.Max(duration * .85f, duration - 4.8f);
            float lastRegularCue = finaleTime - Mathf.Min(1.45f, duration * .045f);
            while (true)
            {
                float elapsed = music ? player.time : (float)(Time.timeAsDouble - start);
                if ((music && !player.isPlaying) || elapsed >= duration) break;
                float progress = elapsed / duration;
                if (elapsed >= finaleTime)
                {
                    if (!firedFinale)
                    {
                        firedFinale = true;
                        // Frame the last, largest shell with two low pairs first.
                        Launch(peony, .17f, .62f, .70f);
                        Launch(peony, .81f, .74f, .77f, .12f);
                        Launch(peony, .34f, .88f, .88f, .27f);
                        Launch(peony, .65f, .96f, .83f, .39f);
                        Launch(peony, .50f, 1.46f, 1.02f, .60f);
                    }
                }
                else if (elapsed >= nextCue && elapsed < lastRegularCue)
                {
                    if (progress < .2f)
                    {
                        float x = volley % 2 == 0 ? Random.Range(.22f, .43f) : Random.Range(.61f, .79f);
                        bool low = volley % 3 == 0;
                        Launch(peony, x, low ? .60f : .95f, low ? .69f : 1.02f);
                        nextCue = Mathf.Min(elapsed + 2.8f, duration * .2f);
                    }
                    else if (progress < .55f)
                    {
                        if (!ringShown && progress >= .36f)
                        {
                            Launch(ring, .62f, .91f, .96f);
                            ringShown = true;
                        }
                        else
                        {
                            int count = 1 + volley % 3;
                            RoundVolley(count, volley, .96f, .22f);
                        }
                        nextCue = Mathf.Min(elapsed + 2.1f, duration * .55f);
                    }
                    else if (progress < .85f)
                    {
                        if (!willowShown && progress >= .70f)
                        {
                            Launch(willow, .36f, 1.14f, 1.03f);
                            willowShown = true;
                            nextCue = Mathf.Min(elapsed + 2.55f, duration * .85f);
                        }
                        else
                        {
                            // Alternate a broad group, a single high shell and a closer cluster.
                            int count = 1 + (volley * 3) % 4;
                            RoundVolley(count, volley, 1.29f, .15f);
                            nextCue = Mathf.Min(elapsed + (count == 1 ? 1.25f : 1.75f), duration * .85f);
                        }
                    }
                    else
                    {
                        RoundVolley(1, volley, .84f, 0);
                        nextCue = elapsed + 2.8f;
                    }
                    volley++;
                }
                yield return null;
            }
        }

        void RoundVolley(int count, int volley, float leadSize, float spacingSeconds)
        {
            bool fromLeft = volley % 2 == 0;
            float width = count == 1 ? 0 : Random.Range(.25f, .66f);
            float margin = .15f + width * .5f;
            float center = Random.Range(margin, 1 - margin);
            int lead = volley % count;
            for (int i = 0; i < count; i++)
            {
                float offset = count == 1 ? 0 : (float)i / (count - 1) - .5f;
                float x = center + (fromLeft ? offset : -offset) * width;
                float size = i == lead ? leadSize : Random.Range(.56f, .90f);
                float height = i == lead ? Random.Range(.93f, 1.07f) : Random.Range(.64f, .91f);
                Launch(peony, x, size, height, i * spacingSeconds);
            }
        }

        // A shell has one dominant hue, with warm tips in the afterglow.
        static readonly Color32[] RoundColors =
        {
            new Color32(255, 170, 78, 255), new Color32(255, 100, 140, 255),
            new Color32(101, 189, 255, 255), new Color32(107, 232, 187, 255),
            new Color32(211, 163, 255, 255)
        };
        int nextColor;

        void Launch(GameObject prefab, float viewportX, float scale, float ascent, float delay = 0,
            Color? hue = null, float? musicBloomTime = null)
        {
            if (!prefab) return;
            var point = stageCamera.ViewportToWorldPoint(new Vector3(viewportX, .43f, -stageCamera.transform.position.z));
            var shell = Instantiate(prefab, point, Quaternion.Euler(0, 0, Random.Range(-3f, 3f)), transform);
            shell.transform.localScale *= scale;
            var trails = shell.GetComponentsInChildren<FireworkSoundTrigger>();
            foreach (var trail in trails)
            {
                var rocket = trail.GetComponent<ParticleSystem>();
                StyleBurst(rocket, prefab, hue);
                trail.launchDelay += delay;
                trail.Ignite(audioManager, launchSound, burstSound, ascent / scale);
                if (musicBloomTime.HasValue && rocket.subEmitters.subEmittersCount > 0)
                    StartCoroutine(ObserveBloom(rocket.subEmitters.GetSubEmitterSystem(0), musicBloomTime.Value, launchAdvance));
            }
            StartCoroutine(ClearAfterBurst(shell, trails));
        }

        void StyleBurst(ParticleSystem rocket, GameObject prefab, Color? chosenHue)
        {
            if (rocket.subEmitters.subEmittersCount == 0) return;
            var burst = rocket.subEmitters.GetSubEmitterSystem(0);
            if (!burst) return;
            var main = burst.main;
            var secondary = burst.subEmitters;
            if (secondary.subEmittersCount > 0 && secondary.GetSubEmitterSystem(0))
            {
                var embers = secondary.GetSubEmitterSystem(0);
                var emberMain = embers.main;
                emberMain.startLifetime = new ParticleSystem.MinMaxCurve(.36f, .86f);
                var pulse = embers.colorOverLifetime;
                pulse.enabled = true;
                pulse.color = emberTwinkle ?? (emberTwinkle = MakeTwinkle());
            }
            if (prefab == peony)
            {
                Color hue = chosenHue ?? RoundColors[nextColor++ % RoundColors.Length];
                main.startColor = new ParticleSystem.MinMaxGradient(hue, Color.Lerp(hue, Color.white, .42f));
                var sparks = burst.subEmitters;
                if (sparks.subEmittersCount > 0 && sparks.GetSubEmitterSystem(0))
                {
                    var sparkle = sparks.GetSubEmitterSystem(0).main;
                    sparkle.startColor = Color.Lerp(hue, new Color32(255, 222, 170, 255), .68f);
                }
            }
            else if (prefab == ring)
            {
                main.startSpeed = new ParticleSystem.MinMaxCurve(1.42f, 1.64f);
                var shape = burst.shape;
                shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
            }
        }

        Gradient emberTwinkle;

        static Gradient MakeTwinkle()
        {
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.25f, .24f),
                    new GradientAlphaKey(1, .38f), new GradientAlphaKey(.15f, .55f),
                    new GradientAlphaKey(.96f, .68f), new GradientAlphaKey(.2f, .79f),
                    new GradientAlphaKey(.72f, .86f), new GradientAlphaKey(0, 1) });
            return gradient;
        }

        static IEnumerator ClearAfterBurst(GameObject shell, FireworkSoundTrigger[] trails)
        {
            foreach (var trail in trails)
                while (!trail.Finished) yield return null;
            Destroy(shell);
        }

        void OnDestroy()
        {
            if (music && audioManager && audioManager.Music.clip == music) audioManager.Music.Stop();
        }
    }
}
