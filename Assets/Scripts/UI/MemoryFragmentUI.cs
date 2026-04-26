using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;
using ShatteredLight.Utils;

namespace ShatteredLight.UI
{
    public class MemoryFragmentUI : MonoBehaviour
    {
        [Header("Grid")]
        [SerializeField] private Transform gridContainer;
        [SerializeField] private GameObject fragmentSlotPrefab;

        [Header("Detail Panel")]
        [SerializeField] private GameObject detailPanel;
        [SerializeField] private TextMeshProUGUI fragmentTitle;
        [SerializeField] private TextMeshProUGUI fragmentLore;
        [SerializeField] private Image fragmentImage;
        [SerializeField] private TextMeshProUGUI fragmentLocation;

        [Header("Progress")]
        [SerializeField] private TextMeshProUGUI totalProgressText;
        [SerializeField] private Image progressBar;

        [Header("Level Tabs")]
        [SerializeField] private Button[] levelTabButtons;
        [SerializeField] private TextMeshProUGUI[] levelProgressTexts;

        private int _currentLevel = -1;
        private List<FragmentSlotData> _allFragments = new();

        public void Initialize(List<FragmentSlotData> fragments, List<string> collected)
        {
            _allFragments = fragments;

            foreach (var fragment in fragments)
                fragment.isCollected = collected.Contains(fragment.fragmentID);

            int totalCollected = collected.Count;
            int totalFragments = fragments.Count;

            if (totalProgressText != null)
                totalProgressText.text = $"{totalCollected} / {totalFragments}";
            if (progressBar != null)
                progressBar.fillAmount = totalFragments > 0 ? (float)totalCollected / totalFragments : 0;

            ShowLevel(0);
        }

        public void ShowLevel(int levelIndex)
        {
            _currentLevel = levelIndex;
            if (gridContainer == null) return;

            gridContainer.DestroyChildren();

            var levelFragments = _allFragments.FindAll(f => f.levelIndex == levelIndex);

            foreach (var frag in levelFragments)
            {
                if (fragmentSlotPrefab == null) continue;

                var slotObj = Instantiate(fragmentSlotPrefab, gridContainer);
                var icon = slotObj.GetComponentInChildren<Image>();
                var button = slotObj.GetComponent<Button>();

                if (icon != null)
                {
                    if (frag.isCollected)
                    {
                        icon.color = new Color(0.83f, 0.66f, 0.29f);
                        if (frag.icon != null) icon.sprite = frag.icon;
                    }
                    else
                    {
                        icon.color = new Color(0.2f, 0.2f, 0.25f, 0.5f);
                    }
                }

                if (button != null)
                {
                    var captured = frag;
                    button.onClick.AddListener(() => ShowFragmentDetail(captured));
                    button.interactable = frag.isCollected;
                }
            }
        }

        private void ShowFragmentDetail(FragmentSlotData fragment)
        {
            if (!fragment.isCollected || detailPanel == null) return;

            detailPanel.SetActive(true);
            if (fragmentTitle != null) fragmentTitle.text = fragment.title;
            if (fragmentLore != null) fragmentLore.text = fragment.loreText;
            if (fragmentImage != null && fragment.icon != null) fragmentImage.sprite = fragment.icon;
            if (fragmentLocation != null) fragmentLocation.text = $"Found in: {fragment.levelName}";

            StartCoroutine(FlashDetailPanel());
        }

        private IEnumerator FlashDetailPanel()
        {
            var cg = detailPanel.GetComponent<CanvasGroup>();
            if (cg == null) yield break;

            cg.alpha = 0;
            float elapsed = 0;
            while (elapsed < 0.3f)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(0, 1, elapsed / 0.3f);
                yield return null;
            }
        }
    }

    [System.Serializable]
    public class FragmentSlotData
    {
        public string fragmentID;
        public string title;
        public string loreText;
        public string levelName;
        public int levelIndex;
        public Sprite icon;
        public bool isCollected;
    }
}
