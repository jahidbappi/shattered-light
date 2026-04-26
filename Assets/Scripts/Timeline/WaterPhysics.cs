using UnityEngine;

namespace ShatteredLight.Timeline
{
    public class WaterPhysics : MonoBehaviour
    {
        [SerializeField] private float buoyancyForce = 5f;
        [SerializeField] private float waterDrag = 3f;
        [SerializeField] private float swimSpeed = 4f;
        [SerializeField] private Color waterTint = new Color(0, 0.5f, 0.7f, 0.3f);
        [SerializeField] private ParticleSystem bubbleParticles;

        private float _originalGravityScale;
        private float _originalDamping;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                _originalGravityScale = rb.gravityScale;
                _originalDamping = rb.linearDamping;
                rb.gravityScale = 0.3f;
                rb.linearDamping = waterDrag;
            }

            if (bubbleParticles != null)
                bubbleParticles.Play();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.AddForce(Vector2.up * buoyancyForce * Time.fixedDeltaTime, ForceMode2D.Force);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = _originalGravityScale;
                rb.linearDamping = _originalDamping;
            }

            if (bubbleParticles != null)
                bubbleParticles.Stop();
        }
    }
}
