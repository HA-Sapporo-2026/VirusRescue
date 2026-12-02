using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VirusRescue
{
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] VirusRescue.SwordAttack swordAttack;

        // チャージ用の入力
        [SerializeField] InputActionReference chargeActionRef;  

        private void OnEnable()
        {
            chargeActionRef.action.Enable();
        }

        private void OnDisable()
        {
            chargeActionRef.action.Disable();
        }

        // Update is called once per frame
        void Update()
        {
            if (swordAttack.IsAttacking)
                return;

            // チャージ用の入力があればタイマーの開始
            if (chargeActionRef.action.IsPressed())
            {
                swordAttack.OnCharging();
            }

            // 離されたら、タイマーをストップさせ時間を一時的に保存
            if (chargeActionRef.action.WasReleasedThisFrame())
            {
                swordAttack.GetChargeTime();
            }
        }
    }
}