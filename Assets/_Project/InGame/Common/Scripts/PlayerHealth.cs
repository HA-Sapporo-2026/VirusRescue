using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// プレイヤー用のHP。特別な処理をこれから加えていく想定です。
    /// </summary>
    public class PlayerHealth : Health
    {
        protected override bool CanDamage()
        {
            return base.CanDamage();
        }
        protected override void OnDead()
        {
            Debug.Log("プレイヤーが死亡しました。");
        }
        /// <summary>
        /// 回復する関数
        /// 血清を使用した時に呼んでください。
        /// また、TakeDamageに負の数を渡して回復はできません。
        /// </summary>
        public void Cure(float heal)
        {
            if (heal < 0)
            {
                Debug.LogWarning("回復量が0未満です。");
                return;
            }
            Current = Mathf.Min(max, Current + heal);
        }
    }
}