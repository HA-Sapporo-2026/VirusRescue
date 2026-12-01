using UnityEditor.ShaderGraph;
using UnityEngine;
using VirusRescue;
using static UnityEngine.RuleTile.TilingRuleOutput;

namespace VirusRescue
{
    public class SwordView : MonoBehaviour
    {
        [SerializeField] VirusRescue.SwordAttack swordAttack;
        [SerializeField] VirusRescue.PlayerStatus playerStatus;

        [Header("剣の見た目の大きさ")]
        [SerializeField] Vector3 maxScale = new Vector3(16.0f, 16.0f, 1.0f);
        [SerializeField] float maxPositionX = 4.0f;

        [SerializeField] Vector3 mediumScale = new Vector3(13.0f, 13.0f, 1.0f);
        [SerializeField] float mediumPositionX = 3.5f;

        [SerializeField] Vector3 smallScale = new Vector3(10.0f, 10.0f, 1.0f);
        [SerializeField] float smallPositionX = 3.0f;

        [SerializeField] Vector3 normalScale = new Vector3(6.0f, 6.0f, 1.0f);
        [SerializeField] float normalPositionX = 2.0f;

        void Awake()
        {
            transform.localScale = normalScale;
        }

        /// <summary>
        /// チャージ時間に応じて剣の見た目を変える関数
        /// </summary>
        public void ChangeView()
        {
            // チャージが開始したら、時間に応じて見た目を大きくしていく
            if (swordAttack.ChargeTimer >= playerStatus.MaxChargeTime)
            {
                transform.localScale = maxScale;
                transform.localPosition = new Vector3(maxPositionX, 0.0f, 0.0f);
            }


            else if (swordAttack.ChargeTimer >= playerStatus.MediumChargeTime)
            {
                transform.localScale = mediumScale;
                transform.localPosition = new Vector3(mediumPositionX, 0.0f, 0.0f);
            }

            else if (swordAttack.ChargeTimer >= playerStatus.SmallChargeTime)
            {
                transform.localScale = smallScale;
                transform.localPosition = new Vector3(smallPositionX, 0.0f, 0.0f);
            }

            else
            {
                transform.localScale = normalScale;
                transform.localPosition = new Vector3(normalPositionX, 0.0f, 0.0f);
            }
        }

        /// <summary>
        /// 剣の見た目をリセットする関数
        /// </summary>
        public void ResetView()
        {
            transform.localScale = normalScale;
            transform.localPosition = new Vector3(normalPositionX, 0.0f, 0.0f);
        }
    }
}