using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class ForestGuardian : BossBase
    {
        [Header("Forest Guardian")]
        [SerializeField] private float vineLashDamage = 12f;
        [SerializeField] private float vineLashRange = 4f;
        [SerializeField] private float rootSlamDamage = 20f;
        [SerializeField] private float rootSlamRange = 3f;
        [SerializeField] private float sporeCloudDamage = 5f;
        [SerializeField] private float sporeCloudRadius = 5f;
        [SerializeField] private GameObject vineProjectilePrefab;
        [SerializeField] private GameObject sporePrefab;
        [SerializeField] private LayerMask playerLayer;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (CurrentPhase >= 2 && roll < 0.25f)
                StartCoroutine(SporeCloud());
            else if (dist > vineLashRange)
                StartCoroutine(VineWhip());
            else if (roll < 0.5f)
                StartCoroutine(RootSlam());
            else
                StartCoroutine(VineWhip());
        }

        private IEnumerator VineWhip()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("VineWhip");
            yield return new WaitForSeconds(0.5f);

            if (vineProjectilePrefab != null)
            {
                Vector2 dir = DirectionToPlayer();
                var vine = Instantiate(vineProjectilePrefab, transform.position + Vector3.up, Quaternion.identity);
                var vineRb = vine.GetComponent<Rigidbody2D>();
                if (vineRb != null) vineRb.linearVelocity = dir * 10f;
                Destroy(vine, 3f);
            }

            yield return new WaitForSeconds(0.3f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator RootSlam()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("RootSlam");
            yield return new WaitForSeconds(0.7f);

            CameraSystem.CameraShake.Instance?.Shake(0.4f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, rootSlamRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, rootSlamDamage, gameObject);

            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator SporeCloud()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Spore");

            if (sporePrefab != null)
            {
                var spore = Instantiate(sporePrefab, player != null ? player.position : transform.position, Quaternion.identity);
                Destroy(spore, 4f);
            }

            yield return new WaitForSeconds(0.5f);

            for (int i = 0; i < 6; i++)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(
                    player != null ? player.position : transform.position, sporeCloudRadius, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, sporeCloudDamage, gameObject);
                yield return new WaitForSeconds(0.5f);
            }

            attackTimer = attackCooldown * 1.5f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            if (animator != null) animator.SetTrigger("Enrage");
            CameraSystem.CameraShake.Instance?.Shake(0.5f);
            yield return new WaitForSeconds(2f);

            attackCooldown *= 0.7f;
            isPerformingAction = false;
        }
    }
}
