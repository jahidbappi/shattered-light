using UnityEngine;
using UnityEngine.InputSystem;
using ShatteredLight.Combat;
using ShatteredLight.Core;

namespace ShatteredLight.Player
{
    public class PlayerCombat : MonoBehaviour
    {
        [Header("Light Combo")]
        [SerializeField] private int maxComboHits = 3;
        [SerializeField] private float[] comboDamage = { 10f, 12f, 18f };
        [SerializeField] private float comboResetTime = 0.8f;
        [SerializeField] private float attackCooldown = 0.3f;

        [Header("Heavy Attack")]
        [SerializeField] private float heavyDamage = 30f;
        [SerializeField] private float heavyChargeTime = 0.5f;
        [SerializeField] private float heavyManaCost = 10f;

        [Header("Aerial Attack")]
        [SerializeField] private float aerialDamage = 15f;
        [SerializeField] private float aerialDownForce = 8f;

        [Header("Hitbox")]
        [SerializeField] private Transform attackPoint;
        [SerializeField] private float attackRange = 1.2f;
        [SerializeField] private LayerMask enemyLayers;

        [Header("References")]
        [SerializeField] private PlayerAnimator playerAnimator;

        private PlayerController _controller;
        private PlayerStats _stats;
        private int _comboIndex;
        private float _comboTimer;
        private float _attackTimer;
        private bool _isAttacking;

        private InputAction _attackAction;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _stats = GetComponent<PlayerStats>();

            // Keep combat functional in blank/new scenes without manual layer setup.
            if (enemyLayers.value == 0)
                enemyLayers = Physics2D.DefaultRaycastLayers;
        }

        private void Start()
        {
            var playerInput = GetComponent<PlayerInput>();
            if (playerInput != null && playerInput.actions != null)
                _attackAction = playerInput.actions["Attack"];

            if (attackPoint == null)
            {
                var ap = new GameObject("AttackPoint");
                ap.transform.SetParent(transform);
                ap.transform.localPosition = new Vector3(0.8f, 0, 0);
                attackPoint = ap.transform;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

            _attackTimer -= Time.deltaTime;
            _comboTimer -= Time.deltaTime;

            if (_comboTimer <= 0)
                _comboIndex = 0;

            if (_attackAction != null && _attackAction.WasPressedThisFrame() && _attackTimer <= 0)
            {
                if (!_controller.IsGrounded)
                    PerformAerialAttack();
                else
                    PerformComboAttack();
            }
        }

        private void PerformComboAttack()
        {
            _isAttacking = true;
            _attackTimer = attackCooldown;
            _comboTimer = comboResetTime;

            float damage = _comboIndex < comboDamage.Length ? comboDamage[_comboIndex] : comboDamage[0];
            damage += _stats.AttackPower * 0.3f;

            if (playerAnimator != null)
                playerAnimator.PlayAttack(_comboIndex);

            PerformHit(damage);

            _comboIndex = (_comboIndex + 1) % maxComboHits;
            _isAttacking = false;
        }

        private void PerformAerialAttack()
        {
            _isAttacking = true;
            _attackTimer = attackCooldown;

            float damage = aerialDamage + _stats.AttackPower * 0.3f;

            if (playerAnimator != null)
                playerAnimator.PlayAttack(0);

            PerformHit(damage);

            if (_controller.Rb != null)
                _controller.Rb.linearVelocity = new Vector2(_controller.Rb.linearVelocity.x, -aerialDownForce);

            _isAttacking = false;
        }

        private void PerformHit(float damage)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

            foreach (var hit in hits)
            {
                if (!DamageSystem.ApplyDamageToCollider(hit, damage, gameObject))
                    continue;

                Vector2 force = DamageSystem.CalculateKnockback(transform.position, hit.transform.position, 5f);
                DamageSystem.ApplyKnockbackToCollider(hit, force);
                CameraSystem.CameraShake.Instance?.Shake(0.2f);
            }
        }

        public bool PerformHeavyAttack()
        {
            if (!_stats.UseMana(heavyManaCost)) return false;

            _attackTimer = attackCooldown * 2;
            float damage = heavyDamage + _stats.AttackPower * 0.5f;
            PerformHit(damage);
            CameraSystem.CameraShake.Instance?.Shake(0.4f);
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            if (attackPoint == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}
