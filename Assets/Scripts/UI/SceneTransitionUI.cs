using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class SceneTransitionUI : MonoBehaviour
    {
        public enum TransitionType { Fade, ShatteredGlass, DiamondWipe, BossIntro }

        [Header("Fade")]
        [SerializeField] private CanvasGroup fadeCanvasGroup;
        [SerializeField] private Image fadeImage;

        [Header("Shattered Glass")]
        [SerializeField] private Image[] glassShards;
        [SerializeField] private float shatterDuration = 1f;

        [Header("Boss Intro")]
        [SerializeField] private CanvasGroup bossIntroGroup;
        [SerializeField] private TextMeshProUGUI bossIntroName;
        [SerializeField] private TextMeshProUGUI bossIntroTitle;
        [SerializeField] private Image bossVignette;
        [SerializeField] private Image bossSlashLine;
        [SerializeField] private float bossIntroDuration = 3f;

        [Header("Level Title")]
        [SerializeField] private CanvasGroup levelTitleGroup;
        [SerializeField] private TextMeshProUGUI levelNameText;
        [SerializeField] private TextMeshProUGUI levelSubtitleText;

        [Header("Death")]
        [SerializeField] private CanvasGroup deathCanvasGroup;
        [SerializeField] private TextMeshProUGUI deathText;

        [Header("Colors")]
        [SerializeField] private Color defaultFadeColor = new Color(0.04f, 0.05f, 0.15f);
        [SerializeField] private Color deathFadeColor = new Color(0.3f, 0, 0);
        [SerializeField] private Color bossVignetteColor = new Color(0, 0, 0, 0.8f);

        private void Awake()
        {
            HideAll();
            var sceneLoader = SceneLoader.Instance;
            if (sceneLoader != null)
            {
                sceneLoader.OnTransitionStart += OnTransitionStart;
                sceneLoader.OnTransitionMidpoint += OnTransitionMidpoint;
                sceneLoader.OnTransitionEnd += OnTransitionEnd;
            }

            EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);
        }

        private void HideAll()
        {
            if (fadeCanvasGroup != null) { fadeCanvasGroup.alpha = 0; fadeCanvasGroup.gameObject.SetActive(false); }
            if (bossIntroGroup != null) { bossIntroGroup.alpha = 0; bossIntroGroup.gameObject.SetActive(false); }
            if (levelTitleGroup != null) { levelTitleGroup.alpha = 0; levelTitleGroup.gameObject.SetActive(false); }
            if (deathCanvasGroup != null) { deathCanvasGroup.alpha = 0; deathCanvasGroup.gameObject.SetActive(false); }
        }

        private void OnTransitionStart()
        {
            StartCoroutine(FadeIn(defaultFadeColor, 0.5f));
        }

        private void OnTransitionMidpoint() { }

        private void OnTransitionEnd()
        {
            StartCoroutine(FadeOut(0.5f));
        }

        public IEnumerator FadeIn(Color color, float duration)
        {
            if (fadeCanvasGroup == null) yield break;

            fadeCanvasGroup.gameObject.SetActive(true);
            if (fadeImage != null) fadeImage.color = color;

            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / duration);
                yield return null;
            }
            fadeCanvasGroup.alpha = 1;
        }

        public IEnumerator FadeOut(float duration)
        {
            if (fadeCanvasGroup == null) yield break;

            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(1, 0, elapsed / duration);
                yield return null;
            }
            fadeCanvasGroup.alpha = 0;
            fadeCanvasGroup.gameObject.SetActive(false);
        }

        public IEnumerator PlayShatterTransition()
        {
            if (glassShards == null || glassShards.Length == 0) yield break;

            foreach (var shard in glassShards)
            {
                if (shard == null) continue;
                shard.gameObject.SetActive(true);
                shard.rectTransform.localScale = Vector3.one;
                shard.color = new Color(1, 1, 1, 1);
            }

            yield return new WaitForSecondsRealtime(0.3f);

            float elapsed = 0;
            while (elapsed < shatterDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / shatterDuration;

                foreach (var shard in glassShards)
                {
                    if (shard == null) continue;
                    Vector2 dir = (shard.rectTransform.anchoredPosition - Vector2.zero).normalized;
                    shard.rectTransform.anchoredPosition += dir * 500f * Time.unscaledDeltaTime * t;
                    shard.rectTransform.Rotate(0, 0, Random.Range(-180f, 180f) * Time.unscaledDeltaTime);
                    shard.color = new Color(1, 1, 1, 1 - t);
                }
                yield return null;
            }

            foreach (var shard in glassShards)
                if (shard != null) shard.gameObject.SetActive(false);
        }

        public IEnumerator PlayBossIntro(string bossName, string title = "")
        {
            if (bossIntroGroup == null) yield break;

            bossIntroGroup.gameObject.SetActive(true);
            if (bossIntroName != null) bossIntroName.text = bossName;
            if (bossIntroTitle != null) bossIntroTitle.text = title;

            // Vignette fade in
            float elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                bossIntroGroup.alpha = Mathf.Lerp(0, 1, elapsed / 0.5f);
                yield return null;
            }

            // Name slash animation
            if (bossSlashLine != null)
            {
                bossSlashLine.gameObject.SetActive(true);
                var rect = bossSlashLine.rectTransform;
                float startWidth = 0;
                float targetWidth = 600;
                elapsed = 0;

                while (elapsed < 0.3f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = elapsed / 0.3f;
                    rect.sizeDelta = new Vector2(Mathf.Lerp(startWidth, targetWidth, t), rect.sizeDelta.y);
                    yield return null;
                }
            }

            yield return new WaitForSecondsRealtime(bossIntroDuration - 1.3f);

            // Fade out
            elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                bossIntroGroup.alpha = Mathf.Lerp(1, 0, elapsed / 0.5f);
                yield return null;
            }

            bossIntroGroup.gameObject.SetActive(false);
        }

        public IEnumerator ShowLevelTitle(string name, string subtitle, float displayDuration = 2f)
        {
            if (levelTitleGroup == null) yield break;

            levelTitleGroup.gameObject.SetActive(true);
            if (levelNameText != null) levelNameText.text = name;
            if (levelSubtitleText != null) levelSubtitleText.text = subtitle;

            float elapsed = 0;
            while (elapsed < 0.8f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / 0.8f);
                levelTitleGroup.alpha = t;

                if (levelNameText != null)
                    levelNameText.characterSpacing = Mathf.Lerp(20, 5, t);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(displayDuration);

            elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                levelTitleGroup.alpha = 1 - elapsed / 0.5f;
                yield return null;
            }

            levelTitleGroup.gameObject.SetActive(false);
        }

        private void OnPlayerDied(PlayerDiedEvent evt)
        {
            StartCoroutine(DeathTransition());
        }

        private IEnumerator DeathTransition()
        {
            if (deathCanvasGroup == null) yield break;

            deathCanvasGroup.gameObject.SetActive(true);
            if (deathText != null) deathText.text = "Shattered...";

            float elapsed = 0;
            while (elapsed < 1.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                deathCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / 1.5f);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(2f);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
            var sceneLoader = SceneLoader.Instance;
            if (sceneLoader != null)
            {
                sceneLoader.OnTransitionStart -= OnTransitionStart;
                sceneLoader.OnTransitionMidpoint -= OnTransitionMidpoint;
                sceneLoader.OnTransitionEnd -= OnTransitionEnd;
            }
        }
    }
}
