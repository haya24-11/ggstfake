using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 60Hz固定の全体時計。グローバルフレームカウンタと、覚醒技などの
    /// ヒットストップ（一時停止）を提供する。
    /// シーンに1つだけ置く（MatchManager がTickをFixedUpdateで駆動）。
    /// </summary>
    public class GameClock : MonoBehaviour
    {
        public static GameClock Instance { get; private set; }

        /// <summary>常に増加するグローバル固定フレーム番号（入力バッファ用）。</summary>
        public long Frame { get; private set; }

        int _freezeRemaining;

        /// <summary>ヒットストップ中か。trueの間ファイターのシムは停止する。</summary>
        public bool IsFrozen => _freezeRemaining > 0;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // フレーム単位ロジックを決定論的にするため60Hz固定。
            Time.fixedDeltaTime = 1f / 60f;
            Application.targetFrameRate = 60;
        }

        /// <summary>frames フレームの間、世界を凍結する（既存の凍結より長い場合のみ延長）。</summary>
        public void Freeze(int frames)
        {
            if (frames > _freezeRemaining) _freezeRemaining = frames;
        }

        /// <summary>MatchManager.FixedUpdate の先頭で1回だけ呼ぶ。</summary>
        public void Tick()
        {
            Frame++;
            if (_freezeRemaining > 0) _freezeRemaining--;
        }
    }
}
