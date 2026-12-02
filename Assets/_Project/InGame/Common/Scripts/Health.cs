using System;
using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// キャラクターのHPを管理するクラスです。
    /// </summary>
    public class Health : MonoBehaviour
    {
        [SerializeField] float max = 100f;
        [SerializeField] float current = 100f;
        /// <summary>
        /// このスクリプトがついたオブジェクトが
        /// 何であるかを示すタイプ
        /// 攻撃していいのか、回復していいのかを判断するために使います。
        /// </summary>
        public enum CharaType
        {
            human,
            notHuman,
            zombie
        }
        [SerializeField] CharaType thisType;
        float timerInc = 1f;

        void OnEnable()
        {
            // 有効化されたら、HPを最大値に戻す
            current = max;
        }
        /// <summary>
        /// ダメージを受ける関数
        /// (プレイヤーがレベルアップによってダメージを受けなくなった場合、)
        /// (Damageスクリプトを消すという手法を想定していますので、)
        /// (エネミーがプレイヤーを攻撃する場合、Damageスクリプトを通して呼んでほしいです)
        /// </summary>
        public void TakeDamage(float damage)
        {
            if(damage < 0)
            {
                Debug.LogWarning("ダメージが0未満です。");
                return;
            }
            current = Mathf.Max(0, current - damage);
            if (current <= 0)
            {
                // 死亡処理
                Debug.Log("死亡");

            }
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
            current = Mathf.Min(max, current + heal);
        }
        /// <summary>
        /// この関数の戻り値で、そのヘルスのタイプが何かを取得することができる
        /// </summary>
        public Health.CharaType GetType()
        {
            return thisType;
        }
    }
}