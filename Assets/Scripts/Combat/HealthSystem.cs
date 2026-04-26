using System;
using UnityEngine;

namespace ShatteredLight.Combat
{
    public class HealthSystem : MonoBehaviour
    {
        [SerializeField] private float maxHP = 100f;
        [SerializeField] private float invincibilityDuration = 0.5f;
        [SerializeField] private bool flashOnHit = true;

        public float MaxHP => maxHP;
        public float CurrentHP { get; private set; }
        public bool IsAlive => CurrentHP > 0;
        public float HPPercent => maxHP > 0 ? CurrentHP / maxHP : 0;
        public bool IsInvincible { get; private set; }

        public event Action<float, float> OnHealthChanged;
        public event Action<float> OnDamaged;
        public event Action<float> OnHealed;
        public event Action OnDeath;

        private float _invincibilityTimer;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            CurrentHP = maxHP;
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (_invincibilityTimer > 0)
            {
                _invincibilityTimer -= Time.deltaTime;
                if (_invincibilityTimer <= 0)
                    IsInvincible = false;

                if (flashOnHit && _spriteRenderer != null)
                {
                    bool visible = Mathf.PingPong(Time.time * 15f, 1f) > 0.5f;
                    _spriteRenderer.enabled = visible;
                }
            }
            else if (_spriteRenderer != null && !_spriteRenderer.enabled)
            {
                _spriteRenderer.enabled = true;
            }
        }

        public void TakeDamage(float amount, GameObject attacker = null)
        {
            if (!IsAlive || IsInvincible || amount <= 0) return;

            CurrentHP = Mathf.Max(0, CurrentHP - amount);
            OnDamaged?.Invoke(amount);
            OnHealthChanged?.Invoke(CurrentHP, maxHP);

            if (invincibilityDuration > 0)
            {
                IsInvincible = true;
                _invincibilityTimer = invincibilityDuration;
            }

            if (CurrentHP <= 0)
                OnDeath?.Invoke();
        }

        public void Heal(float amount)
        {
            if (!IsAlive) return;
            float prev = CurrentHP;
            CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
            if (CurrentHP > prev)
            {
                OnHealed?.Invoke(CurrentHP - prev);
                OnHealthChanged?.Invoke(CurrentHP, maxHP);
            }
        }

        public void SetMaxHP(float newMax, bool healToFull = false)
        {
            maxHP = newMax;
            if (healToFull) CurrentHP = maxHP;
            else CurrentHP = Mathf.Min(CurrentHP, maxHP);
            OnHealthChanged?.Invoke(CurrentHP, maxHP);
        }

        public void ResetHP()
        {
            CurrentHP = maxHP;
            IsInvincible = false;
            _invincibilityTimer = 0;
            if (_spriteRenderer != null) _spriteRenderer.enabled = true;
            OnHealthChanged?.Invoke(CurrentHP, maxHP);
        }
    }
}
