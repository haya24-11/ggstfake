namespace GgstFake
{
    /// <summary>1フレーム分の入力状態。</summary>
    public struct InputSnapshot
    {
        public int numpad;        // 向き相対のテンキー(1..9)
        public bool punch;        // このフレームに押された（エッジ）
        public bool kick;
        public bool slash;
        public bool heavy;
        public bool jump;         // 上入力/ジャンプのエッジ
        public long frame;

        public bool AnyAttack => punch || kick || slash || heavy;
    }
}
