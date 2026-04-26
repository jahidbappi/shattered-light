using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies
{
    public class EnemyAI : EnemyBase
    {
        [Header("AI Specific")]
        [SerializeField] private float attackWindup = 0.3f;
        [SerializeField] private float attackHitDelay = 0.15f;
        [SerializeField] private LayerMask playerLayer;

        private float _attackWindupTimer;
        private bool _isPerformingAttack;

        protected override void UpdateAttack()
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            if (!_isPerformingAttack)
            {
                _isPerformingAttack = true;
                _attackWindupTimer = attackWindup;
                if (animator != null) animator.SetTrigger("Attack");
            }

            _attackWindupTimer -= Time.deltaTime;

            if (_attackWindupTimer <= 0 && _isPerformingAttack)
            {
                PerformAttack();
                _isPerformingAttack = false;
                attackTimer = attackCooldown;
                ChangeState(EnemyState.Chase);
            }
        }

        protected override void PerformAttack()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, playerLayer);
            foreach (var hit in hits)
            {
                if (!DamageSystem.ApplyDamageToCollider(hit, attackDamage, gameObject))
                    continue;
                Vector2 force = DamageSystem.CalculateKnockback(transform.position, hit.transform.position, 5f);
                DamageSystem.ApplyKnockbackToCollider(hit, force);
            }
        }
    }
}
