using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Title")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private float titleFadeDelay = 0.5f;
        [SerializeField] private float titleFadeDuration = 1.5f;
        [SerializeField] private float subtitleFadeDelay = 2f;

        [Header("Menu Buttons")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private float buttonStaggerDelay = 0.15f;

        [Header("Parallax Background")]
        [SerializeField] private RectTransform[] parallaxLayers;
        [SerializeField] private float[] parallaxSpeeds = { 0.5f, 1f, 1.5f, 2f, 2.5f };
        [SerializeField] private float parallaxAmplitude = 20f;

        [Header("Particles")]
        [SerializeField] private ParticleSystem lightFragmentParticles;
        [SerializeField] private ParticleSystem ambientDustParticles;

        [Header("Save Slots")]
        [SerializeField] private GameObject saveSlotPanel;
        [SerializeField] private SaveSlotUI[] saveSlotUIs;

        [Header("Settings")]
        [SerializeField] private GameObject settingsPanel;

        [Header("UI Animation")]
        [SerializeField] private CanvasGroup menuCanvasGroup;
        [SerializeField] private float glowPulseSpeed = 1.5f;

        private List<CanvasGroup> _buttonCanvasGroups = new();
        private bool _isTransitioning;

        private void Start()
        {
            SetupButtons();
            StartCoroutine(IntroSequence());
        }

        private void Update()
        {
            AnimateParallax();
            AnimateButtonGlow();
        }

        private void SetupButtons()
        {
            newGameButton?.onClick.AddListener(OnNewGame);
            continueButton?.onClick.AddListener(OnContinue);
            settingsButton?.onClick.AddListener(OnSettings);
            quitButton?.onClick.AddListener(OnQuit);

            Button[] buttons = { newGameButton, continueButton, settingsButton, quitButton };
            foreach (var btn in buttons)
            {
                if (btn == null) continue;
                var cg = btn.GetComponent<CanvasGroup>();
                if (cg == null) cg = btn.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0;
                _buttonCanvasGroups.Add(cg);
            }

            bool hasSave = SaveSystem.Instance != null &&
                           (SaveSystem.Instance.SaveExists(0) || SaveSystem.Instance.SaveExists(1) || SaveSystem.Instance.SaveExists(2));
            if (continueButton != null)
                continueButton.interactable = hasSave;
        }

        private IEnumerator IntroSequence()
        {
            if (menuCanvasGroup != null) menuCanvasGroup.alpha = 0;
            if (titleText != null) titleText.alpha = 0;
            if (subtitleText != null) subtitleText.alpha = 0;

            yield return new WaitForSeconds(titleFadeDelay);

            // Fade in title with light-fracture feel
            float elapsed = 0;
            while (elapsed < titleFadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / titleFadeDuration;
                float easedT = 1 - Mathf.Pow(1 - t, 3);

                if (titleText != null)
                {
                    titleText.alpha = easedT;
                    float spacing = Mathf.Lerp(30f, 8f, easedT);
                    titleText.characterSpacing = spacing;
                }

                yield return null;
            }

            yield return new WaitForSeconds(Mathf.Max(0f, subtitleFadeDelay - titleFadeDuration - titleFadeDelay));

            // Fade in subtitle
            elapsed = 0;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                if (subtitleText != null)
                    subtitleText.alpha = Mathf.Lerp(0, 0.7f, elapsed);
                yield return null;
            }

            // Stagger fade in buttons
            for (int i = 0; i < _buttonCanvasGroups.Count; i++)
            {
                StartCoroutine(FadeInButton(_buttonCanvasGroups[i]));
                yield return new WaitForSeconds(buttonStaggerDelay);
            }

            if (lightFragmentParticles != null)
                lightFragmentParticles.Play();
        }

        private IEnumerator FadeInButton(CanvasGroup cg)
        {
            float elapsed = 0;
            Vector3 startPos = cg.transform.localPosition + Vector3.left * 50;
            Vector3 targetPos = cg.transform.localPosition;
            cg.transform.localPosition = startPos;

            while (elapsed < 0.4f)
            {
                elapsed += Time.deltaTime;
                float t = 1 - Mathf.Pow(1 - elapsed / 0.4f, 3);
                cg.alpha = t;
                cg.transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }

            cg.alpha = 1;
            cg.transform.localPosition = targetPos;
        }

        private void AnimateParallax()
        {
            if (parallaxLayers == null) return;

            float time = Time.time;
            for (int i = 0; i < parallaxLayers.Length; i++)
            {
                if (parallaxLayers[i] == null) continue;
                float speed = i < parallaxSpeeds.Length ? parallaxSpeeds[i] : 1f;
                float x = Mathf.Sin(time * speed * 0.2f) * parallaxAmplitude;
                float y = Mathf.Cos(time * speed * 0.15f) * parallaxAmplitude * 0.5f;
                parallaxLayers[i].anchoredPosition = new Vector2(x, y);
            }
        }

        private void AnimateButtonGlow()
        {
            // Subtle pulse on focused/hovered buttons handled via event triggers in Unity
        }

        private void OnNewGame()
        {
            if (_isTransitioning) return;

            if (saveSlotPanel != null)
            {
                saveSlotPanel.SetActive(true);
                return;
            }

            StartCoroutine(StartNewGame(0));
        }

        private void OnContinue()
        {
            if (_isTransitioning) return;

            if (saveSlotPanel != null)
            {
                saveSlotPanel.SetActive(true);
                return;
            }

            StartCoroutine(LoadGame(0));
        }

        private void OnSettings()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(!settingsPanel.activeSelf);
        }

        private void OnQuit()
        {
            GameManager.Instance?.QuitGame();
        }

        public IEnumerator StartNewGame(int slot)
        {
            _isTransitioning = true;

            yield return StartCoroutine(FadeOutMenu());

            SaveSystem.Instance?.CreateNewSave(slot);
            GameManager.Instance?.StartNewGame();
        }

        public IEnumerator LoadGame(int slot)
        {
            _isTransitioning = true;

            if (SaveSystem.Instance != null && SaveSystem.Instance.LoadSave(slot))
            {
                yield return StartCoroutine(FadeOutMenu());

                string scene = SaveSystem.Instance.CurrentSave.currentSceneName;
                SceneLoader.Instance?.LoadScene(string.IsNullOrEmpty(scene) ? "Level1_LumaVillage" : scene);
                GameManager.Instance?.ChangeState(GameState.Playing);
            }
            else
            {
                _isTransitioning = false;
            }
        }

        private IEnumerator FadeOutMenu()
        {
            if (menuCanvasGroup == null) yield break;

            float elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                menuCanvasGroup.alpha = 1 - elapsed / 0.5f;
                yield return null;
            }
        }
    }

    [System.Serializable]
    public class SaveSlotUI
    {
        public Button slotButton;
        public TextMeshProUGUI slotNameText;
        public TextMeshProUGUI slotInfoText;
        public GameObject emptyState;
        public GameObject filledState;
        public Button deleteButton;
    }
}
