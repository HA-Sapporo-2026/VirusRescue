using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

namespace VirusRescue
{
    // Rigidbodyを必要とすることをUnityに伝えることができる
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    public class PlayerMove : MonoBehaviour
    {
        Rigidbody2D rigidbody;

        VirusRescue.PlayerStatus playerStatus;

        [SerializeField] InputActionReference moveActionRef;

        // 移動速度
        [SerializeField] float moveSpeed = 5.0f;

        void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();

            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
        }

        private void OnEnable()
        {
            moveActionRef.action.Enable();
        }

        private void OnDisable()
        {
            moveActionRef.action.Disable();
        }

        // Update is called once per frame
        void Update()
        {
            Vector2 moveInput = moveActionRef.action.ReadValue<Vector2>();

            // PlayerStatusの移動倍率をかける
            moveSpeed = moveSpeed * playerStatus.MoveMultiplier;
            rigidbody.linearVelocity = moveInput * moveSpeed;
        }
    }
}
