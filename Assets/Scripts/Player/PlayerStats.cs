using UnityEngine;
using ShatteredLight.Core;

namespace ShatteredLight.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private float maxHP = 100f;
        [SerializeField] private float hpRegenRate = 0f;

        [Header("Mana")]
        [SerializeField] private float maxMana = 50f;
        [SerializeField] private float manaRegenRate = 2f;

        [Header("Combat")]
        [SerializeField] private float baseAttackPower = 10f;
        [SerializeField] private float baseDefense = 5f;

        public float MaxHP => maxHP;
        public float CurrentHP { get; private set; }
        public float MaxMana => maxMana;
        public float CurrentMana { get; private set; }
        public float AttackPower => baseAttackPower + _bonusAttack;
        public float Defense => baseDefense + _bonusDefense;
        public bool IsAlive => CurrentHP > 0;
        public float HPPercent => CurrentHP / maxHP;
        public float ManaPercent => CurrentMana / maxMana;

        private float _bonusAttack;
        private float _bonusDefense;
        private float _bonusMaxHP;
        private float _bonusMaxMana;

        private void Start()
        {
            CurrentHP = maxHP;
            CurrentMana = maxMana;
        }

        private void Update()
        {
            if (!IsAlive) return;

            if (manaRegenRate > 0 && CurrentMana < maxMana + _bonusMaxMana)
            {
                CurrentMana = Mathf.Min(CurrentMana + manaRegenRate * Time.deltaTime, maxMana + _bonusMaxMana);
                EventBus.Publish(new PlayerManaChangedEvent { CurrentMana = CurrentMana, MaxMana = maxMana + _bonusMaxMana });
            }

            if (hpRegenRate > 0 && CurrentHP < maxHP + _bonusMaxHP)
            {
                CurrentHP = Mathf.Min(CurrentHP + hpRegenRate * Time.deltaTime, maxHP + _bonusMaxHP);
                EventBus.Publish(new PlayerHealthChangedEvent { CurrentHP = CurrentHP, MaxHP = maxHP + _bonusMaxHP });
            }
        }

        public void TakeDamage(float amount)
        {
            if (!IsAlive) return;

            float effectiveDamage = Mathf.Max(1, amount - Defense);
            CurrentHP = Mathf.Max(0, CurrentHP - effectiveDamage);
            EventBus.Publish(new PlayerHealthChangedEvent { CurrentHP = CurrentHP, MaxHP = maxHP + _bonusMaxHP });

            if (CurrentHP <= 0)
                Die();
        }

        public void Heal(float amount)
        {
            if (!IsAlive) return;
            CurrentHP = Mathf.Min(CurrentHP + amount, maxHP + _bonusMaxHP);
            EventBus.Publish(new PlayerHealthChangedEvent { CurrentHP = CurrentHP, MaxHP = maxHP + _bonusMaxHP });
        }

        public bool UseMana(float amount)
        {
            if (CurrentMana < amount) return false;
            CurrentMana -= amount;
            EventBus.Publish(new PlayerManaChangedEvent { CurrentMana = CurrentMana, MaxMana = maxMana + _bonusMaxMana });
            return true;
        }

        public void RestoreMana(float amount)
        {
            CurrentMana = Mathf.Min(CurrentMana + amount, maxMana + _bonusMaxMana);
            EventBus.Publish(new PlayerManaChangedEvent { CurrentMana = CurrentMana, MaxMana = maxMana + _bonusMaxMana });
        }

        public void FullRestore()
        {
            CurrentHP = maxHP + _bonusMaxHP;
            CurrentMana = maxMana + _bonusMaxMana;
            EventBus.Publish(new PlayerHealthChangedEvent { CurrentHP = CurrentHP, MaxHP = maxHP + _bonusMaxHP });
            EventBus.Publish(new PlayerManaChangedEvent { CurrentMana = CurrentMana, MaxMana = maxMana + _bonusMaxMana });
        }

        public void AddBonusStats(float bonusHP = 0, float bonusMana = 0, float bonusAttack = 0, float bonusDefense = 0)
        {
            _bonusMaxHP += bonusHP;
            _bonusMaxMana += bonusMana;
            _bonusAttack += bonusAttack;
            _bonusDefense += bonusDefense;
            CurrentHP += bonusHP;
            CurrentMana += bonusMana;
        }

        private void Die()
        {
            EventBus.Publish(new PlayerDiedEvent());
        }

        public void Respawn(Vector3 position)
        {
            transform.position = position;
            FullRestore();
            EventBus.Publish(new PlayerRespawnedEvent());
        }
    }
}
