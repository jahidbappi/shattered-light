using UnityEngine;
using ShatteredLight.Utils;

namespace ShatteredLight.Core
{
    public class GameManager : Singleton<GameManager>
    {
        [Header("Debug")]
        [SerializeField] private bool showDebugInfo;

        public GameState CurrentState { get; private set; } = GameState.MainMenu;
        public int CurrentLevelIndex { get; set; }
        public bool IsPaused => CurrentState == GameState.Paused;
        public bool IsPlaying => CurrentState == GameState.Playing || CurrentState == GameState.BossFight;

        private GameState _stateBeforePause;

        protected override void OnInitialized()
        {
            Application.targetFrameRate = 60;
        }

        public void ChangeState(GameState newState)
        {
            if (CurrentState == newState) return;

            var oldState = CurrentState;
            CurrentState = newState;

            switch (newState)
            {
                case GameState.Paused:
                    _stateBeforePause = oldState;
                    Time.timeScale = 0f;
                    break;
                case GameState.Playing:
                case GameState.BossFight:
                    Time.timeScale = 1f;
                    break;
                case GameState.Dialogue:
                case GameState.Cutscene:
                    Time.timeScale = 1f;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 0f;
                    break;
            }

            EventBus.Publish(new GameStateChangedEvent { OldState = oldState, NewState = newState });
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Paused)
                ChangeState(_stateBeforePause);
            else if (IsPlaying)
                ChangeState(GameState.Paused);
        }

        public void ResumeFromDialogue()
        {
            ChangeState(GameState.Playing);
        }

        public void StartNewGame()
        {
            CurrentLevelIndex = 0;
            SaveSystem.Instance.CreateNewSave();
            SceneLoader.Instance.LoadScene("Level1_LumaVillage");
            ChangeState(GameState.Playing);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneLoader.Instance.LoadScene("MainMenu");
            ChangeState(GameState.MainMenu);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnGUI()
        {
            if (!showDebugInfo) return;
            GUI.Label(new Rect(10, 10, 300, 25), $"State: {CurrentState} | Level: {CurrentLevelIndex}");
        }
    }
}
