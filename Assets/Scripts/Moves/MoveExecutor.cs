using System.Collections.Generic;
using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 技の発動と毎フレーム進行を司る。コマンド優先度（覚醒>必殺>通常）で候補を選び、
    /// 覚醒技ならゲージ消費＋スーパーフラッシュ（凍結）→無敵→当たり判定→硬直→Idle。
    /// </summary>
    public class MoveExecutor : MonoBehaviour
    {
        Fighter _owner;
        List<MoveDefinition> _moves;

        MoveDefinition _current;
        int _moveFrame;
        bool _superFreezePending;
        readonly HashSet<Fighter> _alreadyHit = new HashSet<Fighter>();

        public bool IsBusy => _current != null;
        public MoveDefinition Current => _current;
        public bool InSuperFreeze => _superFreezePending;

        public void Init(Fighter owner)
        {
            _owner = owner;
            _moves = MoveLibrary.BuildDefault();
            // 優先度: 覚醒技を先に、次にコマンド長が長い順（236236 > 236 > 通常）。
            _moves.Sort((a, b) =>
            {
                if (a.isOverdrive != b.isOverdrive) return a.isOverdrive ? -1 : 1;
                return b.MotionLength.CompareTo(a.MotionLength);
            });
        }

        /// <summary>押されたボタンに対応する技を、コマンド成立とゲージを見て発動。</summary>
        public bool TryAct(AttackButton button, bool grounded)
        {
            if (IsBusy) return false;
            foreach (var m in _moves)
            {
                if (m.button != button) continue;
                if (m.requiresGrounded && !grounded) continue;
                if (!_owner.input.MatchMotion(m.motion)) continue;
                if (m.isOverdrive && !_owner.tension.CanSpend(m.tensionCost)) continue;

                StartMove(m);
                return true;
            }
            return false;
        }

        void StartMove(MoveDefinition m)
        {
            _current = m;
            _moveFrame = 0;
            _alreadyHit.Clear();

            if (m.tensionGainOnUse > 0f) _owner.tension.Add(m.tensionGainOnUse);

            if (m.isOverdrive)
            {
                _owner.tension.Spend(m.tensionCost);
                _superFreezePending = true;
                GameClock.Instance?.Freeze(m.superFreezeFrames);
                SuperFlash.Spawn(_owner.transform.position);
                _owner.stateMachine.SetStateExternal(FighterState.SuperFreeze);
            }
            else
            {
                _owner.stateMachine.SetStateExternal(FighterState.Attack);
            }
        }

        /// <summary>非凍結フレームのみ StateMachine から呼ばれる。</summary>
        public void Tick()
        {
            if (_current == null) return;

            // スーパーフラッシュ明けの最初のTick：本体始動。
            if (_superFreezePending)
            {
                _superFreezePending = false;
                _moveFrame = 0;
                _owner.stateMachine.SetStateExternal(FighterState.Overdrive);
            }

            // 発生無敵（覚醒技）
            if (_current.isOverdrive && _current.invulnEnd >= _current.invulnStart)
                _owner.hurtbox.Invulnerable = _moveFrame >= _current.invulnStart && _moveFrame <= _current.invulnEnd;

            // 当たり判定評価
            _owner.hitbox.Evaluate(_current, _moveFrame, _alreadyHit);

            _moveFrame++;
            if (_moveFrame > _current.TotalFrames)
                EndMove();
        }

        void EndMove()
        {
            _owner.hurtbox.Invulnerable = false;
            _owner.hitbox.ClearGizmos();
            _current = null;
            _owner.stateMachine.SetStateExternal(FighterState.Idle);
        }

        public void Interrupt()
        {
            _owner.hurtbox.Invulnerable = false;
            _owner.hitbox.ClearGizmos();
            _current = null;
            _superFreezePending = false;
        }
    }
}
