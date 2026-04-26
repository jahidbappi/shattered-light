using UnityEngine;
using ShatteredLight.Core;

namespace ShatteredLight.Timeline
{
    public class TimeDistortionZone : MonoBehaviour
    {
        public enum DistortionType { SlowMotion, FastForward }

        [SerializeField] private DistortionType type = DistortionType.SlowMotion;
        [SerializeField] private float timeScale = 0.5f;
        [SerializeField] private ParticleSystem distortionParticles;
        [SerializeField] private SpriteRenderer zoneVisual;
        [SerializeField] private Color slowColor = new Color(0.3f, 0.5f, 0.8f, 0.2f);
        [SerializeField] private Color fastColor = new Color(0.8f, 0.5f, 0.2f, 0.2f);

        private void Start()
        {
            if (zoneVisual != null)
                zoneVisual.color = type == DistortionType.SlowMotion ? slowColor : fastColor;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            float target = type == DistortionType.SlowMotion ? timeScale : 1f / Mathf.Max(timeScale, 0.01f);
            TimeScaleAuthority.PushScaledTime(target);

            if (distortionParticles != null)
                distortionParticles.Play();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            TimeScaleAuthority.PopScaledTime();

            if (distortionParticles != null)
                distortionParticles.Stop();
        }
    }
}
