using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GgstFake
{
    public enum ControlScheme
    {
        /// <summary>P1: 方向=矢印キー / 攻撃=J K L ; / ジャンプ=上 or Space</summary>
        ArrowsRightHand,
        /// <summary>P2: 方向=WASD / 攻撃=U I O P / ジャンプ=W or 左Shift</summary>
        WasdLeftHand
    }

    /// <summary>
    /// キーボードを直接ポーリングして入力スナップショットを蓄積し、コマンド入力を判定する。
    /// 押下エッジは Update でラッチし、FixedUpdate の Sample() で取り出す（取りこぼし防止）。
    /// </summary>
    public class CommandInput : MonoBehaviour
    {
        [Header("操作スキーム")]
        public ControlScheme scheme = ControlScheme.ArrowsRightHand;

        [Header("デバッグ")]
        public bool debugLog = false;

        const int BufferSize = 96;

        // 方向履歴（テンキー値）。oldest..newest で末尾が最新。
        readonly List<int> _dirBuffer = new List<int>(BufferSize);

        // Update でラッチする押下エッジ。Sample で消費。
        bool _latchPunch, _latchKick, _latchSlash, _latchHeavy, _latchJump;

        InputSnapshot _current;
        public InputSnapshot Current => _current;

        int _facingSign = 1;

        // -------- Update: 押下エッジのラッチのみ（純粋な入力取得） --------
        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            if (scheme == ControlScheme.ArrowsRightHand)
            {
                if (kb[Key.J].wasPressedThisFrame) _latchPunch = true;
                if (kb[Key.K].wasPressedThisFrame) _latchKick = true;
                if (kb[Key.L].wasPressedThisFrame) _latchSlash = true;
                if (kb[Key.Semicolon].wasPressedThisFrame) _latchHeavy = true;
                if (kb[Key.UpArrow].wasPressedThisFrame || kb[Key.Space].wasPressedThisFrame) _latchJump = true;
            }
            else
            {
                if (kb[Key.U].wasPressedThisFrame) _latchPunch = true;
                if (kb[Key.I].wasPressedThisFrame) _latchKick = true;
                if (kb[Key.O].wasPressedThisFrame) _latchSlash = true;
                if (kb[Key.P].wasPressedThisFrame) _latchHeavy = true;
                if (kb[Key.W].wasPressedThisFrame || kb[Key.LeftShift].wasPressedThisFrame) _latchJump = true;
            }
        }

        Vector2 ReadRawDirection()
        {
            var kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f, y = 0f;
            if (scheme == ControlScheme.ArrowsRightHand)
            {
                if (kb[Key.RightArrow].isPressed) x += 1f;
                if (kb[Key.LeftArrow].isPressed) x -= 1f;
                if (kb[Key.UpArrow].isPressed) y += 1f;
                if (kb[Key.DownArrow].isPressed) y -= 1f;
            }
            else
            {
                if (kb[Key.D].isPressed) x += 1f;
                if (kb[Key.A].isPressed) x -= 1f;
                if (kb[Key.W].isPressed) y += 1f;
                if (kb[Key.S].isPressed) y -= 1f;
            }
            return new Vector2(x, y);
        }

        /// <summary>MatchManager から毎FixedUpdate呼ぶ。向き相対の方向と押下エッジを記録。</summary>
        public void Sample(int facingSign)
        {
            _facingSign = facingSign;
            int numpad = NumpadDirection.FromVector(ReadRawDirection(), facingSign);

            _dirBuffer.Add(numpad);
            if (_dirBuffer.Count > BufferSize) _dirBuffer.RemoveAt(0);

            _current = new InputSnapshot
            {
                numpad = numpad,
                punch = _latchPunch,
                kick = _latchKick,
                slash = _latchSlash,
                heavy = _latchHeavy,
                jump = _latchJump,
                frame = GameClock.Instance != null ? GameClock.Instance.Frame : 0
            };

            _latchPunch = _latchKick = _latchSlash = _latchHeavy = _latchJump = false;
        }

        /// <summary>
        /// 直近 window フレーム内に、モーションの並びが順序通り出現したか（部分列マッチ・寛容）。
        /// 前方走査で seq[0] → seq[1] → ... を順に見つける。
        /// </summary>
        public bool MatchMotion(MotionPattern p)
        {
            if (p == null || p.IsEmpty) return true; // 方向不要

            int count = _dirBuffer.Count;
            if (count == 0) return false;

            int window = Mathf.Min(p.window, count);
            int start = count - window;

            int step = 0;
            for (int i = start; i < count && step < p.sequence.Length; i++)
            {
                if (p.Accepts(p.sequence[step], _dirBuffer[i]))
                    step++;
            }

            bool ok = step == p.sequence.Length;
            if (ok && debugLog)
                Debug.Log($"[CommandInput] motion matched: {string.Join("", p.sequence)}");
            return ok;
        }

        public bool ForwardHeld => NumpadDirection.IsForward(_current.numpad);
        public bool BackwardHeld => NumpadDirection.IsBackward(_current.numpad);
        public bool DownHeld => NumpadDirection.IsDown(_current.numpad);
        public bool UpHeld => NumpadDirection.IsUp(_current.numpad);
    }
}
