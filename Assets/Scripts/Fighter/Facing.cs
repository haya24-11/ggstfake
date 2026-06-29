using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 相手のX座標と比較して向きを決める。+1=右向き(+X), -1=左向き。
    /// 攻撃/のけぞり中は反転を保留し、Idle/歩き中のみ実際に振り向く。
    /// Visual 子の Yaw を回して見た目を相手へ向ける。
    /// </summary>
    public class Facing : MonoBehaviour
    {
        public int FacingSign { get; private set; } = 1;

        [Tooltip("見た目を回す子。未設定なら 'Visual' を自動探索。")]
        public Transform visual;

        int _pendingSign;

        void Awake()
        {
            if (visual == null)
            {
                var t = transform.Find("Visual");
                if (t != null) visual = t;
            }
            _pendingSign = FacingSign;
            ApplyVisual();
        }

        /// <param name="opponentX">相手のワールドX。</param>
        /// <param name="canFlipNow">Idle/歩きなど、今振り向いてよいか。</param>
        public void UpdateFacing(float opponentX, bool canFlipNow)
        {
            float dx = opponentX - transform.position.x;
            if (Mathf.Abs(dx) > 0.01f)
                _pendingSign = dx >= 0f ? 1 : -1;

            if (canFlipNow && _pendingSign != FacingSign)
            {
                FacingSign = _pendingSign;
                ApplyVisual();
            }
        }

        void ApplyVisual()
        {
            if (visual == null) return;
            // カプセル等の前面を相手へ。+X向き=Yaw90, -X向き=Yaw-90。
            visual.localRotation = Quaternion.Euler(0f, FacingSign > 0 ? 90f : -90f, 0f);
        }
    }
}
