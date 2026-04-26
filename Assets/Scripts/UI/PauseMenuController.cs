using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class PauseMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject skillTreePanel;
        [SerializeField] private GameObject memoryFragmentPanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("Background")]
        [SerializeField] private Image blurOverlay;
        [SerializeField] private Image shatteredGlassOverlay;

        [Header("Buttons")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button inventoryButton;
        [SerializeField] private Button skillTreeButton;
        [SerializeField] private Button memoryButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitToMenuButton;

        [Header("Tab Indicator")]
        [SerializeField] private RectTransform tabIndicator;
        [SerializeField] private float tabSlideSpeed = 10f;

        [Header("Animation")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float openDuration = 0.3f;

        private GameObject _activeSubPanel;
        private Vector2 _tabTargetPos;

        private void Start()
        {
            resumeButton?.onClick.AddListener(OnResume);
            inventoryButton?.onClick.AddListener(() => SwitchTab(inventoryPanel, inventoryButton));
            skillTreeButton?.onClick.AddListener(() => SwitchTab(skillTreePanel, skillTreeButton));
            memoryButton?.onClick.AddListener(() => SwitchTab(memoryFragmentPanel, memoryButton));
            settingsButton?.onClick.AddListener(() => SwitchTab(settingsPanel, settingsButton));
            quitToMenuButton?.onClick.AddListener(OnQuitToMenu);

            HideAllSubPanels();
        }

        private void Update()
        {
            if (tabIndicator != null)
            {
                var pos = tabIndicator.anchoredPosition;
                pos.y = Mathf.Lerp(pos.y, _tabTargetPos.y, tabSlideSpeed * Time.unscaledDeltaTime);
                tabIndicator.anchoredPosition = pos;
            }
        }

        public void Show()
        {
            pausePanel?.SetActive(true);
            StartCoroutine(AnimateOpen());
        }

        public void Hide()
        {
            StartCoroutine(AnimateClose());
        }

        private void OnResume()
        {
            GameManager.Instance?.TogglePause();
            Hide();
        }

        private void OnQuitToMenu()
        {
            SaveSystem.Instance?.WriteSave();
            GameManager.Instance?.ReturnToMainMenu();
        }

        private void SwitchTab(GameObject panel, Button tabButton)
        {
            HideAllSubPanels();

            if (panel != null)
            {
                panel.SetActive(true);
                _activeSubPanel = panel;
            }

            if (tabButton != null && tabIndicator != null)
            {
                _tabTargetPos = new Vector2(
                    tabIndicator.anchoredPosition.x,
                    tabButton.GetComponent<RectTransform>().anchoredPosition.y
                );
            }
        }

        private void HideAllSubPanels()
        {
            inventoryPanel?.SetActive(false);
            skillTreePanel?.SetActive(false);
            memoryFragmentPanel?.SetActive(false);
            settingsPanel?.SetActive(false);
            _activeSubPanel = null;
        }

        private IEnumerator AnimateOpen()
        {
            if (canvasGroup != null) canvasGroup.alpha = 0;

            if (shatteredGlassOverlay != null)
            {
                shatteredGlassOverlay.color = new Color(1, 1, 1, 0);
                shatteredGlassOverlay.gameObject.SetActive(true);
            }

            float elapsed = 0;
            while (elapsed < openDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = 1 - Mathf.Pow(1 - elapsed / openDuration, 3);

                if (canvasGroup != null) canvasGroup.alpha = t;
                if (blurOverlay != null) blurOverlay.color = new Color(0, 0, 0, 0.6f * t);
                if (shatteredGlassOverlay != null) shatteredGlassOverlay.color = new Color(1, 1, 1, 0.15f * t);

                yield return null;
            }
        }

        private IEnumerator AnimateClose()
        {
            float elapsed = 0;
            float duration = 0.2f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;

                if (canvasGroup != null) canvasGroup.alpha = 1 - t;
                if (blurOverlay != null) blurOverlay.color = new Color(0, 0, 0, 0.6f * (1 - t));
                if (shatteredGlassOverlay != null) shatteredGlassOverlay.color = new Color(1, 1, 1, 0.15f * (1 - t));

                yield return null;
            }

            if (shatteredGlassOverlay != null)
                shatteredGlassOverlay.gameObject.SetActive(false);

            HideAllSubPanels();
            pausePanel?.SetActive(false);
        }
    }
}
