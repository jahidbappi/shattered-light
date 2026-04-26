using UnityEngine;

namespace ShatteredLight.Combat
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class KnockbackHandler : MonoBehaviour
    {
        [SerializeField] private float knockbackResistance = 0f;
        [SerializeField] private float knockbackDuration = 0.2f;

        private Rigidbody2D _rb;
        private float _knockbackTimer;
        public bool IsKnockedBack => _knockbackTimer > 0;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (_knockbackTimer > 0)
                _knockbackTimer -= Time.deltaTime;
        }

        public void ApplyKnockback(Vector2 force)
        {
            float resistMult = Mathf.Max(0, 1f - knockbackResistance);
            _rb.linearVelocity = Vector2.zero;
            _rb.AddForce(force * resistMult, ForceMode2D.Impulse);
            _knockbackTimer = knockbackDuration;
        }
    }
}
