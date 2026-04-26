using System.Collections;
using UnityEngine;

namespace ShatteredLight.CameraSystem
{
    public class CinematicCamera : MonoBehaviour
    {
        [SerializeField] private float transitionSpeed = 3f;
        [SerializeField] private float defaultOrthoSize = 5f;

        private CameraFollow _cameraFollow;
        private UnityEngine.Camera _cam;
        private float _originalOrthoSize;
        private Coroutine _activeRoutine;

        private void Awake()
        {
            _cameraFollow = GetComponent<CameraFollow>();
            _cam = GetComponent<UnityEngine.Camera>();
            if (_cam != null)
                _originalOrthoSize = _cam.orthographicSize;
        }

        public void FocusOn(Vector3 position, float zoom = -1, float duration = 2f)
        {
            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _activeRoutine = StartCoroutine(FocusRoutine(position, zoom, duration));
        }

        public void ReturnToPlayer()
        {
            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _activeRoutine = StartCoroutine(ReturnRoutine());
        }

        public void PanBetween(Vector3 from, Vector3 to, float duration = 3f)
        {
            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _activeRoutine = StartCoroutine(PanRoutine(from, to, duration));
        }

        private IEnumerator FocusRoutine(Vector3 position, float zoom, float duration)
        {
            if (_cam == null) yield break;
            if (_cameraFollow != null) _cameraFollow.EnableCinematicMode(position);

            float targetZoom = zoom > 0 ? zoom : _originalOrthoSize * 0.7f;
            float startZoom = _cam.orthographicSize;
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                if (_cam != null) _cam.orthographicSize = Mathf.Lerp(startZoom, targetZoom, t);
                yield return null;
            }
        }

        private IEnumerator ReturnRoutine()
        {
            if (_cam == null) yield break;
            float startZoom = _cam.orthographicSize;
            float elapsed = 0;
            float duration = 1f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                if (_cam != null) _cam.orthographicSize = Mathf.Lerp(startZoom, _originalOrthoSize, t);
                yield return null;
            }

            if (_cameraFollow != null) _cameraFollow.DisableCinematicMode();
        }

        private IEnumerator PanRoutine(Vector3 from, Vector3 to, float duration)
        {
            from.z = transform.position.z;
            to.z = transform.position.z;

            if (_cameraFollow != null) _cameraFollow.EnableCinematicMode(from);

            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                Vector3 pos = Vector3.Lerp(from, to, t);
                if (_cameraFollow != null) _cameraFollow.EnableCinematicMode(pos);
                yield return null;
            }
        }
    }
}
