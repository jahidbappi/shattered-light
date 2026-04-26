using UnityEngine;

namespace ShatteredLight.Progression
{
    public class GlitchEffect : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private float flickerRate = 5f;
        [SerializeField] private float flickerIntensity = 0.3f;
        [SerializeField] private float offsetIntensity = 0.05f;
        [SerializeField] private bool randomFlicker = true;

        private Vector3 _originalPosition;
        private Color _originalColor;
        private float _nextFlickerTime;

        private void Start()
        {
            if (targetRenderer == null)
                targetRenderer = GetComponent<SpriteRenderer>();

            _originalPosition = transform.localPosition;
            if (targetRenderer != null)
                _originalColor = targetRenderer.color;
        }

        private void Update()
        {
            if (targetRenderer == null) return;

            if (randomFlicker)
            {
                if (Time.time >= _nextFlickerTime)
                {
                    _nextFlickerTime = Time.time + Random.Range(0.5f, 2f) / flickerRate;
                    CancelInvoke(nameof(ResetGlitch));
                    ApplyGlitch();
                    Invoke(nameof(ResetGlitch), Random.Range(0.02f, 0.1f));
                }
            }
            else
            {
                float noise = Mathf.PerlinNoise(Time.time * flickerRate, 0);
                if (noise > 0.7f)
                {
                    ApplyGlitch();
                }
                else
                {
                    ResetGlitch();
                }
            }
        }

        private void ApplyGlitch()
        {
            Vector3 offset = new Vector3(
                Random.Range(-offsetIntensity, offsetIntensity),
                Random.Range(-offsetIntensity, offsetIntensity),
                0);
            transform.localPosition = _originalPosition + offset;

            float flash = Random.Range(1f - flickerIntensity, 1f);
            targetRenderer.color = new Color(_originalColor.r * flash, _originalColor.g * flash, _originalColor.b, _originalColor.a);
        }

        private void ResetGlitch()
        {
            transform.localPosition = _originalPosition;
            if (targetRenderer != null)
                targetRenderer.color = _originalColor;
        }
    }
}
