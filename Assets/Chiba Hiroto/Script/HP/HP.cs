using System;
using Unity.VisualScripting;
using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// キャラクターのHPを管理するクラスです。
    /// </summary>
    public class HP : MonoBehaviour
    {
        [SerializeField] float max = 100f;
        [SerializeField] float current = 100f;
        //public float Max{ get; private set;}
        //public float Current{ get; private set;}
        public enum CharaType
        {
            human,
            notHuman,
            zombie
        }
        [SerializeField] CharaType thisType;
        //public CharaType thisType { get; private set; }
        // 時間経過ダメージのタイマー変数
        [SerializeField] float timer = 0f;
        [SerializeField] float time = 0f;
        // 時間経過ダメージの値を設定する変数
        [SerializeField] float infectionDamage = 0.5f;
        float timerInc = 1f;

        void Start()
        {
            current = max;
            if(thisType != CharaType.human)
            {
                time = float.PositiveInfinity;
                infectionDamage = 0f;
                timerInc = 0f;
            }
        }
        public void TakeDamage(float damage)
        {
            if(damage < 0)
            {
                Debug.LogWarning("ダメージが0未満です。");
                return;
            }
            current -= damage;
        }
        public void Cure(float heal)
        {
            if (heal < 0)
            {
                Debug.LogWarning("回復量が0未満です。");
                return;
            }
            current += heal;
        }
        void Update()
        {
            if (current <= 0)
            {
                // 死亡処理
                Debug.Log("死亡");

            }
            //if(thisType == CharaType.human)
            //{
                if(timer > time)
                {
                    TakeDamage(infectionDamage);
                    timer -= time;
                }
                else
                {
                    timer += Time.deltaTime * timerInc;
                }
            //}
        }
        public HP.CharaType GetType()
        {
            return thisType;
        }
    }
}