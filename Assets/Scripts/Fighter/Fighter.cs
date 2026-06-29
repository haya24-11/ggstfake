using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// ファイターのハブ。各サブコンポーネントを束ね、相手参照と被弾処理を提供する。
    /// 子の Visual / Hurtbox は自動探索するので、Inspectorでの紐付けは最小限で済む。
    /// </summary>
    [RequireComponent(typeof(FighterController))]
    [RequireComponent(typeof(FighterStateMachine))]
    [RequireComponent(typeof(Facing))]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(TensionGauge))]
    [RequireComponent(typeof(CommandInput))]
    [RequireComponent(typeof(MoveExecutor))]
    [RequireComponent(typeof(HitboxController))]
    public class Fighter : MonoBehaviour
    {
        [HideInInspector] public FighterController controller;
        [HideInInspector] public FighterStateMachine stateMachine;
        [HideInInspector] public Facing facing;
        [HideInInspector] public Health health;
        [HideInInspector] public TensionGauge tension;
        [HideInInspector] public CommandInput input;
        [HideInInspector] public MoveExecutor moveExecutor;
        [HideInInspector] public HitboxController hitbox;
        [HideInInspector] public Hurtbox hurtbox;

        [HideInInspector] public Fighter opponent;

        public string displayName = "Fighter";

        void Awake()
        {
            controller = GetComponent<FighterController>();
            stateMachine = GetComponent<FighterStateMachine>();
            facing = GetComponent<Facing>();
            health = GetComponent<Health>();
            tension = GetComponent<TensionGauge>();
            input = GetComponent<CommandInput>();
            moveExecutor = GetComponent<MoveExecutor>();
            hitbox = GetComponent<HitboxController>();
            hurtbox = GetComponentInChildren<Hurtbox>();

            if (hurtbox != null) hurtbox.owner = this;
            else Debug.LogError($"[Fighter] '{name}' に子の Hurtbox が見つかりません。子に空GameObjectを作り Hurtbox を付けてください。", this);
            hitbox.Init(this);
            moveExecutor.Init(this);
            stateMachine.Init(this);
        }

        /// <summary>被弾処理（攻撃側の HitboxController から呼ばれる）。</summary>
        public void ReceiveHit(HitData hit, Fighter attacker)
        {
            if (hurtbox != null && hurtbox.Invulnerable) return;
            if (health.IsKO) return;

            // 相手から押し離す向き。
            float dir = Mathf.Sign(transform.position.x - attacker.transform.position.x);
            if (dir == 0f) dir = -attacker.facing.FacingSign;

            controller.ApplyExternal(new Vector2(dir * hit.knockback.x, hit.knockback.y));
            health.ApplyDamage(hit.damage);
            attacker.tension.Add(hit.tensionGainAttacker);
            tension.Add(hit.damage * 0.2f); // 被弾側もわずかに獲得

            stateMachine.EnterHitstun(hit.hitstun);
            GameClock.Instance?.Freeze(hit.freezeFrames);
        }

        public void ResetForRound(Vector3 pos)
        {
            transform.position = pos;
            controller.Halt();
            controller.ApplyExternal(Vector2.zero);
            health.ResetHealth();
            tension.ResetGauge();
            moveExecutor.Interrupt();
            stateMachine.ForceIdle();
        }
    }
}
