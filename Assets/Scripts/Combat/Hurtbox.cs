using System;
using UnityEngine;
using ShatteredLight.Player;

namespace ShatteredLight.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class Hurtbox : MonoBehaviour
    {
        public event Action<Hitbox> OnHit;

        private HealthSystem _healthSystem;
        private PlayerStats _playerStats;
        private KnockbackHandler _knockback;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _playerStats = GetComponentInParent<PlayerStats>();
            _healthSystem = GetComponentInParent<HealthSystem>();
            _knockback = GetComponentInParent<KnockbackHandler>();
        }

        public void ReceiveHit(Hitbox hitbox)
        {
            if (_playerStats != null)
            {
                _playerStats.TakeDamage(hitbox.Damage);
                ApplyKnockback(hitbox);
            }
            else if (_healthSystem != null && !_healthSystem.IsInvincible)
            {
                _healthSystem.TakeDamage(hitbox.Damage, hitbox.Owner);
                ApplyKnockback(hitbox);
            }

            OnHit?.Invoke(hitbox);
        }

        private void ApplyKnockback(Hitbox hitbox)
        {
            if (_knockback == null) return;
            Vector2 force = DamageSystem.CalculateKnockback(
                hitbox.Owner.transform.position,
                transform.position,
                hitbox.KnockbackForce
            );
            _knockback.ApplyKnockback(force);
        }
    }
}
