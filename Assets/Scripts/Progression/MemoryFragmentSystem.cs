using System.Collections.Generic;
using UnityEngine;
using ShatteredLight.Core;
using ShatteredLight.UI;

namespace ShatteredLight.Progression
{
    public class MemoryFragmentSystem : MonoBehaviour
    {
        [SerializeField] private List<MemoryFragmentData> allFragments = new();
        [SerializeField] private MemoryFragmentUI fragmentUI;

        public int TotalFragments => allFragments.Count;
        public int CollectedCount => SaveSystem.Instance?.CurrentSave?.collectedMemoryFragments.Count ?? 0;
        public bool AllCollected => CollectedCount >= TotalFragments;

        private void Awake()
        {
            EventBus.Subscribe<MemoryFragmentCollectedEvent>(OnFragmentCollected);
        }

        private void OnFragmentCollected(MemoryFragmentCollectedEvent evt)
        {
            if (AllCollected)
                Debug.Log("[MemoryFragmentSystem] All fragments collected! Secret ending unlocked.");
        }

        public void RefreshUI()
        {
            if (fragmentUI == null) return;

            var slotData = new List<FragmentSlotData>();
            foreach (var frag in allFragments)
            {
                slotData.Add(new FragmentSlotData
                {
                    fragmentID = frag.fragmentID,
                    title = frag.title,
                    loreText = frag.loreText,
                    levelName = frag.levelName,
                    levelIndex = frag.levelIndex,
                    icon = frag.icon
                });
            }

            var collected = SaveSystem.Instance?.CurrentSave?.collectedMemoryFragments ?? new List<string>();
            fragmentUI.Initialize(slotData, collected);
        }

        public List<string> GetFragmentLoreForLevel(int levelIndex)
        {
            var lore = new List<string>();
            var collected = SaveSystem.Instance?.CurrentSave?.collectedMemoryFragments;
            if (collected == null) return lore;

            foreach (var frag in allFragments)
            {
                if (frag.levelIndex == levelIndex && collected.Contains(frag.fragmentID))
                    lore.Add(frag.loreText);
            }
            return lore;
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<MemoryFragmentCollectedEvent>(OnFragmentCollected);
        }
    }

    [System.Serializable]
    public class MemoryFragmentData
    {
        public string fragmentID;
        public string title;
        [TextArea(2, 5)]
        public string loreText;
        public string levelName;
        public int levelIndex;
        public Sprite icon;
    }
}
