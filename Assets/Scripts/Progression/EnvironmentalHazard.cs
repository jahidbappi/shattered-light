using UnityEngine;
using ShatteredLight.Combat;
using ShatteredLight.Player;

namespace ShatteredLight.Progression
{
    public class EnvironmentalHazard : MonoBehaviour
    {
        public enum HazardType { Spikes, FallingPlatform, TimedTrap, Lava, Void }

        [SerializeField] private HazardType hazardType;
        [SerializeField] private float damage = 20f;
        [SerializeField] private float damageCooldown = 1f;
        [SerializeField] private float knockbackForce = 8f;
        [SerializeField] private bool instantKill;

        [Header("Falling Platform")]
        [SerializeField] private float fallDelay = 0.5f;
        [SerializeField] private float respawnDelay = 3f;

        [Header("Timed Trap")]
        [SerializeField] private float activeTime = 1f;
        [SerializeField] private float inactiveTime = 2f;

        private float _cooldownTimer;
        private Vector3 _originalPosition;
        private bool _isActive = true;
        private Rigidbody2D _rb;

        private void Start()
        {
            _originalPosition = transform.position;
            _rb = GetComponent<Rigidbody2D>();

            if (hazardType == HazardType.TimedTrap)
                StartCoroutine(TimedTrapCycle());
        }

        private void Update()
        {
            _cooldownTimer -= Time.deltaTime;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (hazardType == HazardType.FallingPlatform)
            {
                Invoke(nameof(StartFalling), fallDelay);
                return;
            }

            DealDamage(other.gameObject);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || !_isActive) return;
            if (hazardType == HazardType.FallingPlatform) return;

            DealDamage(other.gameObject);
        }

        private void DealDamage(GameObject target)
        {
            if (_cooldownTimer > 0) return;
            _cooldownTimer = damageCooldown;

            float dmg = damage;
            if (instantKill)
            {
                var health = target.GetComponentInParent<HealthSystem>();
                var ps = target.GetComponentInParent<PlayerStats>();
                if (health != null) dmg = health.MaxHP * 10;
                else if (ps != null) dmg = ps.MaxHP * 10;
            }

            DamageSystem.ApplyDamageToGameObject(target, dmg, gameObject);

            Vector2 dir = (target.transform.position - transform.position).normalized;
            dir.y = 0.5f;
            DamageSystem.ApplyKnockbackToGameObject(target, dir.normalized * knockbackForce);
        }

        private void StartFalling()
        {
            if (_rb != null)
            {
                _rb.bodyType = RigidbodyType2D.Dynamic;
                _rb.gravityScale = 3f;
            }

            Invoke(nameof(RespawnPlatform), respawnDelay);
        }

        private void RespawnPlatform()
        {
            if (_rb != null)
            {
                _rb.bodyType = RigidbodyType2D.Kinematic;
                _rb.linearVelocity = Vector2.zero;
            }

            transform.position = _originalPosition;
        }

        private System.Collections.IEnumerator TimedTrapCycle()
        {
            while (true)
            {
                _isActive = true;
                SetVisual(true);
                yield return new WaitForSeconds(activeTime);

                _isActive = false;
                SetVisual(false);
                yield return new WaitForSeconds(inactiveTime);
            }
        }

        private void SetVisual(bool active)
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = active ? Color.white : new Color(1, 1, 1, 0.3f);
        }
    }
}
