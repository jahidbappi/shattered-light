using UnityEngine;

namespace ShatteredLight.CameraSystem
{
    /// <summary>
    /// Trauma-based screen shake. Camera position is controlled by <see cref="CameraFollow"/>;
    /// this component only supplies a per-frame offset so it never fights the follow logic.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private float maxShakeMagnitude = 0.5f;
        [SerializeField] private float traumaDecayRate = 1.5f;
        [SerializeField] private float shakeFrequency = 25f;

        private float _trauma;
        private float _seed;
        private bool _enabled = true;

        public static CameraShake Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            _seed = Random.Range(0f, 1000f);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Update()
        {
            if (_trauma > 0f)
                _trauma = Mathf.Max(0f, _trauma - traumaDecayRate * Time.unscaledDeltaTime);
        }

        /// <summary>World-space offset applied by <see cref="CameraFollow"/> after smoothing.</summary>
        public Vector3 GetOffset()
        {
            if (!_enabled || _trauma <= 0f)
                return Vector3.zero;

            float shake = _trauma * _trauma;

            float offsetX = maxShakeMagnitude * shake * (Mathf.PerlinNoise(_seed, Time.unscaledTime * shakeFrequency) * 2f - 1f);
            float offsetY = maxShakeMagnitude * shake * (Mathf.PerlinNoise(_seed + 100f, Time.unscaledTime * shakeFrequency) * 2f - 1f);

            return new Vector3(offsetX, offsetY, 0f);
        }

        public void AddTrauma(float amount)
        {
            _trauma = Mathf.Clamp01(_trauma + amount);
        }

        public void Shake(float intensity = 0.5f)
        {
            AddTrauma(intensity);
        }

        public void SetEnabled(bool enabled)
        {
            _enabled = enabled;
        }
    }
}
