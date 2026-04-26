using UnityEngine;

namespace ShatteredLight.Timeline
{
    public class IcePhysics : MonoBehaviour
    {
        [SerializeField] private float slideMultiplier = 1.5f;
        [SerializeField] private float friction = 0.3f;
        [SerializeField] private PhysicsMaterial2D iceMaterial;

        private void Start()
        {
            if (iceMaterial != null)
            {
                var collider = GetComponent<Collider2D>();
                if (collider != null)
                    collider.sharedMaterial = iceMaterial;
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag("Player")) return;

            var rb = collision.rigidbody;
            if (rb != null)
            {
                float currentVelX = rb.linearVelocity.x;
                if (Mathf.Abs(currentVelX) > 0.1f)
                    rb.AddForce(Vector2.right * Mathf.Sign(currentVelX) * slideMultiplier);
            }
        }
    }
}
