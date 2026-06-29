using System;
using UnityEngine;

namespace GgstFake
{
    /// <summary>ヒット時の効果データ。HitboxSpec が保持する。</summary>
    [Serializable]
    public class HitData
    {
        public int damage = 6;
        /// <summary>被弾側ののけぞりフレーム数。</summary>
        public int hitstun = 16;
        /// <summary>ノックバック（x=水平/相手方向へ押す, y=浮き）。</summary>
        public Vector2 knockback = new Vector2(3f, 1.5f);
        /// <summary>攻撃側のゲージ獲得量。</summary>
        public float tensionGainAttacker = 5f;
        /// <summary>ヒット時のヒットストップ（フレーム）。</summary>
        public int freezeFrames = 3;

        public HitData Clone()
        {
            return new HitData
            {
                damage = damage,
                hitstun = hitstun,
                knockback = knockback,
                tensionGainAttacker = tensionGainAttacker,
                freezeFrames = freezeFrames
            };
        }
    }
}
