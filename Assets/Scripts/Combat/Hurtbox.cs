using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 被弾判定ボックス。立ち/しゃがみで形状を切替。無敵フラグを持つ。
    /// 物理コライダーは使わず、コード上のAABBで重なりを判定する。
    /// </summary>
    public class Hurtbox : MonoBehaviour
    {
        [Header("立ち")]
        public Vector2 standingOffset = new Vector2(0f, 0.9f);
        public Vector2 standingHalf = new Vector2(0.45f, 1.0f);

        [Header("しゃがみ")]
        public Vector2 crouchOffset = new Vector2(0f, 0.5f);
        public Vector2 crouchHalf = new Vector2(0.45f, 0.55f);

        public bool Crouching { get; set; }
        public bool Invulnerable { get; set; }

        [HideInInspector] public Fighter owner;

        public Vector2 CurrentOffset => Crouching ? crouchOffset : standingOffset;
        public Vector2 CurrentHalf => Crouching ? crouchHalf : standingHalf;

        /// <summary>所属ファイターの基準位置（ルート）。</summary>
        Vector3 BasePos => owner != null ? owner.transform.position : transform.position;

        public Vector2 WorldCenter
        {
            get
            {
                var off = CurrentOffset;
                var p = BasePos;
                return new Vector2(p.x + off.x, p.y + off.y);
            }
        }

        public Vector2 WorldHalf => CurrentHalf;

        void OnDrawGizmos()
        {
            Gizmos.color = Invulnerable ? new Color(1f, 1f, 0f, 0.6f) : new Color(0f, 0.7f, 1f, 0.5f);
            var c = WorldCenter;
            var h = WorldHalf;
            Gizmos.DrawWireCube(new Vector3(c.x, c.y, 0f), new Vector3(h.x * 2f, h.y * 2f, 0.5f));
        }
    }
}
