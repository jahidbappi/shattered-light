using System.Collections;
using UnityEngine;

namespace ShatteredLight.Core
{
    public class GameJuice : MonoBehaviour
    {
        public static GameJuice Instance { get; private set; }

        [Header("Hit Stop")]
        [SerializeField] private float hitStopDuration = 0.05f;
        [SerializeField] private float heavyHitStopDuration = 0.1f;

        [Header("Slow Motion")]
        [SerializeField] private float slowMotionTimeScale = 0.2f;

        private bool _isHitStopping;
        private Coroutine _slowMotionCoroutine;
        private bool _slowMotionScaled;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (_slowMotionScaled)
            {
                TimeScaleAuthority.PopScaledTime();
                _slowMotionScaled = false;
            }
        }

        public void HitStop(bool heavy = false)
        {
            if (_isHitStopping) return;
            float duration = heavy ? heavyHitStopDuration : hitStopDuration;
            StartCoroutine(HitStopRoutine(duration));
        }

        private IEnumerator HitStopRoutine(float duration)
        {
            _isHitStopping = true;
            TimeScaleAuthority.PushScaledTime(0f);
            yield return new WaitForSecondsRealtime(duration);
            TimeScaleAuthority.PopScaledTime();
            _isHitStopping = false;
        }

        public void SlowMotion(float duration)
        {
            if (_slowMotionCoroutine != null)
            {
                StopCoroutine(_slowMotionCoroutine);
                if (_slowMotionScaled)
                {
                    TimeScaleAuthority.PopScaledTime();
                    _slowMotionScaled = false;
                }
            }

            _slowMotionCoroutine = StartCoroutine(SlowMotionRoutine(duration));
        }

        private IEnumerator SlowMotionRoutine(float duration)
        {
            TimeScaleAuthority.PushScaledTime(slowMotionTimeScale);
            _slowMotionScaled = true;
            yield return new WaitForSecondsRealtime(duration);
            TimeScaleAuthority.PopScaledTime();
            _slowMotionScaled = false;
            _slowMotionCoroutine = null;
        }

        public void ScreenFlash(Camera cam, Color color, float duration = 0.1f)
        {
            StartCoroutine(FlashRoutine(cam, color, duration));
        }

        private IEnumerator FlashRoutine(Camera cam, Color color, float duration)
        {
            if (cam == null) yield break;

            Color originalBg = cam.backgroundColor;
            cam.backgroundColor = color;
            yield return new WaitForSecondsRealtime(duration);
            cam.backgroundColor = originalBg;
        }

        public static void ShakeTransform(Transform t, float intensity = 0.1f, float duration = 0.2f)
        {
            if (t == null) return;
            Instance?.StartCoroutine(Instance.ShakeTransformRoutine(t, intensity, duration));
        }

        private IEnumerator ShakeTransformRoutine(Transform t, float intensity, float duration)
        {
            Vector3 original = t.localPosition;
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float x = Random.Range(-intensity, intensity);
                float y = Random.Range(-intensity, intensity);
                t.localPosition = original + new Vector3(x, y, 0);
                yield return null;
            }

            t.localPosition = original;
        }
    }
}
