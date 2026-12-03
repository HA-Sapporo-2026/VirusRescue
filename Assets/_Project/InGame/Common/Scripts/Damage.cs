using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// 他オブジェクトから
    /// ダメージを与えられるよう
    /// Healthのダメージ関数を呼ぶためのスクリプトです。
    /// </summary>
    public class Damage : MonoBehaviour
    {
        /// <summary>
        /// プレイヤーはV1の仕様書で、最大レベルになると
        /// ダメージを受けなくなる仕様になっています。
        /// その仕様が残っている限りはプレイヤーには、
        /// このスクリプトを通してダメージを与えるようにしてください。
        /// </summary>
        public void Hurt(Health target, float damage, LayerMask targetLayer)
        {
            if (target.gameObject.layer != targetLayer)
            {
                target.TakeDamage(damage);
            }
        }
    }
}