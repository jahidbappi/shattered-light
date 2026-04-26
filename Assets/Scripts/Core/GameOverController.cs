using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShatteredLight.Core
{
    public class GameOverController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private CanvasGroup gameOverCanvasGroup;
        [SerializeField] private TextMeshProUGUI gameOverText;
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private Button respawnButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Animation")]
        [SerializeField] private float fadeInDuration = 1.5f;
        [SerializeField] private float textDelay = 1f;

        private void OnEnable()
        {
            EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);

            respawnButton?.onClick.AddListener(OnRespawn);
            mainMenuButton?.onClick.AddListener(OnMainMenu);

            if (gameOverCanvasGroup != null)
            {
                gameOverCanvasGroup.alpha = 0;
                gameOverCanvasGroup.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);

            respawnButton?.onClick.RemoveListener(OnRespawn);
            mainMenuButton?.onClick.RemoveListener(OnMainMenu);
        }

        private void OnPlayerDied(PlayerDiedEvent evt)
        {
            StartCoroutine(ShowGameOver());
        }

        private IEnumerator ShowGameOver()
        {
            yield return new WaitForSecondsRealtime(1f);

            GameManager.Instance?.ChangeState(GameState.GameOver);

            if (gameOverCanvasGroup != null)
            {
                gameOverCanvasGroup.gameObject.SetActive(true);
                float elapsed = 0;
                while (elapsed < fadeInDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    gameOverCanvasGroup.alpha = Mathf.SmoothStep(0, 1, elapsed / fadeInDuration);
                    yield return null;
                }
            }

            yield return new WaitForSecondsRealtime(textDelay);

            if (gameOverText != null)
            {
                gameOverText.text = "Shattered...";
                float elapsed = 0;
                while (elapsed < 1f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    gameOverText.alpha = Mathf.Lerp(0, 1, elapsed);
                    gameOverText.characterSpacing = Mathf.Lerp(15, 5, elapsed);
                    yield return null;
                }
            }

            if (subtitleText != null)
            {
                subtitleText.text = "The light fades...";
                yield return new WaitForSecondsRealtime(0.5f);
                subtitleText.alpha = 0;
                float elapsed = 0;
                while (elapsed < 0.5f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    subtitleText.alpha = elapsed / 0.5f;
                    yield return null;
                }
            }

            if (respawnButton != null)
            {
                respawnButton.gameObject.SetActive(true);
                var cg = respawnButton.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = 0;
                float elapsed = 0;
                while (elapsed < 0.4f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    if (cg != null) cg.alpha = elapsed / 0.4f;
                    yield return null;
                }
            }
        }

        private void OnRespawn()
        {
            Time.timeScale = 1f;

            var save = SaveSystem.Instance?.CurrentSave;
            if (save != null && !string.IsNullOrEmpty(save.checkpointScene))
            {
                SceneLoader.Instance?.LoadScene(save.checkpointScene, () =>
                {
                    var player = FindAnyObjectByType<Player.PlayerStats>();
                    if (player != null)
                    {
                        player.Respawn(new Vector3(save.checkpointX, save.checkpointY, 0));
                    }
                    GameManager.Instance?.ChangeState(GameState.Playing);
                });
            }
            else
            {
                SceneLoader.Instance?.ReloadCurrentScene();
                GameManager.Instance?.ChangeState(GameState.Playing);
            }

            if (gameOverCanvasGroup != null)
                gameOverCanvasGroup.gameObject.SetActive(false);
        }

        private void OnMainMenu()
        {
            Time.timeScale = 1f;
            GameManager.Instance?.ReturnToMainMenu();
        }
    }
}
