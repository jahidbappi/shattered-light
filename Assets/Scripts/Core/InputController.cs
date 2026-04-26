using UnityEngine;
using UnityEngine.InputSystem;

namespace ShatteredLight.Core
{
    public class InputController : MonoBehaviour
    {
        private PlayerInput _playerInput;

        private void Start()
        {
            _playerInput = GetComponent<PlayerInput>();
            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;

            bool escapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            if (escapePressed)
            {
                if (GameManager.Instance.CurrentState == GameState.Dialogue)
                    return;

                GameManager.Instance.TogglePause();
            }
        }

        private void OnGameStateChanged(GameStateChangedEvent evt)
        {
            if (_playerInput == null) return;

            switch (evt.NewState)
            {
                case GameState.Playing:
                case GameState.BossFight:
                    _playerInput.SwitchCurrentActionMap("Player");
                    break;
                case GameState.Paused:
                case GameState.Dialogue:
                case GameState.MainMenu:
                    _playerInput.SwitchCurrentActionMap("UI");
                    break;
            }
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
        }
    }
}
