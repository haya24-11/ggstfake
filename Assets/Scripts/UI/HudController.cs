using UnityEngine;
using UnityEngine.UI;

namespace GgstFake
{
    /// <summary>
    /// 体力・覚醒ゲージの表示。Image(type=Filled, Horizontal) の fillAmount を更新する。
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [Header("P1")]
        public Image p1Health;
        public Image p1Tension;

        [Header("P2")]
        public Image p2Health;
        public Image p2Tension;

        Fighter _p1, _p2;

        public void Bind(Fighter p1, Fighter p2)
        {
            _p1 = p1;
            _p2 = p2;
            Refresh();
        }

        public void Refresh()
        {
            if (_p1 != null)
            {
                if (p1Health != null) p1Health.fillAmount = _p1.health.Normalized;
                if (p1Tension != null) p1Tension.fillAmount = _p1.tension.Normalized;
            }
            if (_p2 != null)
            {
                if (p2Health != null) p2Health.fillAmount = _p2.health.Normalized;
                if (p2Tension != null) p2Tension.fillAmount = _p2.tension.Normalized;
            }
        }
    }
}
