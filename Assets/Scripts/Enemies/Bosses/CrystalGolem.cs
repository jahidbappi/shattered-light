using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class CrystalGolem : BossBase
    {
        [Header("Crystal Golem")]
        [SerializeField] private float punchDamage = 20f;
        [SerializeField] private float punchRange = 2f;
        [SerializeField] private float crystalShardDamage = 8f;
        [SerializeField] private int shardCount = 5;
        [SerializeField] private float groundPoundDamage = 25f;
        [SerializeField] private float groundPoundRange = 4f;
        [SerializeField] private GameObject crystalShardPrefab;
        [SerializeField] private LayerMask playerLayer;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (CurrentPhase >= 2 && roll < 0.3f)
                StartCoroutine(GroundPound());
            else if (dist <= punchRange)
                StartCoroutine(CrystalPunch());
            else if (roll < 0.5f)
                StartCoroutine(ShardBarrage());
            else
                StartCoroutine(ChargePlayer());
        }

        private IEnumerator CrystalPunch()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Punch");
            yield return new WaitForSeconds(0.5f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, punchRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, punchDamage, gameObject);

            CameraSystem.CameraShake.Instance?.Shake(0.3f);
            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator ShardBarrage()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Shard");
            yield return new WaitForSeconds(0.3f);

            if (crystalShardPrefab != null)
            {
                for (int i = 0; i < shardCount; i++)
                {
                    float angle = -30f + (60f / shardCount) * i;
                    Vector2 dir = DirectionToPlayer();
                    dir = Quaternion.Euler(0, 0, angle) * dir;

                    var shard = Instantiate(crystalShardPrefab, transform.position + Vector3.up, Quaternion.identity);
                    var shardRb = shard.GetComponent<Rigidbody2D>();
                    if (shardRb != null) shardRb.linearVelocity = dir * 8f;

                    var hitbox = shard.GetComponent<Hitbox>();
                    if (hitbox != null) hitbox.Damage = crystalShardDamage;

                    Destroy(shard, 4f);
                    yield return new WaitForSeconds(0.1f);
                }
            }

            yield return new WaitForSeconds(0.3f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator ChargePlayer()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("Charge");
            yield return new WaitForSeconds(0.6f);

            Vector2 dir = DirectionToPlayer();
            float elapsed = 0f;
            while (elapsed < 0.5f)
            {
                rb.linearVelocity = dir * moveSpeed * 3f;
                elapsed += Time.deltaTime;

                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.2f, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, punchDamage * 0.8f, gameObject);

                yield return null;
            }

            rb.linearVelocity = Vector2.zero;
            CameraSystem.CameraShake.Instance?.Shake(0.3f);
            yield return new WaitForSeconds(0.8f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator GroundPound()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("GroundPound");

            rb.linearVelocity = new Vector2(0, 10f);
            yield return new WaitForSeconds(0.5f);

            rb.linearVelocity = new Vector2(0, -20f);
            yield return new WaitForSeconds(0.3f);

            CameraSystem.CameraShake.Instance?.Shake(0.7f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, groundPoundRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, groundPoundDamage, gameObject);

            yield return new WaitForSeconds(1f);
            attackTimer = attackCooldown * 1.5f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;
            CameraSystem.CameraShake.Instance?.Shake(0.8f);

            if (animator != null) animator.SetTrigger("PhaseChange");
            yield return new WaitForSeconds(2f);

            shardCount += 3;
            attackCooldown *= 0.8f;
            isPerformingAction = false;
        }
    }
}
