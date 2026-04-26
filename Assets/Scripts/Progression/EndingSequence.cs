using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;

namespace ShatteredLight.Progression
{
    public class EndingSequence : MonoBehaviour
    {
        [Header("Ending Type")]
        [SerializeField] private EndingType endingType;

        [Header("Cinematic")]
        [SerializeField] private UnityEngine.Playables.PlayableDirector timeline;
        [SerializeField] private CanvasGroup endingOverlay;
        [SerializeField] private TextMeshProUGUI endingTitleText;
        [SerializeField] private TextMeshProUGUI endingSubtitleText;
        [SerializeField] private TextMeshProUGUI endingNarrationText;

        [Header("Narration Lines")]
        [SerializeField] private string[] narrationLines;

        [Header("Title Cards")]
        [SerializeField] private string endingTitle;
        [SerializeField] private string endingSubtitle;

        [Header("Post-Ending")]
        [SerializeField] private Button returnToMenuButton;
        [SerializeField] private Button newGamePlusButton;
        [SerializeField] private CanvasGroup creditsGroup;

        [Header("Effects")]
        [SerializeField] private Image screenTint;
        [SerializeField] private ParticleSystem endingParticles;

        [Header("Timing")]
        [SerializeField] private float narrationTypeSpeed = 0.04f;
        [SerializeField] private float narrationPauseDuration = 2f;
        [SerializeField] private float titleFadeDuration = 2f;

        private void Start()
        {
            if (endingOverlay != null) endingOverlay.alpha = 0;
            if (creditsGroup != null) { creditsGroup.alpha = 0; creditsGroup.gameObject.SetActive(false); }

            returnToMenuButton?.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());
            newGamePlusButton?.onClick.AddListener(OnNewGamePlus);

            StartCoroutine(PlayEnding());
        }

        private IEnumerator PlayEnding()
        {
            GameManager.Instance?.ChangeState(GameState.Ending);
            yield return new WaitForSeconds(1f);

            switch (endingType)
            {
                case EndingType.Tragic: yield return PlayTragicEnding(); break;
                case EndingType.True: yield return PlayTrueEnding(); break;
                case EndingType.Secret: yield return PlaySecretEnding(); break;
            }

            yield return ShowTitleCard();
            yield return ShowCredits();
        }

        private IEnumerator PlayTragicEnding()
        {
            if (screenTint != null)
            {
                screenTint.color = new Color(0.3f, 0, 0.1f, 0);
                yield return FadeImage(screenTint, 0.6f, 3f);
            }

            if (timeline != null)
            {
                timeline.Play();
                while (timeline.state == UnityEngine.Playables.PlayState.Playing)
                    yield return null;
            }

            yield return PlayNarration();
        }

        private IEnumerator PlayTrueEnding()
        {
            if (screenTint != null)
            {
                screenTint.color = new Color(0.83f, 0.66f, 0.29f, 0);
                yield return FadeImage(screenTint, 0.3f, 2f);
            }

            if (endingParticles != null) endingParticles.Play();

            if (timeline != null)
            {
                timeline.Play();
                while (timeline.state == UnityEngine.Playables.PlayState.Playing)
                    yield return null;
            }

            yield return PlayNarration();
        }

        private IEnumerator PlaySecretEnding()
        {
            // Screen break effect
            CameraSystem.CameraShake.Instance?.Shake(1f);
            yield return new WaitForSeconds(0.5f);

            var glitch = FindAnyObjectByType<Timeline.ScreenGlitchController>();
            if (glitch != null) glitch.SetIntensity(1f);
            yield return new WaitForSeconds(2f);
            if (glitch != null) glitch.SetIntensity(0f);

            if (screenTint != null)
            {
                screenTint.color = new Color(1, 1, 1, 0);
                yield return FadeImage(screenTint, 1f, 1f);
                yield return new WaitForSeconds(1f);
                yield return FadeImage(screenTint, 0f, 2f);
            }

            if (endingParticles != null) endingParticles.Play();

            if (timeline != null)
            {
                timeline.Play();
                while (timeline.state == UnityEngine.Playables.PlayState.Playing)
                    yield return null;
            }

            yield return PlayNarration();
        }

        private IEnumerator PlayNarration()
        {
            if (narrationLines == null || narrationLines.Length == 0 || endingNarrationText == null) yield break;

            if (endingOverlay != null)
            {
                endingOverlay.gameObject.SetActive(true);
                yield return FadeCanvasGroup(endingOverlay, 1f, 1f);
            }

            foreach (var line in narrationLines)
            {
                endingNarrationText.text = "";
                foreach (char c in line)
                {
                    endingNarrationText.text += c;
                    yield return new WaitForSecondsRealtime(narrationTypeSpeed);
                }

                yield return new WaitForSecondsRealtime(narrationPauseDuration);
            }
        }

        private IEnumerator ShowTitleCard()
        {
            if (endingTitleText == null) yield break;

            endingTitleText.text = endingTitle;
            endingTitleText.alpha = 0;

            if (endingSubtitleText != null)
            {
                endingSubtitleText.text = endingSubtitle;
                endingSubtitleText.alpha = 0;
            }

            float elapsed = 0;
            while (elapsed < titleFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / titleFadeDuration);
                endingTitleText.alpha = t;
                if (endingTitleText != null)
                    endingTitleText.characterSpacing = Mathf.Lerp(20, 5, t);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(1f);

            if (endingSubtitleText != null)
            {
                elapsed = 0;
                while (elapsed < 1f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    endingSubtitleText.alpha = Mathf.Lerp(0, 0.7f, elapsed);
                    yield return null;
                }
            }

            yield return new WaitForSecondsRealtime(3f);
        }

        private IEnumerator ShowCredits()
        {
            if (creditsGroup == null) yield break;

            creditsGroup.gameObject.SetActive(true);
            yield return FadeCanvasGroup(creditsGroup, 1f, 1f);

            if (returnToMenuButton != null) returnToMenuButton.gameObject.SetActive(true);
            if (newGamePlusButton != null) newGamePlusButton.gameObject.SetActive(endingType == EndingType.Secret);
        }

        private void OnNewGamePlus()
        {
            GameManager.Instance?.StartNewGame();
        }

        private IEnumerator FadeImage(Image img, float targetAlpha, float duration)
        {
            float startAlpha = img.color.a;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                img.color = new Color(img.color.r, img.color.g, img.color.b, a);
                yield return null;
            }
        }

        private IEnumerator FadeCanvasGroup(CanvasGroup cg, float target, float duration)
        {
            float start = cg.alpha;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }
            cg.alpha = target;
        }
    }
}
