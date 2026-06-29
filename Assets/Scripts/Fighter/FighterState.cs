namespace GgstFake
{
    /// <summary>ファイターの状態。主にデバッグ表示と入力可否の判定に使う。</summary>
    public enum FighterState
    {
        Idle,
        WalkForward,
        WalkBackward,
        Crouch,
        Airborne,
        Attack,
        Hitstun,
        SuperFreeze,
        Overdrive,
        KO
    }
}
