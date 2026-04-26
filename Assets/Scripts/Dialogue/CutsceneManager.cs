using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using ShatteredLight.Core;
using ShatteredLight.Player;

namespace ShatteredLight.Dialogue
{
    public class CutsceneManager : MonoBehaviour
    {
        [System.Serializable]
        public class CutsceneEntry
        {
            public string cutsceneID;
            public PlayableDirector timeline;
            public bool disablePlayerInput = true;
            public bool showBlackBars = true;
        }

        [SerializeField] private List<CutsceneEntry> cutscenes = new();
        [SerializeField] private RectTransform topBlackBar;
        [SerializeField] private RectTransform bottomBlackBar;
        [SerializeField] private float blackBarHeight = 80f;
        [SerializeField] private float blackBarAnimDuration = 0.5f;

        private CutsceneEntry _activeCutscene;
        private PlayerController _playerController;

        public static CutsceneManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void PlayCutscene(string cutsceneID)
        {
            var entry = cutscenes.Find(c => c.cutsceneID == cutsceneID);
            if (entry == null || entry.timeline == null) return;

            _activeCutscene = entry;
            StartCoroutine(PlayCutsceneRoutine(entry));
        }

        private IEnumerator PlayCutsceneRoutine(CutsceneEntry entry)
        {
            GameManager.Instance?.ChangeState(GameState.Cutscene);
            EventBus.Publish(new CutsceneStartedEvent { CutsceneID = entry.cutsceneID });

            if (entry.disablePlayerInput)
            {
                _playerController = FindAnyObjectByType<PlayerController>();
                if (_playerController != null)
                    _playerController.SetMovementEnabled(false);
            }

            if (entry.showBlackBars)
                yield return StartCoroutine(AnimateBlackBars(true));

            entry.timeline.Play();

            while (entry.timeline.state == PlayState.Playing)
                yield return null;

            if (entry.showBlackBars)
                yield return StartCoroutine(AnimateBlackBars(false));

            if (entry.disablePlayerInput && _playerController != null)
                _playerController.SetMovementEnabled(true);

            GameManager.Instance?.ChangeState(GameState.Playing);
            EventBus.Publish(new CutsceneEndedEvent { CutsceneID = entry.cutsceneID });

            _activeCutscene = null;
        }

        public void SkipCutscene()
        {
            if (_activeCutscene == null) return;

            string cutsceneID = _activeCutscene.cutsceneID;
            _activeCutscene.timeline.Stop();
            StopAllCoroutines();

            if (_playerController != null)
                _playerController.SetMovementEnabled(true);

            _activeCutscene = null;
            StartCoroutine(AnimateBlackBars(false));
            GameManager.Instance?.ChangeState(GameState.Playing);
            EventBus.Publish(new CutsceneEndedEvent { CutsceneID = cutsceneID });
        }

        private IEnumerator AnimateBlackBars(bool show)
        {
            if (topBlackBar == null || bottomBlackBar == null) yield break;

            topBlackBar.gameObject.SetActive(true);
            bottomBlackBar.gameObject.SetActive(true);

            float startHeight = show ? 0 : blackBarHeight;
            float endHeight = show ? blackBarHeight : 0;
            float elapsed = 0;

            while (elapsed < blackBarAnimDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / blackBarAnimDuration);
                float h = Mathf.Lerp(startHeight, endHeight, t);

                topBlackBar.sizeDelta = new Vector2(topBlackBar.sizeDelta.x, h);
                bottomBlackBar.sizeDelta = new Vector2(bottomBlackBar.sizeDelta.x, h);

                yield return null;
            }

            if (!show)
            {
                topBlackBar.gameObject.SetActive(false);
                bottomBlackBar.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (_activeCutscene != null &&
                Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
                SkipCutscene();
        }
    }
}
