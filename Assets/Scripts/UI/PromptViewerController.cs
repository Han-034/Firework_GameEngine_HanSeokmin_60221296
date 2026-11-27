using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FireworksAssignment
{
    public sealed class PromptViewerController : MonoBehaviour
    {
        public PromptCatalog catalog;
        public Button tabTemplate;
        public TMP_Text body;
        public ScrollRect bodyScroll;
        readonly List<TMP_Text> labels = new List<TMP_Text>();

        void Start()
        {
            tabTemplate.gameObject.SetActive(false);
            if (!catalog || catalog.entries.Count == 0) { body.text = ""; return; }
            for (int i = 0; i < catalog.entries.Count; ++i)
            {
                int index = i;
                var tab = Instantiate(tabTemplate, tabTemplate.transform.parent);
                var label = tab.GetComponentInChildren<TMP_Text>(true);
                label.text = catalog.entries[i].title;
                tab.GetComponent<LayoutElement>().preferredWidth = Mathf.Max(100, label.GetPreferredValues(label.text).x + 28);
                labels.Add(label);
                tab.onClick.AddListener(() => SelectEntry(index));
                tab.gameObject.SetActive(true);
            }
            SelectEntry(0);
        }

        void SelectEntry(int index)
        {
            for (int i = 0; i < labels.Count; ++i)
                labels[i].color = i == index ? Color.white : new Color32(180, 212, 255, 255);
            body.text = catalog.entries[index].FullText;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(bodyScroll.content);
            bodyScroll.StopMovement();
            bodyScroll.verticalNormalizedPosition = 1;
        }
    }
}
