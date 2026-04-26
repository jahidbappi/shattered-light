using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using ShatteredLight.Combat;
using ShatteredLight.Core;

namespace ShatteredLight.Player
{
    public class PlayerAbilities : MonoBehaviour
    {
        [Header("Light Dash")]
        [SerializeField] private float dashSpeed = 20f;
        [SerializeField] private float dashDuration = 0.15f;
        [SerializeField] private float dashCooldown = 1f;
        [SerializeField] private float dashManaCost = 8f;

        [Header("Time Echo Strike")]
        [SerializeField] private float echoManaCost = 15f;
        [SerializeField] private float echoDamage = 25f;
        [SerializeField] private GameObject echoEffectPrefab;

        [Header("Shatter Burst")]
        [SerializeField] private float burstManaCost = 25f;
        [SerializeField] private float burstDamage = 40f;
        [SerializeField] private float burstRadius = 3f;
        [SerializeField] private LayerMask enemyLayers;
        [SerializeField] private GameObject burstEffectPrefab;

        private PlayerController _controller;
        private PlayerStats _stats;
        private PlayerAnimator _animator;

        private float _dashTimer;
        private bool _isDashing;

        public bool HasLightDash { get; set; }
        public bool HasTimeEchoStrike { get; set; }
        public bool HasShatterBurst { get; set; }

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _stats = GetComponent<PlayerStats>();
            _animator = GetComponentInChildren<PlayerAnimator>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            _dashTimer -= Time.deltaTime;

            if (HasLightDash && _dashTimer <= 0 && WasLightDashPressed())
                TryLightDash();

            if (HasTimeEchoStrike && WasTimeEchoPressed())
                TryTimeEchoStrike();

            if (HasShatterBurst && WasShatterBurstPressed())
                TryShatterBurst();
        }

        private static bool WasLightDashPressed()
        {
            if (Keyboard.current != null && Keyboard.current.leftShiftKey.wasPressedThisFrame) return true;
            if (Gamepad.current != null && Gamepad.current.leftShoulder.wasPressedThisFrame) return true;
            return false;
        }

        private static bool WasTimeEchoPressed()
        {
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) return true;
            if (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame) return true;
            return false;
        }

        private static bool WasShatterBurstPressed()
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) return true;
            if (Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame) return true;
            return false;
        }

        private void TryLightDash()
        {
            if (!_stats.UseMana(dashManaCost)) return;
            _dashTimer = dashCooldown;
            StartCoroutine(DashRoutine());
        }

        private IEnumerator DashRoutine()
        {
            _isDashing = true;
            _controller.CanMove = false;

            float dir = _controller.IsFacingRight ? 1f : -1f;
            _controller.Rb.gravityScale = 0;
            _controller.Rb.linearVelocity = new Vector2(dir * dashSpeed, 0);

            _animator?.PlayDash();

            yield return new WaitForSeconds(dashDuration);

            _controller.Rb.gravityScale = 3f;
            _controller.Rb.linearVelocity = Vector2.zero;
            _controller.CanMove = true;
            _isDashing = false;
        }

        private void TryTimeEchoStrike()
        {
            if (!_stats.UseMana(echoManaCost)) return;

            if (echoEffectPrefab != null)
            {
                float dir = _controller.IsFacingRight ? 1f : -1f;
                Vector3 spawnPos = transform.position + Vector3.right * dir * 2f;
                var echo = Instantiate(echoEffectPrefab, spawnPos, Quaternion.identity);
                Destroy(echo, 1f);
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(
                transform.position + Vector3.right * (_controller.IsFacingRight ? 2f : -2f),
                1.5f, enemyLayers);

            float echoDmg = echoDamage + _stats.AttackPower * 0.4f;
            foreach (var hit in hits)
                DamageSystem.ApplyDamageToCollider(hit, echoDmg, gameObject);

            CameraSystem.CameraShake.Instance?.Shake(0.3f);
        }

        private void TryShatterBurst()
        {
            if (!_stats.UseMana(burstManaCost)) return;

            if (burstEffectPrefab != null)
            {
                var burst = Instantiate(burstEffectPrefab, transform.position, Quaternion.identity);
                Destroy(burst, 1.5f);
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, burstRadius, enemyLayers);

            float burstDmg = burstDamage + _stats.AttackPower * 0.5f;
            foreach (var hit in hits)
            {
                DamageSystem.ApplyDamageToCollider(hit, burstDmg, gameObject);
                Vector2 force = (hit.transform.position - transform.position).normalized * 10f;
                DamageSystem.ApplyKnockbackToCollider(hit, force);
            }

            CameraSystem.CameraShake.Instance?.Shake(0.6f);
        }
    }
}
