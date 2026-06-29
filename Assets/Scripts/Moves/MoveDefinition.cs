using System;
using UnityEngine;

namespace GgstFake
{
    public enum AttackButton { Punch, Kick, Slash, Heavy }

    /// <summary>1つの当たり判定（攻撃）の仕様。フレームはmove開始からの絶対値。</summary>
    [Serializable]
    public class HitboxSpec
    {
        [Tooltip("ローカルオフセット。x=前方(向きでミラー), y=高さ。")]
        public Vector2 offset = new Vector2(0.8f, 0.9f);
        public Vector2 halfExtents = new Vector2(0.5f, 0.35f);
        public int activeStart = 3;
        public int activeEnd = 5;
        public HitData hit = new HitData();
    }

    /// <summary>
    /// 技定義（通常/必殺/覚醒を1クラスで表現）。ScriptableObjectではなく
    /// MoveLibrary でコード生成する（エディタでの資産作成を不要にするため）。
    /// </summary>
    [Serializable]
    public class MoveDefinition
    {
        public string name = "move";
        public AttackButton button = AttackButton.Punch;

        /// <summary>コマンド。空なら通常技（方向不要）。</summary>
        public MotionPattern motion = new MotionPattern();

        [Header("フレーム")]
        public int startup = 4;
        public int active = 3;
        public int recovery = 8;

        public HitboxSpec[] hitboxes = new HitboxSpec[0];

        [Header("覚醒(オーバードライブ)")]
        public bool isOverdrive = false;
        public float tensionCost = 0f;
        public int superFreezeFrames = 40;
        public int invulnStart = 0;
        public int invulnEnd = -1;          // <start なら無敵なし
        public float tensionGainOnUse = 0f; // 通常/必殺の発生時ゲージ

        public bool requiresGrounded = true;

        public int TotalFrames => startup + active + recovery;

        /// <summary>コマンドの長さ（優先度付けに使用）。</summary>
        public int MotionLength => motion != null && !motion.IsEmpty ? motion.sequence.Length : 0;
    }
}
