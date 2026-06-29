using UnityEngine;

namespace GgstFake
{
    /// <summary>
    /// 覚醒技発動時のプレースホルダー演出。発光球を生成して膨張・フェードし自壊する。
    /// 後で本番VFX/Timelineに差し替え可能。
    /// </summary>
    public class SuperFlash : MonoBehaviour
    {
        float _life;
        const float Duration = 0.7f;
        Renderer _renderer;
        MaterialPropertyBlock _mpb;

        public static void Spawn(Vector3 pos)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "SuperFlash";
            // 当たり判定は不要。
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.position = pos + Vector3.up * 1f;
            go.transform.localScale = Vector3.one * 0.5f;
            go.AddComponent<SuperFlash>();
        }

        void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _mpb = new MaterialPropertyBlock();
            if (_renderer != null)
            {
                // URP/Lit の発光を使う。Emission を強めに。
                _renderer.GetPropertyBlock(_mpb);
                _mpb.SetColor("_BaseColor", new Color(1f, 0.95f, 0.5f, 1f));
                _mpb.SetColor("_EmissionColor", new Color(3f, 2.6f, 1.2f, 1f));
                _renderer.SetPropertyBlock(_mpb);
            }
        }

        void Update()
        {
            _life += Time.deltaTime;
            float t = _life / Duration;
            float scale = Mathf.Lerp(0.5f, 6f, t);
            transform.localScale = Vector3.one * scale;

            if (_renderer != null)
            {
                float fade = Mathf.Clamp01(1f - t);
                _renderer.GetPropertyBlock(_mpb);
                _mpb.SetColor("_EmissionColor", new Color(3f, 2.6f, 1.2f, 1f) * fade);
                _renderer.SetPropertyBlock(_mpb);
            }

            if (_life >= Duration) Destroy(gameObject);
        }
    }
}
