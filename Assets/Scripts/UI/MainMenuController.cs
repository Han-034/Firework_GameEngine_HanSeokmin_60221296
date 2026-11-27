using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FireworksAssignment
{
    public sealed class MainMenuController : MonoBehaviour
    {
        public Button startButton, settingsButton, promptButton, exitButton;
        public GameObject settingsPanel, promptPanel;
        public Slider bgmSlider, sfxSlider;
        public Toggle bgmMute, sfxMute;
        public TMP_Text bgmPercent, sfxPercent;
        public CanvasGroup fade;
        bool loading;

        void Start()
        {
            var audio = AudioManager.GetOrCreate();
            bgmSlider.SetValueWithoutNotify(audio.BgmVolume);
            sfxSlider.SetValueWithoutNotify(audio.SfxVolume);
            bgmMute.SetIsOnWithoutNotify(audio.BgmMuted);
            sfxMute.SetIsOnWithoutNotify(audio.SfxMuted);
            bgmPercent.text = Percent(audio.BgmVolume);
            sfxPercent.text = Percent(audio.SfxVolume);
            bgmSlider.onValueChanged.AddListener(v => { audio.SetBgmVolume(v); bgmPercent.text = Percent(v); });
            sfxSlider.onValueChanged.AddListener(v => { audio.SetSfxVolume(v); sfxPercent.text = Percent(v); });
            bgmMute.onValueChanged.AddListener(audio.SetBgmMuted);
            sfxMute.onValueChanged.AddListener(audio.SetSfxMuted);
            settingsButton.onClick.AddListener(() => TogglePanel(settingsPanel, promptPanel));
            promptButton.onClick.AddListener(() => TogglePanel(promptPanel, settingsPanel));
            startButton.onClick.AddListener(() => { if (!loading) StartCoroutine(EnterShow()); });
            exitButton.onClick.AddListener(Quit);
        }

        static string Percent(float value) => Mathf.RoundToInt(value * 100) + "%";

        void TogglePanel(GameObject panel, GameObject other)
        {
            if (loading) return;
            other.SetActive(false);
            panel.SetActive(!panel.activeSelf);
        }

        IEnumerator EnterShow()
        {
            loading = true;
            fade.blocksRaycasts = true;
            GetComponent<CanvasGroup>().interactable = false;
            while (fade.alpha < 1)
            {
                fade.alpha = Mathf.MoveTowards(fade.alpha, 1, Time.unscaledDeltaTime / .55f);
                yield return null;
            }
            yield return SceneManager.LoadSceneAsync("FireworksScene");
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
