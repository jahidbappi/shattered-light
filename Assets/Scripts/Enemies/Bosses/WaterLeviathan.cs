using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;

namespace ShatteredLight.Enemies.Bosses
{
    public class WaterLeviathan : BossBase
    {
        [Header("Water Leviathan")]
        [SerializeField] private float tailSwipeDamage = 18f;
        [SerializeField] private float tailSwipeRange = 3f;
        [SerializeField] private float waterSpoutDamage = 12f;
        [SerializeField] private float tidalWaveDamage = 30f;
        [SerializeField] private float tidalWaveSpeed = 10f;
        [SerializeField] private GameObject waterSpoutPrefab;
        [SerializeField] private GameObject tidalWavePrefab;
        [SerializeField] private LayerMask playerLayer;

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            if (CurrentPhase >= 2 && roll < 0.25f)
                StartCoroutine(TidalWave());
            else if (dist <= tailSwipeRange)
                StartCoroutine(TailSwipe());
            else
                StartCoroutine(WaterSpout());
        }

        private IEnumerator TailSwipe()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("TailSwipe");
            yield return new WaitForSeconds(0.4f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, tailSwipeRange, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, tailSwipeDamage, gameObject);

            CameraSystem.CameraShake.Instance?.Shake(0.3f);
            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator WaterSpout()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("WaterSpout");
            yield return new WaitForSeconds(0.3f);

            if (waterSpoutPrefab != null && player != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector3 spawnPos = player.position + new Vector3(Random.Range(-2f, 2f), -1f, 0);
                    var spout = Instantiate(waterSpoutPrefab, spawnPos, Quaternion.identity);
                    Destroy(spout, 2f);
                    yield return new WaitForSeconds(0.4f);
                }
            }

            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator TidalWave()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("TidalWave");
            CameraSystem.CameraShake.Instance?.Shake(0.5f);
            yield return new WaitForSeconds(1f);

            if (tidalWavePrefab != null)
            {
                Vector2 dir = DirectionToPlayer();
                var wave = Instantiate(tidalWavePrefab, transform.position, Quaternion.identity);
                var waveRb = wave.GetComponent<Rigidbody2D>();
                if (waveRb != null) waveRb.linearVelocity = dir * tidalWaveSpeed;
                Destroy(wave, 5f);
            }

            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown * 1.5f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            CameraSystem.CameraShake.Instance?.Shake(0.7f);
            if (animator != null) animator.SetTrigger("Submerge");
            yield return new WaitForSeconds(2.5f);

            attackCooldown *= 0.7f;
            isPerformingAction = false;
        }
    }
}
