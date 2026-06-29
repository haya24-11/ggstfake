using System;
using UnityEngine;

namespace GgstFake
{
    /// <summary>覚醒ゲージ（テンション）。0..max。覚醒必殺技で消費する。</summary>
    public class TensionGauge : MonoBehaviour
    {
        public float max = 100f;
        public float Current { get; private set; }

        /// <summary>(current, max)</summary>
        public event Action<float, float> OnChanged;

        void Awake() => Current = 0f;

        public bool CanSpend(float cost) => Current >= cost;

        public void Add(float amount)
        {
            if (amount == 0f) return;
            Current = Mathf.Clamp(Current + amount, 0f, max);
            OnChanged?.Invoke(Current, max);
        }

        public bool Spend(float cost)
        {
            if (!CanSpend(cost)) return false;
            Current -= cost;
            OnChanged?.Invoke(Current, max);
            return true;
        }

        public void Fill()
        {
            Current = max;
            OnChanged?.Invoke(Current, max);
        }

        public void ResetGauge()
        {
            Current = 0f;
            OnChanged?.Invoke(Current, max);
        }

        public float Normalized => max > 0 ? Current / max : 0f;
    }
}
