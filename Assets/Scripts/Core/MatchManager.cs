using UnityEngine;
using UnityEngine.InputSystem;

namespace GgstFake
{
    /// <summary>
    /// 全体の駆動役。唯一の FixedUpdate を持ち、GameClock→向き→入力→ロジック→物理 の
    /// 順で両ファイターを更新する（コンポーネント間の実行順依存を排除）。
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        [Header("ファイター")]
        public Fighter player;
        public Fighter opponent;

        [Header("HUD（任意）")]
        public HudController hud;

        [Header("初期位置")]
        public Vector3 player1Spawn = new Vector3(-2.5f, 1f, 0f);
        public Vector3 player2Spawn = new Vector3(2.5f, 1f, 0f);

        [Header("デバッグ表示")]
        public bool showDebugOverlay = true;

        GameClock _clock;

        void Awake()
        {
            _clock = GameClock.Instance;
            if (_clock == null)
            {
                var go = new GameObject("GameClock");
                _clock = go.AddComponent<GameClock>();
            }
        }

        void Start()
        {
            if (player != null && opponent != null)
            {
                player.opponent = opponent;
                opponent.opponent = player;
                player.transform.position = player1Spawn;
                opponent.transform.position = player2Spawn;
            }
            if (hud != null) hud.Bind(player, opponent);
        }

        void FixedUpdate()
        {
            if (player == null || opponent == null) return;

            _clock.Tick();
            bool frozen = _clock.IsFrozen;

            SamplePhase(player, opponent);
            SamplePhase(opponent, player);

            if (!frozen)
            {
                player.stateMachine.Tick();
                opponent.stateMachine.Tick();
            }

            player.controller.Tick(frozen);
            opponent.controller.Tick(frozen);

            if (hud != null) hud.Refresh();
        }

        void SamplePhase(Fighter f, Fighter opp)
        {
            f.facing.UpdateFacing(opp.transform.position.x, f.stateMachine.CanFlip);
            f.input.Sample(f.facing.FacingSign);
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            // F1: 両者ゲージ満タン（覚醒技テスト用）
            if (kb[Key.F1].wasPressedThisFrame)
            {
                player.tension.Fill();
                opponent.tension.Fill();
            }
            // F2: ラウンドリセット
            if (kb[Key.F2].wasPressedThisFrame)
            {
                player.ResetForRound(player1Spawn);
                opponent.ResetForRound(player2Spawn);
            }
        }

        void OnGUI()
        {
            if (!showDebugOverlay || player == null) return;
            var snap = player.input.Current;
            GUI.color = Color.white;
            GUI.Label(new Rect(10, 10, 500, 20),
                $"P1 state={player.stateMachine.Current} facing={player.facing.FacingSign} numpad={snap.numpad} tension={player.tension.Current:0} HP={player.health.Current}");
            GUI.Label(new Rect(10, 30, 500, 20),
                "操作: 矢印=移動/しゃがみ/ジャンプ  J/K/L/;=P/K/S/H  236+P=必殺  236236+H=覚醒  632146+S=覚醒2  [F1]ゲージ満 [F2]リセット");
        }
    }
}
