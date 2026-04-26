using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using ShatteredLight.Core;
using ShatteredLight.Player;

namespace ShatteredLight.Bootstrap
{
    /// <summary>
    /// SampleScene has no premade game-over or ending UI. This subscribes to <see cref="PlayerDiedEvent"/>
    /// and shows a real game-over, and handles the prologue "strip" end trigger (story: journey continues).
    /// </summary>
    public class RuntimeSessionGameFlow : MonoBehaviour
    {
        [SerializeField] private int gameOverSortOrder = 500;

        private GameObject _overlayRoot;
        private bool _gameOverVisible;
        private bool _victoryVisible;

        private void OnEnable()
        {
            EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
        }

        private void OnPlayerDied(PlayerDiedEvent _)
        {
            if (_victoryVisible) return;
            ShowGameOver();
        }

        public void ShowPrologueComplete()
        {
            if (_victoryVisible || _gameOverVisible) return;
            _victoryVisible = true;
            if (Time.timeScale < 1f) Time.timeScale = 1f;
            GameManager.Instance?.ChangeState(GameState.Playing);

            BuildOverlay(
                "The ridge ends here for now",
                "Luma Village and the Whispering Forest await in the full journey —\n" +
                "per the GDD, Aren's path continues with memory fragments, boss duels, and the choice at the Dark Citadel.",
                showRetry: false,
                onPrimary: null,
                onSecondary: HideOverlay
            );
        }

        public void ShowGameOver()
        {
            if (_gameOverVisible) return;
            _gameOverVisible = true;
            GameManager.Instance?.ChangeState(GameState.GameOver);

            BuildOverlay(
                "Shattered...",
                "The light faded. Enemies deal damage on contact. Reach the golden gate to complete this prologue leg.",
                showRetry: true,
                onPrimary: RetryFromCheckpoint,
                onSecondary: GoMainMenuOrDismiss
            );
        }

        private void BuildOverlay(
            string title,
            string body,
            bool showRetry,
            System.Action onPrimary,
            System.Action onSecondary
        )
        {
            if (_overlayRoot != null)
                Destroy(_overlayRoot);

            _overlayRoot = new GameObject("SessionFlowOverlay");
            _overlayRoot.transform.SetParent(null, false);
            DontDestroyOnLoad(_overlayRoot);

            var canvas = _overlayRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = gameOverSortOrder;

            var scaler = _overlayRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            _overlayRoot.AddComponent<GraphicRaycaster>();

            var dim = new GameObject("Dim", typeof(RectTransform));
            dim.transform.SetParent(_overlayRoot.transform, false);
            var dimRt = dim.GetComponent<RectTransform>();
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = Vector2.one;
            dimRt.sizeDelta = Vector2.zero;
            var dimImage = dim.AddComponent<Image>();
            dimImage.color = new Color(0.02f, 0.02f, 0.06f, 0.88f);

            var titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(_overlayRoot.transform, false);
            var tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.5f, 0.58f);
            tRt.anchorMax = new Vector2(0.5f, 0.58f);
            tRt.anchoredPosition = Vector2.zero;
            tRt.sizeDelta = new Vector2(1000f, 80f);
            var tTmp = titleGo.AddComponent<TextMeshProUGUI>();
            tTmp.text = title;
            tTmp.fontSize = 46;
            tTmp.alignment = TextAlignmentOptions.Center;
            tTmp.color = new Color(1f, 0.92f, 0.85f);

            var bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(_overlayRoot.transform, false);
            var bRt = bodyGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0.5f, 0.38f);
            bRt.anchorMax = new Vector2(0.5f, 0.38f);
            bRt.anchoredPosition = Vector2.zero;
            bRt.sizeDelta = new Vector2(1000f, 200f);
            var bTmp = bodyGo.AddComponent<TextMeshProUGUI>();
            bTmp.text = body;
            bTmp.fontSize = 22;
            bTmp.alignment = TextAlignmentOptions.Center;
            bTmp.color = new Color(0.9f, 0.9f, 0.95f, 0.95f);
            bTmp.enableWordWrapping = true;

            if (showRetry)
            {
                CreateButton(_overlayRoot.transform, "Try again", new Vector2(0, -50f), onPrimary);
                if (onSecondary != null && BuildSettingsContainsMainMenu())
                    CreateButton(_overlayRoot.transform, "Main menu", new Vector2(0, -120f), onSecondary);
            }
            else
            {
                CreateButton(_overlayRoot.transform, "Continue", new Vector2(0, -80f), onSecondary ?? HideOverlay);
            }
        }

        private static bool BuildSettingsContainsMainMenu()
        {
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                var path = SceneUtility.GetScenePathByBuildIndex(i);
                if (string.IsNullOrEmpty(path)) continue;
                if (Path.GetFileNameWithoutExtension(path) == "MainMenu")
                    return true;
            }
            return false;
        }

        private void GoMainMenuOrDismiss()
        {
            Time.timeScale = 1f;
            if (BuildSettingsContainsMainMenu())
                GameManager.Instance?.ReturnToMainMenu();
            else
                RetryFromCheckpoint();
        }

        private GameObject CreateButton(Transform parent, string label, Vector2 yOffset, System.Action onClick)
        {
            var go = new GameObject("Btn_" + label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.28f);
            rt.anchorMax = new Vector2(0.5f, 0.28f);
            rt.anchoredPosition = yOffset;
            rt.sizeDelta = new Vector2(280f, 48f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.15f, 0.18f, 0.28f, 0.95f);
            var button = go.AddComponent<Button>();
            button.onClick.AddListener(() => onClick?.Invoke());

            var tGo = new GameObject("Text", typeof(RectTransform));
            tGo.transform.SetParent(go.transform, false);
            var tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.sizeDelta = Vector2.zero;
            var tmp = tGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 22;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return go;
        }

        private void HideOverlay()
        {
            if (_overlayRoot != null)
            {
                Destroy(_overlayRoot);
                _overlayRoot = null;
            }
            _victoryVisible = false;
            _gameOverVisible = false;
            Time.timeScale = 1f;
        }

        private void RetryFromCheckpoint()
        {
            Time.timeScale = 1f;
            if (_overlayRoot != null)
            {
                Destroy(_overlayRoot);
                _overlayRoot = null;
            }
            _gameOverVisible = false;
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            SceneLoader.Instance?.LoadScene(scene, () => GameManager.Instance?.ChangeState(GameState.Playing));
        }
    }

    /// <summary>Walk into this trigger at the east end of the prologue open strip to "finish" the demo.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class RuntimePrologueEndZone : MonoBehaviour
    {
        private bool _fired;

        private void Reset()
        {
            var c = GetComponent<Collider2D>();
            c.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_fired) return;
            if (other.GetComponentInParent<PlayerController>() == null) return;
            _fired = true;
            var flow = FindAnyObjectByType<RuntimeSessionGameFlow>();
            if (flow != null)
                flow.ShowPrologueComplete();
        }
    }
}
