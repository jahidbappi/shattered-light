using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShatteredLight.Progression
{
    public class TutorialTrigger : MonoBehaviour
    {
        [SerializeField] private string tutorialText;
        [SerializeField] private Sprite keyIcon;
        [SerializeField] private float displayDuration = 3f;
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private CanvasGroup tutorialPopup;
        [SerializeField] private TextMeshProUGUI tutorialTextUI;
        [SerializeField] private Image tutorialKeyIcon;

        private bool _hasTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || (_hasTriggered && triggerOnce)) return;
            _hasTriggered = true;
            StartCoroutine(ShowTutorial());
        }

        private IEnumerator ShowTutorial()
        {
            if (tutorialPopup == null) yield break;

            if (tutorialTextUI != null) tutorialTextUI.text = tutorialText;
            if (tutorialKeyIcon != null && keyIcon != null) tutorialKeyIcon.sprite = keyIcon;

            tutorialPopup.gameObject.SetActive(true);
            float elapsed = 0;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                tutorialPopup.alpha = Mathf.Lerp(0, 1, elapsed / 0.3f);
                yield return null;
            }

            yield return new WaitForSeconds(displayDuration);

            elapsed = 0;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                tutorialPopup.alpha = Mathf.Lerp(1, 0, elapsed / 0.3f);
                yield return null;
            }

            tutorialPopup.gameObject.SetActive(false);
        }
    }
}
