using System.Collections;
using UnityEngine;
using ShatteredLight.Combat;
using ShatteredLight.Core;

namespace ShatteredLight.Enemies
{
    [RequireComponent(typeof(HealthSystem))]
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class BossBase : MonoBehaviour
    {
        [Header("Boss Info")]
        [SerializeField] protected string bossName = "Boss";
        [SerializeField] protected int totalPhases = 2;
        [SerializeField] protected float[] phaseThresholds = { 0.5f };

        [Header("Boss Stats")]
        [SerializeField] protected float moveSpeed = 4f;
        [SerializeField] protected float attackCooldown = 2f;

        [Header("References")]
        [SerializeField] protected Transform arenaCenter;
        [SerializeField] protected GameObject deathEffectPrefab;

        public int CurrentPhase { get; protected set; } = 1;
        public bool IsDefeated { get; protected set; }
        public string BossName => bossName;

        protected HealthSystem health;
        protected Rigidbody2D rb;
        protected Animator animator;
        protected Transform player;
        protected float attackTimer;
        protected bool isPerformingAction;
        protected bool isFacingRight = true;
        protected bool fightStarted;

        protected virtual void Awake()
        {
            health = GetComponent<HealthSystem>();
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponentInChildren<Animator>();

            health.OnDeath += OnDefeated;
            health.OnDamaged += OnBossDamaged;
            health.OnHealthChanged += CheckPhaseTransition;
        }

        protected virtual void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        protected virtual void Update()
        {
            if (IsDefeated || !fightStarted) return;

            attackTimer -= Time.deltaTime;
            FacePlayer();

            if (!isPerformingAction && attackTimer <= 0)
                ChooseAction();
        }

        public virtual void StartFight()
        {
            fightStarted = true;
            CurrentPhase = 1;
            GameManager.Instance?.ChangeState(GameState.BossFight);

            EventBus.Publish(new BossPhaseChangedEvent
            {
                BossName = bossName,
                Phase = CurrentPhase,
                HPPercent = health.HPPercent
            });
        }

        protected abstract void ChooseAction();

        protected abstract IEnumerator PhaseTransition(int newPhase);

        protected virtual void CheckPhaseTransition(float currentHP, float maxHP)
        {
            float percent = currentHP / maxHP;

            EventBus.Publish(new BossPhaseChangedEvent
            {
                BossName = bossName,
                Phase = CurrentPhase,
                HPPercent = percent
            });

            for (int i = 0; i < phaseThresholds.Length; i++)
            {
                if (percent <= phaseThresholds[i] && CurrentPhase <= i + 1)
                {
                    StartCoroutine(PhaseTransition(i + 2));
                    break;
                }
            }
        }

        protected virtual void OnBossDamaged(float amount)
        {
            CameraSystem.CameraShake.Instance?.Shake(0.15f);
        }

        protected virtual void OnDefeated()
        {
            IsDefeated = true;
            isPerformingAction = true;
            rb.linearVelocity = Vector2.zero;

            if (animator != null) animator.SetTrigger("Die");
            if (deathEffectPrefab != null)
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);

            EventBus.Publish(new BossDefeatedEvent { BossName = bossName, LevelIndex = GameManager.Instance?.CurrentLevelIndex ?? 0 });
            SaveSystem.Instance?.DefeatBoss(bossName);
            GameManager.Instance?.ChangeState(GameState.Playing);

            StartCoroutine(DeathSequence());
        }

        protected virtual IEnumerator DeathSequence()
        {
            yield return new WaitForSeconds(2f);
            Destroy(gameObject);
        }

        protected void FacePlayer()
        {
            if (player == null) return;
            bool shouldFaceRight = player.position.x > transform.position.x;
            if (shouldFaceRight != isFacingRight)
            {
                isFacingRight = shouldFaceRight;
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1 : -1);
                transform.localScale = scale;
            }
        }

        protected float DistanceToPlayer()
        {
            return player != null ? Vector2.Distance(transform.position, player.position) : float.MaxValue;
        }

        protected Vector2 DirectionToPlayer()
        {
            return player != null ? (player.position - transform.position).normalized : Vector2.zero;
        }

        protected virtual void OnDestroy()
        {
            if (health != null)
            {
                health.OnDeath -= OnDefeated;
                health.OnDamaged -= OnBossDamaged;
                health.OnHealthChanged -= CheckPhaseTransition;
            }
        }
    }
}
