using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShatteredLight.Utils;

namespace ShatteredLight.Core
{
    public class SceneLoader : Singleton<SceneLoader>
    {
        [SerializeField] private float minimumLoadTime = 1.5f;

        public event Action<float> OnLoadProgress;
        public event Action OnTransitionStart;
        public event Action OnTransitionMidpoint;
        public event Action OnTransitionEnd;

        public bool IsLoading { get; private set; }
        public string CurrentSceneName => SceneManager.GetActiveScene().name;

        public void LoadScene(string sceneName, Action onComplete = null)
        {
            if (IsLoading) return;
            StartCoroutine(LoadSceneRoutine(sceneName, onComplete));
        }

        public void ReloadCurrentScene()
        {
            LoadScene(CurrentSceneName);
        }

        private IEnumerator LoadSceneRoutine(string sceneName, Action onComplete)
        {
            IsLoading = true;
            EventBus.Publish(new SceneTransitionStartEvent { TargetScene = sceneName });
            OnTransitionStart?.Invoke();

            yield return new WaitForSecondsRealtime(0.5f);
            OnTransitionMidpoint?.Invoke();

            var op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            float elapsed = 0f;
            while (!op.isDone)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(op.progress / 0.9f);
                OnLoadProgress?.Invoke(progress);

                if (op.progress >= 0.9f && elapsed >= minimumLoadTime)
                    op.allowSceneActivation = true;

                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.3f);

            IsLoading = false;
            OnTransitionEnd?.Invoke();
            EventBus.Publish(new SceneTransitionEndEvent { LoadedScene = sceneName });
            onComplete?.Invoke();
        }
    }
}
