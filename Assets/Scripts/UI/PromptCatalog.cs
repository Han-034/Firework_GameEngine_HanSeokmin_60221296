using System;
using System.Collections.Generic;
using UnityEngine;

namespace FireworksAssignment
{
    [CreateAssetMenu(menuName = "Fireworks/Prompt Catalog")]
    public sealed class PromptCatalog : ScriptableObject
    {
        [Serializable] public sealed class Entry
        {
            public string title;
            [TextArea(5, 24)] public string body;
            [Tooltip("Body가 비어 있을 때 표시할 원문입니다.")]
            public TextAsset source;
            public string FullText => string.IsNullOrEmpty(body) && source ? source.text : body ?? string.Empty;
        }
        public List<Entry> entries = new List<Entry>();
    }
}
