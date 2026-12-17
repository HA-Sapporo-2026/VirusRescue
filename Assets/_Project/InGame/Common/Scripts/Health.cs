using System;
using Unity.VisualScripting;
using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// キャラクターのHPを管理するクラスです。
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField] protected float max = 100f;
        public float Current { get; protected set; }

        void OnEnable()
        {
            // 有効化されたら、HPを最大値に戻す
            Current = max;
        }
        [SerializeField] int priority;
        public int Priority => priority;
        /// <summary>
        /// ダメージを受ける関数
        /// </summary>
        public bool TakeDamage(float damage)
        {
            if (!CanDamage())
            {
                Debug.Log("ダメージを受けられません。");
                return false;
            }

            if (damage < 0)
            {
                Debug.LogWarning("ダメージが0未満です。");
                return false;
            }
            Debug.Log("ダメージ前 HP: " + Current);
            Current = Mathf.Max(0, Current - damage);
            OnDamaged(damage);
            Debug.Log("ダメージ後 HP: " + Current);
            if (Current <= 0)
            {
                // 死亡処理
                OnDead();
                return true;
            }
            return false;
        }
        /// <summary>
        /// このスクリプトがついたオブジェクトが
        /// ダメージを受けられるのか返す変数
        /// </summary>
        /// <returns></returns>
        protected virtual bool CanDamage()
        {
            return true;
        }
        /// <summary>
        /// ダメージを受けた時呼ぶ関数
        /// </summary>
        protected virtual void OnDamaged(float damage)
        {

        }
        /// <summary>
        /// 死亡時の処理を行う関数
        /// </summary>
        protected virtual void OnDead()
        {
            Debug.Log("死亡");
            gameObject.SetActive(false);
        }
    }
}