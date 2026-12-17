using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// ダメージを受けることができるオブジェクトに実装するインターフェースです。
    /// </summary>
    public interface IDamageable
    {
        int Priority { get; }
        bool TakeDamage(float damage);
    }
}