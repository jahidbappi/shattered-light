using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class ShadowBeast : BossBase
    {
        [Header("Shadow Beast")]
        [SerializeField] private float lungeSpeed = 12f;
        [SerializeField] private float lungeDamage = 15f;
        [SerializeField] private float swipeDamage = 10f;
        [SerializeField] private float swipeRange = 2f;
        [SerializeField] private float shadowDashSpeed = 18f;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private GameObject shadowTrailPrefab;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (CurrentPhase >= 2 && roll < 0.3f)
                StartCoroutine(ShadowDash());
            else if (dist > swipeRange * 1.5f)
                StartCoroutine(Lunge());
            else
                StartCoroutine(Swipe());
        }

        private IEnumerator Swipe()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Attack");
            yield return new WaitForSeconds(0.3f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, swipeRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, swipeDamage, gameObject);

            yield return new WaitForSeconds(0.4f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator Lunge()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Lunge");

            yield return new WaitForSeconds(0.4f);

            Vector2 dir = DirectionToPlayer();
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                rb.linearVelocity = dir * lungeSpeed;
                elapsed += Time.deltaTime;

                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1f, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, lungeDamage, gameObject);

                yield return null;
            }

            rb.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator ShadowDash()
        {
            isPerformingAction = true;

            if (shadowTrailPrefab != null)
                Instantiate(shadowTrailPrefab, transform.position, Quaternion.identity);

            Vector2 dir = DirectionToPlayer();
            rb.linearVelocity = dir * shadowDashSpeed;

            yield return new WaitForSeconds(0.2f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.5f, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, lungeDamage * 1.5f, gameObject);

            rb.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            attackTimer = attackCooldown * 0.8f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            if (animator != null) animator.SetTrigger("Roar");
            CameraSystem.CameraShake.Instance?.Shake(0.6f);

            yield return new WaitForSeconds(1.5f);

            attackCooldown *= 0.75f;
            moveSpeed *= 1.3f;
            isPerformingAction = false;
        }
    }
}
