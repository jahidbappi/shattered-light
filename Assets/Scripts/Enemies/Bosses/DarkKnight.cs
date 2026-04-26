using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class DarkKnight : BossBase
    {
        [Header("Dark Knight")]
        [SerializeField] private float slashDamage = 15f;
        [SerializeField] private float slashRange = 2f;
        [SerializeField] private float shieldBashDamage = 12f;
        [SerializeField] private float darkLungeDamage = 25f;
        [SerializeField] private float lungeSpeed = 15f;
        [SerializeField] private float blockDuration = 1.5f;
        [SerializeField] private LayerMask playerLayer;

        private bool _isBlocking;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (roll < 0.15f)
                StartCoroutine(Block());
            else if (dist > slashRange * 2f)
                StartCoroutine(DarkLunge());
            else if (roll < 0.5f)
                StartCoroutine(SlashCombo());
            else
                StartCoroutine(ShieldBash());
        }

        private IEnumerator SlashCombo()
        {
            isPerformingAction = true;

            for (int i = 0; i < 3; i++)
            {
                if (animator != null) animator.SetTrigger("Slash");
                yield return new WaitForSeconds(0.2f);

                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, slashRange, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, slashDamage, gameObject);

                yield return new WaitForSeconds(0.25f);
            }

            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator ShieldBash()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("ShieldBash");
            yield return new WaitForSeconds(0.3f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, slashRange * 1.2f, playerLayer);
            foreach (var hit in hits)
            {
                DamageSystem.ApplyDamageToCollider(hit, shieldBashDamage, gameObject);
                var kb = hit.GetComponent<KnockbackHandler>();
                kb?.ApplyKnockback(DirectionToPlayer() * 10f);
            }

            CameraSystem.CameraShake.Instance?.Shake(0.3f);
            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator DarkLunge()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Lunge");
            yield return new WaitForSeconds(0.4f);

            Vector2 dir = DirectionToPlayer();
            float elapsed = 0;
            while (elapsed < 0.25f)
            {
                rb.linearVelocity = dir * lungeSpeed;
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.2f, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, darkLungeDamage, gameObject);
                elapsed += Time.deltaTime;
                yield return null;
            }

            rb.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator Block()
        {
            isPerformingAction = true;
            _isBlocking = true;

            var col = health != null ? health.GetComponent<Collider2D>() : null;
            if (col != null) col.enabled = false;
            if (animator != null) animator.SetBool("Blocking", true);

            yield return new WaitForSeconds(blockDuration);

            _isBlocking = false;
            if (col != null) col.enabled = true;
            if (animator != null) animator.SetBool("Blocking", false);

            attackTimer = 0.3f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            CameraSystem.CameraShake.Instance?.Shake(0.6f);
            yield return new WaitForSeconds(1.5f);

            attackCooldown *= 0.8f;
            slashDamage *= 1.2f;
            isPerformingAction = false;
        }
    }
}
