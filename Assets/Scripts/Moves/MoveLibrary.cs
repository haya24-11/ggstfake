using System.Collections.Generic;
using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 既定の技リストをコードで生成する。フレーム値やダメージはここで一括調整できる。
    /// 後で本番アセット/SOへ移行する場合もこの定義が基準になる。
    /// </summary>
    public static class MoveLibrary
    {
        public static List<MoveDefinition> BuildDefault()
        {
            var list = new List<MoveDefinition>();

            // ---- 通常技: 5P（弱パンチ・速い） ----
            list.Add(new MoveDefinition
            {
                name = "5P",
                button = AttackButton.Punch,
                startup = 3, active = 3, recovery = 8,
                hitboxes = new[]
                {
                    new HitboxSpec
                    {
                        offset = new Vector2(0.75f, 0.95f),
                        halfExtents = new Vector2(0.5f, 0.3f),
                        activeStart = 3, activeEnd = 5,
                        hit = new HitData { damage = 6, hitstun = 14, knockback = new Vector2(2f, 0.5f), freezeFrames = 3, tensionGainAttacker = 4f }
                    }
                }
            });

            // ---- 通常技: 5H（強・遅いがリーチ/威力） ----
            list.Add(new MoveDefinition
            {
                name = "5H",
                button = AttackButton.Heavy,
                startup = 11, active = 4, recovery = 20,
                hitboxes = new[]
                {
                    new HitboxSpec
                    {
                        offset = new Vector2(1.05f, 0.95f),
                        halfExtents = new Vector2(0.75f, 0.45f),
                        activeStart = 11, activeEnd = 14,
                        hit = new HitData { damage = 13, hitstun = 20, knockback = new Vector2(4.5f, 1.5f), freezeFrames = 5, tensionGainAttacker = 6f }
                    }
                }
            });

            // ---- 必殺技: 236P（前進する突進斬り） ----
            list.Add(new MoveDefinition
            {
                name = "236P スティンガー",
                button = AttackButton.Punch,
                motion = new MotionPattern(new[] { 2, 6 }, window: 18),
                startup = 12, active = 6, recovery = 22,
                tensionGainOnUse = 6f,
                hitboxes = new[]
                {
                    new HitboxSpec
                    {
                        offset = new Vector2(1.5f, 0.95f),
                        halfExtents = new Vector2(1.0f, 0.4f),
                        activeStart = 12, activeEnd = 17,
                        hit = new HitData { damage = 15, hitstun = 22, knockback = new Vector2(6f, 2f), freezeFrames = 6, tensionGainAttacker = 0f }
                    }
                }
            });

            // ---- 覚醒必殺技: 236236H（ゲージ50消費・演出付き大技） ----
            list.Add(new MoveDefinition
            {
                name = "236236H 覚醒ブレイク",
                button = AttackButton.Heavy,
                motion = new MotionPattern(new[] { 2, 6, 2, 6 }, window: 32),
                isOverdrive = true,
                tensionCost = 50f,
                superFreezeFrames = 40,
                invulnStart = 0, invulnEnd = 12,
                startup = 14, active = 8, recovery = 32,
                hitboxes = new[]
                {
                    new HitboxSpec
                    {
                        offset = new Vector2(1.6f, 1.0f),
                        halfExtents = new Vector2(1.5f, 0.95f),
                        activeStart = 14, activeEnd = 21,
                        hit = new HitData { damage = 35, hitstun = 32, knockback = new Vector2(9f, 4f), freezeFrames = 12, tensionGainAttacker = 0f }
                    }
                }
            });

            // ---- 覚醒必殺技2: 632146H（対空/逆択用） ----
            list.Add(new MoveDefinition
            {
                name = "632146H 昇天覚醒",
                button = AttackButton.Slash,
                motion = new MotionPattern(new[] { 6, 2, 4, 6 }, window: 34),
                isOverdrive = true,
                tensionCost = 50f,
                superFreezeFrames = 40,
                invulnStart = 0, invulnEnd = 14,
                startup = 10, active = 6, recovery = 34,
                hitboxes = new[]
                {
                    new HitboxSpec
                    {
                        offset = new Vector2(1.0f, 1.3f),
                        halfExtents = new Vector2(1.1f, 1.4f),
                        activeStart = 10, activeEnd = 15,
                        hit = new HitData { damage = 32, hitstun = 34, knockback = new Vector2(5f, 8f), freezeFrames = 12, tensionGainAttacker = 0f }
                    }
                }
            });

            return list;
        }
    }
}
