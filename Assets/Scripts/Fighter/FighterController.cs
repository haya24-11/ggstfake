using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 移動・ジャンプ・カスタム重力・接地判定を担当（判断はしない）。
    /// Rigidbody は Z位置 と 全回転 を固定、useGravity=OFF を想定。
    /// 速度は毎FixedUpdate（MatchManager 経由の Tick）で linearVelocity に書き込む。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class FighterController : MonoBehaviour
    {
        [Header("移動")]
        public float walkSpeed = 4f;
        public float jumpSpeed = 9f;
        public float gravity = 30f;
        public float maxFallSpeed = 18f;

        [Header("接地判定")]
        public LayerMask groundMask;
        public float feetOffset = 0.95f;   // 中心から足元まで
        public float groundRadius = 0.22f;

        Rigidbody _rb;
        float _vx;          // 自前の水平速度（歩行）
        float _vy;          // 自前の垂直速度
        Vector2 _external;  // ノックバック等の外部速度（減衰）

        public bool IsGrounded { get; private set; }

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            _rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        Vector3 FeetPos => transform.position + Vector3.down * feetOffset;

        // ---- 判断側(StateMachine)から呼ばれる指示 ----
        public void Walk(float worldDir) => _vx = Mathf.Clamp(worldDir, -1f, 1f) * walkSpeed;
        public void Halt() => _vx = 0f;
        public void Jump(float worldDir)
        {
            if (!IsGrounded) return;
            _vy = jumpSpeed;
            _vx = Mathf.Clamp(worldDir, -1f, 1f) * walkSpeed;
        }
        public void ApplyExternal(Vector2 v)
        {
            _external = v;
            _vx = 0f;
        }

        /// <summary>毎FixedUpdateに MatchManager から呼ぶ。frozen中は速度ゼロで停止。</summary>
        public void Tick(bool frozen)
        {
            IsGrounded = Physics.CheckSphere(FeetPos, groundRadius, groundMask, QueryTriggerInteraction.Ignore);

            if (frozen)
            {
                _rb.linearVelocity = Vector3.zero;
                return;
            }

            // 重力
            if (IsGrounded && _vy <= 0f) _vy = 0f;
            else _vy = Mathf.Max(_vy - gravity * Time.fixedDeltaTime, -maxFallSpeed);

            // 外部速度（ノックバック）は徐々に減衰
            _external = Vector2.MoveTowards(_external, Vector2.zero, 20f * Time.fixedDeltaTime);

            float vx = _vx + _external.x;
            float vy = _vy + _external.y;
            _rb.linearVelocity = new Vector3(vx, vy, 0f);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(FeetPos, groundRadius);
        }
    }
}
