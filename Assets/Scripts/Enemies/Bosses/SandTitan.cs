using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class SandTitan : BossBase
    {
        [Header("Sand Titan")]
        [SerializeField] private float slamDamage = 22f;
        [SerializeField] private float slamRange = 3.5f;
        [SerializeField] private float sandstormDamage = 8f;
        [SerializeField] private float sandstormRadius = 6f;
        [SerializeField] private float sandstormDuration = 4f;
        [SerializeField] private float boulderDamage = 15f;
        [SerializeField] private GameObject sandstormPrefab;
        [SerializeField] private GameObject boulderPrefab;
        [SerializeField] private LayerMask playerLayer;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (CurrentPhase >= 2 && roll < 0.3f)
                StartCoroutine(Sandstorm());
            else if (dist <= slamRange)
                StartCoroutine(GroundSlam());
            else
                StartCoroutine(BoulderThrow());
        }

        private IEnumerator GroundSlam()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Slam");
            yield return new WaitForSeconds(0.6f);

            CameraSystem.CameraShake.Instance?.Shake(0.5f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, slamRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, slamDamage, gameObject);

            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator BoulderThrow()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Throw");
            yield return new WaitForSeconds(0.5f);

            if (boulderPrefab != null)
            {
                Vector2 dir = DirectionToPlayer();
                var boulder = Instantiate(boulderPrefab, transform.position + Vector3.up * 2, Quaternion.identity);
                var bRb = boulder.GetComponent<Rigidbody2D>();
                if (bRb != null) bRb.linearVelocity = dir * 12f + Vector2.up * 5f;
                Destroy(boulder, 5f);
            }

            yield return new WaitForSeconds(0.3f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator Sandstorm()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Sandstorm");
            CameraSystem.CameraShake.Instance?.Shake(0.4f);

            if (sandstormPrefab != null)
                Instantiate(sandstormPrefab, transform.position, Quaternion.identity);

            float elapsed = 0;
            while (elapsed < sandstormDuration)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, sandstormRadius, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, sandstormDamage * Time.deltaTime, gameObject);
                elapsed += Time.deltaTime;
                yield return null;
            }

            attackTimer = attackCooldown * 2f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            CameraSystem.CameraShake.Instance?.Shake(0.8f);
            yield return new WaitForSeconds(2f);

            attackCooldown *= 0.75f;
            isPerformingAction = false;
        }
    }
}
