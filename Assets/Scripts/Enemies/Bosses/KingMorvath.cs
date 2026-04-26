using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;
using ShatteredLight.Core;

namespace ShatteredLight.Enemies.Bosses
{
    public class KingMorvath : BossBase
    {
        [Header("King Morvath")]
        [SerializeField] private float darkSlashDamage = 18f;
        [SerializeField] private float slashRange = 2.5f;
        [SerializeField] private float shadowOrbDamage = 15f;
        [SerializeField] private int orbCount = 3;
        [SerializeField] private float darkPillarDamage = 25f;
        [SerializeField] private float corruptionWaveDamage = 30f;
        [SerializeField] private float timeDistortionDuration = 3f;
        [SerializeField] private GameObject shadowOrbPrefab;
        [SerializeField] private GameObject darkPillarPrefab;
        [SerializeField] private GameObject corruptionWavePrefab;
        [SerializeField] private LayerMask playerLayer;

        protected override void Awake()
        {
            base.Awake();
            totalPhases = 3;
            phaseThresholds = new float[] { 0.65f, 0.3f };
        }

        protected override void ChooseAction()
        {
            float dist = DistanceToPlayer();
            float roll = Random.value;

            switch (CurrentPhase)
            {
                case 1:
                    if (dist <= slashRange) StartCoroutine(DarkSlashCombo());
                    else StartCoroutine(ShadowOrbBarrage());
                    break;
                case 2:
                    if (roll < 0.25f) StartCoroutine(DarkPillars());
                    else if (dist <= slashRange) StartCoroutine(DarkSlashCombo());
                    else StartCoroutine(ShadowOrbBarrage());
                    break;
                case 3:
                    if (roll < 0.2f) StartCoroutine(CorruptionWave());
                    else if (roll < 0.4f) StartCoroutine(TimeDistortion());
                    else if (roll < 0.6f) StartCoroutine(DarkPillars());
                    else if (dist <= slashRange) StartCoroutine(DarkSlashCombo());
                    else StartCoroutine(ShadowOrbBarrage());
                    break;
            }
        }

        private IEnumerator DarkSlashCombo()
        {
            isPerformingAction = true;
            int hits = CurrentPhase >= 3 ? 5 : 3;

            for (int i = 0; i < hits; i++)
            {
                if (animator != null) animator.SetTrigger("Slash");
                yield return new WaitForSeconds(0.15f);

                Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, slashRange, playerLayer);
                foreach (var t in targets)
                    DamageSystem.ApplyDamageToCollider(t, darkSlashDamage, gameObject);

                yield return new WaitForSeconds(0.2f);
            }

            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator ShadowOrbBarrage()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("CastOrb");
            yield return new WaitForSeconds(0.4f);

            int count = orbCount + (CurrentPhase - 1) * 2;
            if (shadowOrbPrefab != null)
            {
                for (int i = 0; i < count; i++)
                {
                    float angle = (360f / count) * i;
                    Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                    var orb = Instantiate(shadowOrbPrefab, transform.position, Quaternion.identity);
                    var orbRb = orb.GetComponent<Rigidbody2D>();
                    if (orbRb != null) orbRb.linearVelocity = dir * 6f;

                    var hitbox = orb.GetComponent<Hitbox>();
                    if (hitbox != null) hitbox.Damage = shadowOrbDamage;

                    Destroy(orb, 5f);
                }
            }

            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown;
            isPerformingAction = false;
        }

        private IEnumerator DarkPillars()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("DarkPillar");
            CameraSystem.CameraShake.Instance?.Shake(0.4f);

            int pillarCount = 3 + CurrentPhase;
            for (int i = 0; i < pillarCount; i++)
            {
                Vector3 pos = player != null
                    ? player.position + new Vector3(Random.Range(-3f, 3f), 0, 0)
                    : transform.position + new Vector3(Random.Range(-5f, 5f), 0, 0);

                if (darkPillarPrefab != null)
                {
                    var pillar = Instantiate(darkPillarPrefab, pos, Quaternion.identity);
                    Destroy(pillar, 2f);
                }

                yield return new WaitForSeconds(0.3f);

                Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 1.5f, playerLayer);
                foreach (var hit in hits)
                    DamageSystem.ApplyDamageToCollider(hit, darkPillarDamage, gameObject);
            }

            attackTimer = attackCooldown * 1.5f;
            isPerformingAction = false;
        }

        private IEnumerator CorruptionWave()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("CorruptionWave");
            CameraSystem.CameraShake.Instance?.Shake(0.7f);
            yield return new WaitForSeconds(0.8f);

            if (corruptionWavePrefab != null)
            {
                var waveR = Instantiate(corruptionWavePrefab, transform.position, Quaternion.identity);
                var waveL = Instantiate(corruptionWavePrefab, transform.position, Quaternion.Euler(0, 180, 0));
                var rbR = waveR.GetComponent<Rigidbody2D>();
                var rbL = waveL.GetComponent<Rigidbody2D>();
                if (rbR != null) rbR.linearVelocity = Vector2.right * 8f;
                if (rbL != null) rbL.linearVelocity = Vector2.left * 8f;
                Destroy(waveR, 5f);
                Destroy(waveL, 5f);
            }

            yield return new WaitForSeconds(0.5f);
            attackTimer = attackCooldown * 2f;
            isPerformingAction = false;
        }

        private IEnumerator TimeDistortion()
        {
            isPerformingAction = true;
            if (animator != null) animator.SetTrigger("TimeDistortion");
            CameraSystem.CameraShake.Instance?.Shake(0.5f);

            TimeScaleAuthority.PushScaledTime(0.5f);
            yield return new WaitForSecondsRealtime(timeDistortionDuration);
            TimeScaleAuthority.PopScaledTime();

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 5f, playerLayer);
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, darkSlashDamage * 2, gameObject);

            attackTimer = attackCooldown * 2f;
            isPerformingAction = false;
        }

        protected override IEnumerator PhaseTransition(int newPhase)
        {
            isPerformingAction = true;
            CurrentPhase = newPhase;
            rb.linearVelocity = Vector2.zero;

            CameraSystem.CameraShake.Instance?.Shake(1f);
            if (animator != null) animator.SetTrigger("PhaseChange");

            yield return new WaitForSeconds(3f);

            attackCooldown *= 0.75f;
            moveSpeed *= 1.2f;
            isPerformingAction = false;
        }

        protected override IEnumerator DeathSequence()
        {
            CameraSystem.CameraShake.Instance?.Shake(1f);
            yield return new WaitForSeconds(4f);
            Destroy(gameObject);
        }
    }
}
