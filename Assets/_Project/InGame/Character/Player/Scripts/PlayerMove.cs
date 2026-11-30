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

        [SerializeField] InputAction moveAction;

        // 移動速度
        [SerializeField] float baseSpeed = 5.0f;

        void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();

            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
        }

        private void OnEnable()
        {
            moveAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
        }

        // Update is called once per frame
        void Update()
        {
            Vector2 moveInput = moveAction.ReadValue<Vector2>();

            // PlayerStatusの移動倍率をかける
            var moveSpeed = baseSpeed * playerStatus.MoveMultiplier;
            rigidbody.linearVelocity = moveInput * moveSpeed;
        }
    }
}
