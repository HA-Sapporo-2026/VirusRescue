using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// ダメージを受けることができるオブジェクトに実装するインターフェースです。
    /// </summary>
    public interface IDamageable
    {
        bool TakeDamage(float damage);
    }
}