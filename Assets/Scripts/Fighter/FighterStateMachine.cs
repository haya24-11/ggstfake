using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 入力・移動・攻撃・のけぞり・覚醒凍結を束ねる中枢。
    /// MatchManager から非凍結フレームのみ Tick() が呼ばれる。
    /// </summary>
    public class FighterStateMachine : MonoBehaviour
    {
        [Tooltip("前進中に毎フレーム得るゲージ量。")]
        public float forwardTensionPerFrame = 0.15f;

        Fighter _owner;
        int _hitstunRemaining;

        public FighterState Current { get; private set; } = FighterState.Idle;

        public void Init(Fighter owner) => _owner = owner;

        /// <summary>今、向きを反転してよいか（攻撃・のけぞり・空中中は不可）。</summary>
        public bool CanFlip =>
            _hitstunRemaining <= 0 &&
            !_owner.moveExecutor.IsBusy &&
            _owner.controller.IsGrounded;

        public void SetStateExternal(FighterState s) => Current = s;

        public void EnterHitstun(int frames)
        {
            _hitstunRemaining = frames;
            _owner.moveExecutor.Interrupt();
            _owner.hurtbox.Crouching = false;
            Current = FighterState.Hitstun;
        }

        public void ForceIdle()
        {
            _hitstunRemaining = 0;
            _owner.hurtbox.Crouching = false;
            Current = FighterState.Idle;
        }

        public void Tick()
        {
            // のけぞり中は操作不能。
            if (_hitstunRemaining > 0)
            {
                _hitstunRemaining--;
                if (_hitstunRemaining <= 0 && !_owner.moveExecutor.IsBusy)
                    Current = FighterState.Idle;
                return;
            }

            // 技の進行中はそれを進める（移動入力は受けない）。
            if (_owner.moveExecutor.IsBusy)
            {
                _owner.moveExecutor.Tick();
                return;
            }

            var snap = _owner.input.Current;
            bool grounded = _owner.controller.IsGrounded;

            // 攻撃（地上のみ）。覚醒>必殺>通常の優先度は MoveExecutor 側で解決。
            if (grounded && snap.AnyAttack && TryResolveButton(snap, out var btn))
            {
                if (_owner.moveExecutor.TryAct(btn, grounded))
                    return;
            }

            // 空中（離陸時の水平慣性を維持。空中制御は今は無し）
            if (!grounded)
            {
                _owner.hurtbox.Crouching = false;
                Current = FighterState.Airborne;
                return;
            }

            // ジャンプ
            if (snap.jump)
            {
                _owner.controller.Jump(WorldHorizontal(snap.numpad));
                _owner.hurtbox.Crouching = false;
                Current = FighterState.Airborne;
                return;
            }

            // しゃがみ
            if (_owner.input.DownHeld)
            {
                _owner.controller.Halt();
                _owner.hurtbox.Crouching = true;
                Current = FighterState.Crouch;
                return;
            }
            _owner.hurtbox.Crouching = false;

            // 歩き
            if (_owner.input.ForwardHeld)
            {
                _owner.controller.Walk(_owner.facing.FacingSign);
                _owner.tension.Add(forwardTensionPerFrame);
                Current = FighterState.WalkForward;
            }
            else if (_owner.input.BackwardHeld)
            {
                _owner.controller.Walk(-_owner.facing.FacingSign);
                Current = FighterState.WalkBackward;
            }
            else
            {
                _owner.controller.Halt();
                Current = FighterState.Idle;
            }
        }

        /// <summary>テンキー方向→ワールド水平(-1/0/1)。前=相手方向。</summary>
        float WorldHorizontal(int numpad)
        {
            int rel = 0;
            if (NumpadDirection.IsForward(numpad)) rel = 1;
            else if (NumpadDirection.IsBackward(numpad)) rel = -1;
            return rel * _owner.facing.FacingSign;
        }

        bool TryResolveButton(InputSnapshot snap, out AttackButton btn)
        {
            // 同時押し時の優先度は H > S > K > P（強い技を優先）。
            if (snap.heavy) { btn = AttackButton.Heavy; return true; }
            if (snap.slash) { btn = AttackButton.Slash; return true; }
            if (snap.kick) { btn = AttackButton.Kick; return true; }
            if (snap.punch) { btn = AttackButton.Punch; return true; }
            btn = AttackButton.Punch;
            return false;
        }
    }
}
