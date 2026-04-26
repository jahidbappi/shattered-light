using UnityEngine;
using ShatteredLight.Utils;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class UIManager : Singleton<UIManager>
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private GameObject bossHPPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject skillTreePanel;
        [SerializeField] private GameObject memoryFragmentPanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("Fade")]
        [SerializeField] private CanvasGroup fadeOverlay;
        [SerializeField] private float fadeDuration = 0.5f;

        private CanvasGroup _hudCanvasGroup;

        protected override void OnInitialized()
        {
            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);
            EventBus.Subscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventBus.Subscribe<BossDefeatedEvent>(OnBossDefeated);

            if (hudPanel != null)
                _hudCanvasGroup = hudPanel.GetComponent<CanvasGroup>();
        }

        private void OnGameStateChanged(GameStateChangedEvent evt)
        {
            switch (evt.NewState)
            {
                case GameState.Playing:
                case GameState.BossFight:
                    ShowHUD();
                    HidePanel(pausePanel);
                    HidePanel(dialoguePanel);
                    break;
                case GameState.Paused:
                    ShowPanel(pausePanel);
                    break;
                case GameState.Dialogue:
                    ShowPanel(dialoguePanel);
                    break;
                case GameState.Cutscene:
                    FadeHUD(0.3f);
                    break;
                case GameState.GameOver:
                    ShowPanel(gameOverPanel);
                    break;
                case GameState.MainMenu:
                    HideAllPanels();
                    break;
            }
        }

        private void OnPlayerDied(PlayerDiedEvent evt)
        {
            ShowPanel(gameOverPanel);
        }

        private void OnBossPhaseChanged(BossPhaseChangedEvent evt)
        {
            ShowPanel(bossHPPanel);
        }

        private void OnBossDefeated(BossDefeatedEvent evt)
        {
            HidePanel(bossHPPanel);
        }

        public void ShowHUD()
        {
            ShowPanel(hudPanel);
            FadeHUD(1f);
        }

        public void FadeHUD(float targetAlpha)
        {
            if (_hudCanvasGroup != null)
                StartCoroutine(FadeCanvasGroup(_hudCanvasGroup, targetAlpha, fadeDuration));
        }

        public void ShowPanel(GameObject panel)
        {
            if (panel != null) panel.SetActive(true);
        }

        public void HidePanel(GameObject panel)
        {
            if (panel != null) panel.SetActive(false);
        }

        public void HideAllPanels()
        {
            HidePanel(hudPanel);
            HidePanel(pausePanel);
            HidePanel(dialoguePanel);
            HidePanel(bossHPPanel);
            HidePanel(gameOverPanel);
            HidePanel(skillTreePanel);
            HidePanel(memoryFragmentPanel);
            HidePanel(settingsPanel);
        }

        public void ToggleSkillTree()
        {
            if (skillTreePanel == null) return;
            skillTreePanel.SetActive(!skillTreePanel.activeSelf);
        }

        public void ToggleMemoryFragments()
        {
            if (memoryFragmentPanel == null) return;
            memoryFragmentPanel.SetActive(!memoryFragmentPanel.activeSelf);
        }

        public System.Collections.IEnumerator FadeScreen(float targetAlpha, float duration)
        {
            if (fadeOverlay == null) yield break;

            fadeOverlay.gameObject.SetActive(true);
            float startAlpha = fadeOverlay.alpha;
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeOverlay.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            fadeOverlay.alpha = targetAlpha;
            if (targetAlpha <= 0) fadeOverlay.gameObject.SetActive(false);
        }

        private System.Collections.IEnumerator FadeCanvasGroup(CanvasGroup group, float targetAlpha, float duration)
        {
            float startAlpha = group.alpha;
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            group.alpha = targetAlpha;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
            EventBus.Unsubscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventBus.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
        }
    }
}
