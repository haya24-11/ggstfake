using System;
using UnityEngine;

namespace GgstFake
{
    public class Health : MonoBehaviour
    {
        public int maxHealth = 100;
        public int Current { get; private set; }

        /// <summary>(current, max)</summary>
        public event Action<int, int> OnChanged;
        public event Action OnKO;

        void Awake() => Current = maxHealth;

        public bool IsKO => Current <= 0;

        public void ApplyDamage(int dmg)
        {
            if (IsKO) return;
            Current = Mathf.Max(0, Current - Mathf.Max(0, dmg));
            OnChanged?.Invoke(Current, maxHealth);
            if (Current == 0) OnKO?.Invoke();
        }

        public void ResetHealth()
        {
            Current = maxHealth;
            OnChanged?.Invoke(Current, maxHealth);
        }

        public float Normalized => maxHealth > 0 ? (float)Current / maxHealth : 0f;
    }
}
