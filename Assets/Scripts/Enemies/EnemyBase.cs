using UnityEngine;
using ShatteredLight.Combat;
using ShatteredLight.Core;

namespace ShatteredLight.Enemies
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Detect,
        Chase,
        Attack,
        Stagger,
        Death
    }

    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(HealthSystem))]
    [RequireComponent(typeof(KnockbackHandler))]
    public abstract class EnemyBase : MonoBehaviour
    {
        [Header("Enemy Settings")]
        [SerializeField] protected float moveSpeed = 3f;
        [SerializeField] protected float chaseSpeed = 5f;
        [SerializeField] protected float attackDamage = 10f;
        [SerializeField] protected float attackRange = 1.5f;
        [SerializeField] protected float attackCooldown = 1.5f;
        [SerializeField] protected float detectionRange = 8f;
        [SerializeField] protected int xpReward = 10;

        [Header("Patrol")]
        [SerializeField] protected Transform[] patrolPoints;
        [SerializeField] protected float patrolWaitTime = 1f;

        [Header("Ground Check")]
        [SerializeField] protected Transform groundCheck;
        [SerializeField] protected LayerMask groundLayer;

        public EnemyState CurrentState { get; protected set; } = EnemyState.Idle;
        public bool IsFacingRight { get; protected set; } = true;

        protected Rigidbody2D rb;
        protected HealthSystem health;
        protected KnockbackHandler knockback;
        protected Animator animator;
        protected Transform player;
        protected SpriteRenderer spriteRenderer;

        protected int currentPatrolIndex;
        protected float attackTimer;
        protected float staggerTimer;
        protected float patrolWaitTimer;
        protected bool isDead;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            health = GetComponent<HealthSystem>();
            knockback = GetComponent<KnockbackHandler>();
            animator = GetComponentInChildren<Animator>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            health.OnDeath += OnDeath;
            health.OnDamaged += OnDamaged;
        }

        protected virtual void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        protected virtual void Update()
        {
            if (isDead) return;

            attackTimer -= Time.deltaTime;
            staggerTimer -= Time.deltaTime;

            if (knockback.IsKnockedBack) return;

            switch (CurrentState)
            {
                case EnemyState.Idle: UpdateIdle(); break;
                case EnemyState.Patrol: UpdatePatrol(); break;
                case EnemyState.Detect: UpdateDetect(); break;
                case EnemyState.Chase: UpdateChase(); break;
                case EnemyState.Attack: UpdateAttack(); break;
                case EnemyState.Stagger: UpdateStagger(); break;
            }

            UpdateAnimator();
        }

        protected virtual void UpdateIdle()
        {
            if (PlayerInRange(detectionRange))
                ChangeState(EnemyState.Chase);
            else if (patrolPoints != null && patrolPoints.Length > 0)
                ChangeState(EnemyState.Patrol);
        }

        protected virtual void UpdatePatrol()
        {
            if (PlayerInRange(detectionRange))
            {
                ChangeState(EnemyState.Chase);
                return;
            }

            if (patrolPoints == null || patrolPoints.Length == 0) return;

            Transform target = patrolPoints[currentPatrolIndex];
            float dist = Vector2.Distance(transform.position, target.position);

            if (dist < 0.3f)
            {
                patrolWaitTimer -= Time.deltaTime;
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

                if (patrolWaitTimer <= 0)
                {
                    currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                    patrolWaitTimer = patrolWaitTime;
                }
            }
            else
            {
                float dir = Mathf.Sign(target.position.x - transform.position.x);
                rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
                FaceDirection(dir);
            }
        }

        protected virtual void UpdateDetect()
        {
            ChangeState(EnemyState.Chase);
        }

        protected virtual void UpdateChase()
        {
            if (player == null) { ChangeState(EnemyState.Idle); return; }

            float dist = Vector2.Distance(transform.position, player.position);

            if (dist > detectionRange * 1.5f)
            {
                ChangeState(EnemyState.Idle);
                return;
            }

            if (dist <= attackRange && attackTimer <= 0)
            {
                ChangeState(EnemyState.Attack);
                return;
            }

            float dir = Mathf.Sign(player.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(dir * chaseSpeed, rb.linearVelocity.y);
            FaceDirection(dir);
        }

        protected virtual void UpdateAttack()
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            PerformAttack();
            attackTimer = attackCooldown;
            ChangeState(EnemyState.Chase);
        }

        protected virtual void UpdateStagger()
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (staggerTimer <= 0)
                ChangeState(EnemyState.Chase);
        }

        protected abstract void PerformAttack();

        protected virtual void ChangeState(EnemyState newState)
        {
            CurrentState = newState;
        }

        protected virtual void OnDamaged(float amount)
        {
            if (isDead) return;
            staggerTimer = 0.3f;
            ChangeState(EnemyState.Stagger);

            if (player == null)
            {
                var playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null) player = playerObj.transform;
            }
        }

        protected virtual void OnDeath()
        {
            isDead = true;
            CurrentState = EnemyState.Death;
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;

            if (animator != null) animator.SetTrigger("Die");

            EventBus.Publish(new EnemyDiedEvent { Enemy = gameObject, XP = xpReward });

            GetComponent<Collider2D>().enabled = false;
            Destroy(gameObject, 2f);
        }

        protected bool PlayerInRange(float range)
        {
            if (player == null) return false;
            return Vector2.Distance(transform.position, player.position) <= range;
        }

        protected void FaceDirection(float dir)
        {
            if ((dir > 0 && !IsFacingRight) || (dir < 0 && IsFacingRight))
            {
                IsFacingRight = !IsFacingRight;
                Vector3 scale = transform.localScale;
                scale.x *= -1;
                transform.localScale = scale;
            }
        }

        protected virtual void UpdateAnimator()
        {
            if (animator == null) return;
            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            animator.SetBool("IsChasing", CurrentState == EnemyState.Chase);
        }

        protected virtual void OnDestroy()
        {
            if (health != null)
            {
                health.OnDeath -= OnDeath;
                health.OnDamaged -= OnDamaged;
            }
        }

        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
