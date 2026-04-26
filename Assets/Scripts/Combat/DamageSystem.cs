using UnityEngine;
using ShatteredLight.Player;

namespace ShatteredLight.Combat
{
    public static class DamageSystem
    {
        public static float CalculateDamage(float baseDamage, float attackPower, float defense, float critMultiplier = 1f)
        {
            float rawDamage = baseDamage + attackPower * 0.5f;
            float mitigated = rawDamage * (100f / (100f + defense));
            return Mathf.Max(1f, mitigated * critMultiplier);
        }

        public static bool RollCrit(float critChance)
        {
            return Random.value < critChance;
        }

        public static Vector2 CalculateKnockback(Vector3 attackerPos, Vector3 targetPos, float force)
        {
            Vector2 dir = (targetPos - attackerPos).normalized;
            dir.y = 0.3f;
            return dir.normalized * force;
        }

        /// <summary>
        /// Applies damage to HealthSystem or PlayerStats (including on parents). Returns true if something took damage.
        /// </summary>
        public static bool ApplyDamageToCollider(Collider2D collider, float amount, GameObject attacker = null)
        {
            if (collider == null || amount <= 0f) return false;
            return ApplyDamageToGameObject(collider.gameObject, amount, attacker);
        }

        public static bool ApplyDamageToGameObject(GameObject target, float amount, GameObject attacker = null)
        {
            if (target == null || amount <= 0f) return false;

            // Player: prefer PlayerStats (defense, death -> PlayerDiedEvent) over HealthSystem on the same object.
            var stats = target.GetComponent<PlayerStats>();
            if (stats == null) stats = target.GetComponentInParent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(amount);
                return true;
            }

            var health = target.GetComponent<HealthSystem>();
            if (health == null) health = target.GetComponentInParent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(amount, attacker);
                return true;
            }

            return false;
        }

        public static void ApplyKnockbackToCollider(Collider2D collider, Vector2 force)
        {
            if (collider == null) return;
            ApplyKnockbackToGameObject(collider.gameObject, force);
        }

        public static void ApplyKnockbackToGameObject(GameObject target, Vector2 force)
        {
            if (target == null || force.sqrMagnitude < 0.0001f) return;

            var kb = target.GetComponent<KnockbackHandler>();
            if (kb == null) kb = target.GetComponentInParent<KnockbackHandler>();
            if (kb != null)
            {
                kb.ApplyKnockback(force);
                return;
            }

            var pc = target.GetComponent<PlayerController>();
            if (pc == null) pc = target.GetComponentInParent<PlayerController>();
            pc?.ApplyKnockback(force);
        }
    }
}

