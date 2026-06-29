using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 入力ベクトルを格闘ゲームのテンキー表記(1..9)へ変換するユーティリティ。
    ///   7 8 9   (上)
    ///   4 5 6   (中, 5=ニュートラル)
    ///   1 2 3   (下)
    /// 結果は常に「向き相対」: 6 = 相手方向(前), 4 = 後ろ。
    /// </summary>
    public static class NumpadDirection
    {
        /// <param name="raw">生の入力ベクトル（x,y は概ね -1..1）。</param>
        /// <param name="facingSign">+1=右向き, -1=左向き。左向き時は左右を反転して前=6にする。</param>
        public static int FromVector(Vector2 raw, int facingSign, float deadzone = 0.4f)
        {
            int h = 0;
            if (raw.x > deadzone) h = 1;
            else if (raw.x < -deadzone) h = -1;

            int v = 0;
            if (raw.y > deadzone) v = 1;
            else if (raw.y < -deadzone) v = -1;

            // 向き相対化: 左向きなら水平を反転（前方が常に+1=6側になる）。
            h *= (facingSign < 0) ? -1 : 1;

            if (v == 1) return h == -1 ? 7 : (h == 0 ? 8 : 9);
            if (v == 0) return h == -1 ? 4 : (h == 0 ? 5 : 6);
            return h == -1 ? 1 : (h == 0 ? 2 : 3);
        }

        public static bool IsDown(int numpad) => numpad == 1 || numpad == 2 || numpad == 3;
        public static bool IsUp(int numpad) => numpad == 7 || numpad == 8 || numpad == 9;
        public static bool IsForward(int numpad) => numpad == 6 || numpad == 9 || numpad == 3;
        public static bool IsBackward(int numpad) => numpad == 4 || numpad == 7 || numpad == 1;
    }
}
