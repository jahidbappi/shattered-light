using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class IceDragon : BossBase
    {
        [Header("Ice Dragon")]
        [SerializeField] private float iceBreathDamage = 8f;
        [SerializeField] private float iceBreathRange = 6f;
        [SerializeField] private float tailSwipeDamage = 20f;
        [SerializeField] private float tailSwipeRange = 3f;
        [SerializeField] private float blizzardDamage = 5f;
        [SerializeField] private float diveBombDamage = 35f;
        [SerializeField] private float diveBombRange = 4f;
        [SerializeField] private GameObject iceBreathPrefab;
        [SerializeField] private GameObject icicleProjectilePrefab;
        [SerializeField] private LayerMask playerLayer;

        private bool _isFlying;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (CurrentPhase >= 2)
            {
                if (roll < 0.2f && !_isFlying)
                    StartCoroutine(TakeFlightAndDive());
                else if (roll < 0.4f)
                    StartCoroutine(IcicleBarrage());
                else if (dist <= tailSwipeRange)
                    StartCoroutine(TailSwipe());
                else
                    StartCoroutine(IceBreath());
            }
            else
            {
                if (dist <= tailSwipeRange && roll < 0.5f)
                    StartCoroutine(TailSwipe());
                else
                    StartCoroutine(IceBreath());
            }
        }

        private IEnumerator IceBreath()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("IceBreath");
            yield return new WaitForSeconds(0.4f);

            if (iceBreathPrefab != null)
            {
                float dir = isFacingRight ? 1f : -1f;
                var breath = Instantiate(iceBreathPrefab, transform.position + Vector3.right * dir, Quaternion.identity);
                breath.transform.localScale = new Vector3(dir, 1, 1);
                Destroy(breath, 2f);
            }

            for (int i = 0; i < 8; i++)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(
                    transform.position + Vector3.right * (isFacingRight ? 3f : -3f),
                    iceBreathRange * 0.5f, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, iceBreathDamage, gameObject);
                yield return new WaitForSeconds(0.15f);
            }

            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator TailSwipe()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("TailSwipe");
            yield return new WaitForSeconds(0.3f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, tailSwipeRange, playerLayer);
            foreach (var hit in hits)
            {
                DamageSystem.ApplyDamageToCollider(hit, tailSwipeDamage, gameObject);
                var kb = hit.GetComponent<KnockbackHandler>();
                kb?.ApplyKnockback(DirectionToPlayer() * -8f + Vector2.up * 4f);
            }

            CameraSystem.CameraShake.Instance?.Shake(0.4f);
            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator IcicleBarrage()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("IcicleBarrage");
            yield return new WaitForSeconds(0.3f);

            if (icicleProjectilePrefab != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    Vector3 spawnPos = transform.position + Vector3.up * 3 + Vector3.right * Random.Range(-3f, 3f);
                    var icicle = Instantiate(icicleProjectilePrefab, spawnPos, Quaternion.identity);
                    var icicleRb = icicle.GetComponent<Rigidbody2D>();
                    if (icicleRb != null) icicleRb.linearVelocity = Vector2.down * 10f;
                    Destroy(icicle, 4f);
                    yield return new WaitForSeconds(0.15f);
                }
            }

            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator TakeFlightAndDive()
        {
            isPerformingAction = true;
            _isFlying = true;
            if (animator != null) animator.SetTrigger("TakeFlight");

            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.up * 8f;
            yield return new WaitForSeconds(1f);
            rb.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(0.5f);

            if (player != null)
            {
                Vector3 targetPos = player.position + Vector3.up * 5;
                transform.position = new Vector3(player.position.x, targetPos.y, 0);
            }

            yield return new WaitForSeconds(0.3f);

            rb.linearVelocity = Vector2.down * 25f;
            yield return new WaitForSeconds(0.4f);

            CameraSystem.CameraShake.Instance?.Shake(0.8f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, diveBombRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, diveBombDamage, gameObject);

            rb.gravityScale = 3f;
            rb.linearVelocity = Vector2.zero;
            _isFlying = false;
            yield return new WaitForSeconds(1.5f);
            attackTimer = attackCooldown * 2f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            CameraSystem.CameraShake.Instance?.Shake(0.9f);
            if (animator != null) animator.SetTrigger("Roar");
            yield return new WaitForSeconds(2f);

            attackCooldown *= 0.7f;
            isPerformingAction = false;
        }
    }
}
