using System.Collections.Generic;
using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 現在発動中の技のアクティブな当たり判定を毎フレーム評価し、
    /// 相手の Hurtbox とAABBで重なれば ReceiveHit を呼ぶ。
    /// 1回の技で同じ相手に多重ヒットしないよう alreadyHit で管理。
    /// </summary>
    public class HitboxController : MonoBehaviour
    {
        Fighter _owner;

        // Gizmo描画用に「今アクティブな箱」を保持。
        struct ActiveBox { public Vector2 center; public Vector2 half; }
        readonly List<ActiveBox> _activeForGizmo = new List<ActiveBox>();

        public void Init(Fighter owner) => _owner = owner;

        /// <summary>move の moveFrame におけるアクティブ判定を評価。</summary>
        public void Evaluate(MoveDefinition move, int moveFrame, HashSet<Fighter> alreadyHit)
        {
            _activeForGizmo.Clear();
            if (move == null || move.hitboxes == null) return;

            var opponent = _owner != null ? _owner.opponent : null;
            int facing = _owner != null ? _owner.facing.FacingSign : 1;
            Vector3 basePos = _owner != null ? _owner.transform.position : transform.position;

            foreach (var spec in move.hitboxes)
            {
                if (moveFrame < spec.activeStart || moveFrame > spec.activeEnd) continue;

                Vector2 center = new Vector2(basePos.x + spec.offset.x * facing, basePos.y + spec.offset.y);
                _activeForGizmo.Add(new ActiveBox { center = center, half = spec.halfExtents });

                if (opponent == null) continue;
                var hurt = opponent.hurtbox;
                if (hurt == null || hurt.Invulnerable) continue;
                if (alreadyHit.Contains(opponent)) continue;

                if (HitDetection.BoxesOverlap(center, spec.halfExtents, hurt.WorldCenter, hurt.WorldHalf))
                {
                    alreadyHit.Add(opponent);
                    opponent.ReceiveHit(spec.hit, _owner);
                }
            }
        }

        public void ClearGizmos() => _activeForGizmo.Clear();

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.6f);
            foreach (var b in _activeForGizmo)
                Gizmos.DrawWireCube(new Vector3(b.center.x, b.center.y, 0f), new Vector3(b.half.x * 2f, b.half.y * 2f, 0.5f));
        }
    }
}
