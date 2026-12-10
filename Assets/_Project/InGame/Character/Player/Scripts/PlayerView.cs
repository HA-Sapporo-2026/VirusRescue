using UnityEngine;
using UnityEngine.InputSystem;

namespace VirusRescue
{
    public class PlayerView : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] Camera mainCam;
        [SerializeField] InputActionReference mousePosRef;
        [SerializeField] InputActionReference stickActionRef;
        [SerializeField] VirusRescue.SwordAttack swordAttack;
        [SerializeField] VirusRescue.PlayerMove playerMove;

        private void OnEnable()
        {
            mousePosRef.action.Enable();
            stickActionRef.action.Enable();
        }
        private void OnDisable()
        {
            mousePosRef.action.Disable();
            stickActionRef.action.Disable();
        }

        // Update is called once per frame
        void Update()
        {
            SetPlayerAnimation();

            animator.SetBool("is_sheathing", !swordAttack.IsCharging && !swordAttack.IsAttacking);
            animator.SetBool("is_walking", playerMove.IsWalking);
        }

        void SetPlayerAnimation()
        {
            Vector2 direction = stickActionRef.action.ReadValue<Vector2>().normalized;

            if (direction != Vector2.zero)
            {
                SetPlayerDirection(direction);
            }
            else
            {
                Vector2 mouseScreenPos = mousePosRef.action.ReadValue<Vector2>();
                Vector2 playerScreenPos = mainCam.WorldToScreenPoint(transform.parent.position);
                direction = (mouseScreenPos - playerScreenPos).normalized;

                SetPlayerDirection(direction);
            }
        }

        void SetPlayerDirection(Vector2 direction)
        {
            animator.SetFloat("input_x", direction.x);
            animator.SetFloat("input_y", direction.y);
        }
    }
}