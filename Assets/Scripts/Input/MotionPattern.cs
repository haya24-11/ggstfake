using System;

namespace GgstFake
{
    /// <summary>
    /// コマンド入力モーションの定義（テンキー表記の並び）。
    /// 例) 波動=236={2,3,6} / 昇龍=623={6,2,3} / 竜巻=214={2,1,4}
    ///     覚醒(超必)=236236 や 632146 のような長コマンドも配列が長いだけで同一扱い。
    /// </summary>
    [Serializable]
    public class MotionPattern
    {
        /// <summary>入力順のテンキー並び。空なら「方向不要(通常技)」。</summary>
        public int[] sequence;

        /// <summary>この並びを完成させてよい遡り窓（フレーム数）。長コマンドは大きめに。</summary>
        public int window = 16;

        /// <summary>trueなら隣接する斜め入力も受理してGGST風に寛容にする。</summary>
        public bool lenient = true;

        public bool IsEmpty => sequence == null || sequence.Length == 0;

        public MotionPattern() { }

        public MotionPattern(int[] seq, int window = 16, bool lenient = true)
        {
            sequence = seq;
            this.window = window;
            this.lenient = lenient;
        }

        /// <summary>
        /// テンキー値 d が目標方向 target を満たすか。
        /// 基本方向(2/4/6/8)は「方向成分」で判定し、斜めを省略してもコマンドが成立するようにする
        /// （キーボードでも安定。例: target=6(前) は 3/6/9 をすべて受理）。
        /// </summary>
        public bool Accepts(int target, int d)
        {
            if (d == target) return true;

            switch (target)
            {
                case 2: return d == 1 || d == 2 || d == 3; // 下成分
                case 8: return d == 7 || d == 8 || d == 9; // 上成分
                case 6: return d == 3 || d == 6 || d == 9; // 前成分
                case 4: return d == 1 || d == 4 || d == 7; // 後成分
                default: return false;                     // 斜め指定は厳密
            }
        }
    }
}
