using UnityEngine;

namespace ShatteredLight.Bootstrap
{
    /// <summary>
    /// Soft vertical bobbing + slow rotation, used for coins, gems and atmospheric props.
    /// </summary>
    public class RuntimeBobbing : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.3f;
        [SerializeField] private float frequency = 1.2f;
        [SerializeField] private float rotationSpeed = 35f;
        private float _baseY;
        private float _phase;

        public void Configure(float amp, float freq, float baseY)
        {
            amplitude = amp;
            frequency = freq;
            _baseY = baseY;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Awake()
        {
            if (_baseY == 0f) _baseY = transform.position.y;
            if (_phase == 0f) _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            Vector3 p = transform.position;
            p.y = _baseY + Mathf.Sin(Time.time * frequency * Mathf.PI * 2f + _phase) * amplitude;
            transform.position = p;

            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime, Space.World);
        }
    }
}
