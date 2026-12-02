using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    public class AttackChargeGauge : MonoBehaviour
    {
        VirusRescue.PlayerStatus playerStatus;
        [SerializeField] VirusRescue.SwordAttack swordAttack;
        [SerializeField] Slider chargeSlider;
        [SerializeField] Image sliderImage;
        [SerializeField] GameObject sliderObject;

        // ゲージの伸びる最大時間?
        [SerializeField] float maxTime = 3.0f;
        // ゲージとプレイヤーとの距離(少し離す)
        [SerializeField] Vector3 offset = new Vector3(0.0f, 0.0f, 0.0f);

        [Header("ゲージの色")]
        [SerializeField] Color normalColor;
        [SerializeField] Color smallColor;
        [SerializeField] Color mediumColor;
        [SerializeField] Color maxColor;

        void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();

            sliderObject.SetActive(false);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            chargeSlider.maxValue = 1.0f;
            chargeSlider.value = 0.0f;

            sliderImage.color = normalColor;
        }

        /// <summary>
        /// ゲージを表示する関数
        /// </summary>
        public void SetChargeGauge()
        {
            // 一定距離を保ちつつプレイヤーが移動したら一緒に動くようにする    
            sliderObject.transform.position = transform.position + offset;

            // ゲージを表示
            sliderObject.SetActive(true);

            // ゲージのvalueに、現在のゲージ時間 ÷ 最大時間 の値を入れる
            chargeSlider.value = swordAttack.ChargeTimer / maxTime;

            // 時間に応じてゲージの色を変えていく
            if (swordAttack.ChargeTimer >= playerStatus.MaxChargeTime)
            {
                sliderImage.color = maxColor;
            }

            else if (swordAttack.ChargeTimer >= playerStatus.MediumChargeTime)
            {
                sliderImage.color = mediumColor;
            }

            else if(swordAttack.ChargeTimer >= playerStatus.SmallChargeTime)
            {
                sliderImage.color = smallColor;
            }

            else
            {
                sliderImage.color = normalColor;
            }
        }

        /// <summary>
        /// ゲージを非表示にする関数
        /// </summary>
        public void HideChargeGauge()
        {
            // ゲージを非表示にする
            sliderObject.SetActive(false);

            // ゲージの色をnormalColorで設定した色に戻す
            sliderImage.color = normalColor;
        }
    }
}