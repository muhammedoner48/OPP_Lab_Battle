using System;
using UnityEngine;

namespace OopLab
{
    /// <summary>Owns health invariants and publishes changes without depending on presentation.</summary>
    public abstract class LabCharacter : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0;
        public event Action<int, int> HealthChanged;
        public event Action<int> Damaged;
        public event Action Died;

        protected virtual void Awake() { CurrentHealth = maxHealth; }

        public void ResetHealth(int health)
        {
            maxHealth = Mathf.Max(1, health); CurrentHealth = maxHealth;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public int RestoreHealth(int amount)
        {
            if (!IsAlive || amount <= 0) return 0;
            int restored = Mathf.Min(maxHealth - CurrentHealth, amount);
            CurrentHealth += restored;
            if (restored > 0) HealthChanged?.Invoke(CurrentHealth, maxHealth);
            return restored;
        }

        public virtual void TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            int actual = Mathf.Min(CurrentHealth, amount);
            CurrentHealth -= actual;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            Damaged?.Invoke(actual);
            if (!IsAlive) Die();
        }

        protected virtual void Die() { Died?.Invoke(); }
        protected virtual void OnValidate() { maxHealth = Mathf.Max(1, maxHealth); }
    }
}
