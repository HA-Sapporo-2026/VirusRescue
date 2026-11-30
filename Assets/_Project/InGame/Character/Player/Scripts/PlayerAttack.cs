using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VirusRescue
{
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    public class PlayerAttack : MonoBehaviour
    {
        VirusRescue.PlayerStatus playerStatus;

        // チャージ用の入力
        [SerializeField] InputActionReference chargeActionRef;

        // チャージ用のタイマー
        public float ChargeTimer { get; private set; } = 0.0f;

        // 剣のオブジェクト
        [SerializeField] GameObject swordObject;
        [SerializeField] VirusRescue.SwordAttack swordAttack;        

        void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
        }

        private void OnEnable()
        {
            chargeActionRef.action.Enable();
        }

        private void OnDisable()
        {
            chargeActionRef.action.Disable();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // 剣のオブジェクトは最初非表示
            swordObject.SetActive(false);
        }

        // Update is called once per frame
        void Update()
        {
            if (swordAttack.IsAttack)
                return;

            // チャージ用の入力があればタイマーの開始
            if(chargeActionRef.action.IsPressed())
            {
                ChargeTimer += Time.deltaTime;

                // 剣のオブジェクトを表示する
                swordObject.SetActive(true);
            }

            // 離されたら、タイマーをストップさせ時間を一時的に保存
            if(chargeActionRef.action.WasReleasedThisFrame())
            {
                float chargeTime = ChargeTimer;
                ChargeTimer = 0.0f;

                // チャージした時間が、MaxChargeTimeに到達していたら
                if(chargeTime >= playerStatus.MaxChargeTime)
                {
                    Debug.Log("maxCharge");
                    swordAttack.StartSlash(4);
                }

                // MediumChargeTimeに到達していたら
                else if(chargeTime >= playerStatus.MediumChargeTime)
                {
                    Debug.Log("mediumCharge");
                    swordAttack.StartSlash(3);
                }

                // SmallChargeTimeに到達していたら
                else if (chargeTime >= playerStatus.SmallChargeTime)
                {
                    Debug.Log("smallCharge");
                    swordAttack.StartSlash(2);
                }

                // いずれも違うなら、
                else
                {
                    Debug.Log("minCharge");
                    swordAttack.StartSlash(1);
                }
            }
        }
    }
}