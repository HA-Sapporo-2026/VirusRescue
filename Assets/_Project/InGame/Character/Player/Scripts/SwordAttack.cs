using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VirusRescue
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    public class SwordAttack : MonoBehaviour
    {
        VirusRescue.PlayerStatus playerStatus;

        BoxCollider2D boxCollider;

        // 剣の方向の入力
        [SerializeField] InputActionReference mousePosRef;
        [SerializeField] InputActionReference stickActionRef;

        [Header("与えるダメージ量")]
        [SerializeField] int normalAttack = 10;
        [SerializeField] int smallAttack = 20;
        [SerializeField] int mediumAttack = 30;
        [SerializeField] int maxAttack = 50;

        // 攻撃しているかどうか
        public bool IsAttack { get; private set; } = false;

        void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();

            boxCollider.enabled = false;
        }

        void OnEnable()
        {
            mousePosRef.action.Enable();
            stickActionRef.action.Enable();
        }

        private void OnDisable()
        {
            mousePosRef.action.Enable();
            stickActionRef.action.Disable();
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // 剣の非表示
            // 剣の向き(Renderer)
            // 剣の動き

            // まだ作業していないもの↑
        }

        // Update is called once per frame
        void Update()
        {
            if (IsAttack)
                return;

            // normalizedとまとめてしまったのでうまくかなかったら分けよう
            Vector2 attackDirection = stickActionRef.action.ReadValue<Vector2>().normalized;

            if(attackDirection != Vector2.zero)
            {
                float targetAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, targetAngle);
            }
            else
            {
                Vector2 mouseScreenPos = mousePosRef.action.ReadValue<Vector2>();



            }
        }
    }
}