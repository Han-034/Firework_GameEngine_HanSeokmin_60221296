using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FireworksAssignment
{
    public sealed class MenuButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        ISelectHandler, IDeselectHandler
    {
        public TMP_Text label;
        public Material glowPreset;
        static readonly Color Idle = new Color32(180, 212, 255, 255);
        static readonly int Power = Shader.PropertyToID("_GlowPower");
        static readonly int GlowColor = Shader.PropertyToID("_GlowColor");
        Vector2 origin;
        Material glow;
        bool hover, focused;
        float blend;

        void Awake()
        {
            origin = label.rectTransform.anchoredPosition;
            var source = glowPreset ? glowPreset : label.fontSharedMaterial;
            if (source && source.HasProperty(Power))
            {
                glow = new Material(source);
                glow.EnableKeyword("GLOW_ON");
                label.fontSharedMaterial = glow;
                label.extraPadding = true;
                label.UpdateMeshPadding();
            }
            Paint();
        }

        public void OnPointerEnter(PointerEventData _) => hover = true;
        public void OnPointerExit(PointerEventData _) { hover = false; focused = false; }
        public void OnSelect(BaseEventData e) => focused = !(e is PointerEventData);
        public void OnDeselect(BaseEventData _) => focused = false;

        void Update()
        {
            float target = hover || focused ? 1 : 0;
            if (blend == target) return;
            blend = Mathf.Lerp(blend, target, 1 - Mathf.Exp(-14 * Time.unscaledDeltaTime));
            if (Mathf.Abs(blend - target) < .001f) blend = target;
            Paint();
        }

        void Paint()
        {
            label.rectTransform.anchoredPosition = origin + Vector2.up * (8 * blend);
            label.color = Color.Lerp(Idle, Color.white, blend);
            if (!glow) return;
            glow.SetColor(GlowColor, new Color(.56f, .8f, 1, .55f * blend));
            glow.SetFloat(Power, .42f * blend);
        }

        void OnDisable() { hover = focused = false; blend = 0; if (glow) Paint(); }
        void OnDestroy() { if (glow) Destroy(glow); }
    }
}
