using UnityEngine;

namespace GgstFake
{
    /// <summary>軸平行ボックス(AABB)同士の重なり判定ヘルパ。</summary>
    public static class HitDetection
    {
        public static bool BoxesOverlap(Vector2 centerA, Vector2 halfA, Vector2 centerB, Vector2 halfB)
        {
            return Mathf.Abs(centerA.x - centerB.x) <= (halfA.x + halfB.x)
                && Mathf.Abs(centerA.y - centerB.y) <= (halfA.y + halfB.y);
        }
    }
}
