using System.Collections;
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
        VirusRescue.EffectManager effectsManager;
        BoxCollider2D boxCollider;

        // 変更点
        [SerializeField] Camera mainCam;

        [SerializeField] VirusRescue.SwordView swordView;
        [SerializeField] VirusRescue.AttackChargeGauge attackChargeGauge;

        // チャージ用のタイマー
        public float ChargeTimer { get; private set; } = 0.0f;
        // チャージしているかどうか
        public bool IsCharging { get; private set; } = false;
        // 攻撃しているかどうか
        public bool IsAttacking { get; private set; } = false;

        // 剣の方向の入力
        [SerializeField] InputActionReference mousePosRef;
        [SerializeField] InputActionReference stickActionRef;

        [Header("与えるダメージ量")]
        [SerializeField] int normalAttack = 10;
        [SerializeField] int smallAttack = 20;
        [SerializeField] int mediumAttack = 30;
        [SerializeField] int maxAttack = 50;

        float baseAttackPower = 0;
        public float Distance { get; private set; } = 0.1f;

        [Header("攻撃範囲、速度")]
        [SerializeField] float attackAngle = 180.0f;
        [SerializeField] float attackTime = 0.5f;

        [Header("コライダーの大きさ")]
        [SerializeField] Vector2 normalSet = new Vector2(2.5f, 0.0f);
        [SerializeField] Vector2 normalSize = new Vector2(1.5f, 0.5f);

        [SerializeField] Vector2 smallSet = new Vector2(2.8f, 0.0f);
        [SerializeField] Vector2 smallSize = new Vector2(2.0f, 0.5f);

        [SerializeField] Vector2 mediumSet = new Vector2(4.2f, -0.3f);
        [SerializeField] Vector2 mediumSize = new Vector2(2.8f, 0.7f);

        [SerializeField] Vector2 maxSet = new Vector2(4.2f, -0.5f);
        [SerializeField] Vector2 maxSize = new Vector2(3.5f, 1.0f);

        void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
            boxCollider = GetComponent<BoxCollider2D>();

            boxCollider.enabled = false;

            // 剣は最初非表示
            gameObject.SetActive(false);
        }

        void Start()
        {
            effectsManager = FindAnyObjectByType<VirusRescue.EffectManager>();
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

        // Update is called once per frame
        void Update()
        {
            SlashTarget();
        }

        public void OnCharging()
        {
            // オブジェクトを表示する
            gameObject.SetActive(true);

            IsCharging = true;
            ChargeTimer += Time.deltaTime;

            // 剣の見た目を変える
            swordView.ChangeView();

            // ゲージを表示する
            attackChargeGauge.SetChargeGauge();
        }

        public void GetChargeTime()
        {
            IsCharging = false;
            // ゲージを非表示
            attackChargeGauge.HideChargeGauge();

            // 時間を一時的に保存
            float chargeTime = ChargeTimer;
            ChargeTimer = 0.0f;

            // チャージした時間が、MaxChargeTimeに到達していたら
            if (chargeTime >= playerStatus.MaxChargeTime)
            {
                Debug.Log("maxCharge");
                StartSlash(4);
            }

            // MediumChargeTimeに到達していたら
            else if (chargeTime >= playerStatus.MediumChargeTime)
            {
                Debug.Log("mediumCharge");
                StartSlash(3);
            }

            // SmallChargeTimeに到達していたら
            else if (chargeTime >= playerStatus.SmallChargeTime)
            {
                Debug.Log("smallCharge");
                StartSlash(2);
            }

            // いずれも違うなら、
            else
            {
                Debug.Log("minCharge");
                StartSlash(1);
            }
        }

        void SlashTarget()
        {
            if (IsAttacking)
                return;

            // コントローラーからの入力があればそちらを、無ければマウスを
            Vector2 attackDirection = stickActionRef.action.ReadValue<Vector2>().normalized;

            if (attackDirection != Vector2.zero)
            {
                SwordRotation(attackDirection);
            }
            else
            {
                Vector2 mouseScreenPos = mousePosRef.action.ReadValue<Vector2>();
                //Vector2 screenCenter = new Vector2(Screen.width / 2.0f, Screen.height / 2.0f);
                // 変更点
                Vector2 playerScreenPos = mainCam.WorldToScreenPoint(transform.parent.position);
                Vector2 direction = (mouseScreenPos - playerScreenPos).normalized;

                SwordRotation(direction);
            }
        }

        // 剣の向き(角度)
        void SwordRotation(Vector2 swordVector)
        {
            float targetAngle = Mathf.Atan2(swordVector.y, swordVector.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);

            // プレイヤーと剣との距離
            swordVector = swordVector.normalized * Distance;
            transform.position = (Vector2)transform.parent.position + swordVector;
        }

        void StartSlash(int number)
        {
            // 攻撃中ならreturn
            if (IsAttacking)
                return;

            // チャージ時間に応じて、colliderの大きさと場所を調整する
            switch (number)
            {
                case 1:
                    boxCollider.offset = normalSet;
                    boxCollider.size = normalSize;
                    baseAttackPower = normalAttack;
                    break;

                case 2:
                    boxCollider.offset = smallSet;
                    boxCollider.size = smallSize;
                    baseAttackPower = smallAttack;
                    break;

                case 3:
                    boxCollider.offset = mediumSet;
                    boxCollider.size = mediumSize;
                    baseAttackPower = mediumAttack;
                    break;

                case 4:
                    boxCollider.offset = maxSet;
                    boxCollider.size = maxSize;
                    baseAttackPower = maxAttack;
                    break;
            }
            StartCoroutine(SwingRoutine());
        }

        // 剣を振る関数
        IEnumerator SwingRoutine()
        {
            // 攻撃中にする
            // colliderを有効にする
            IsAttacking = true;
            boxCollider.enabled = true;

            // 角度を設定する
            float baseAngle = transform.eulerAngles.z;

            float startAngle = baseAngle + (attackAngle / 2.0f);
            float lastAngle = baseAngle - (attackAngle / 2.0f);

            // 剣を振るためのタイマーを設定する
            float timer = 0.0f;

            while (timer < attackTime)
            {
                timer += Time.deltaTime;

                // 剣を振る(角度を変える)
                float currentAngle = Mathf.Lerp(startAngle, lastAngle, (timer / attackTime));
                transform.rotation = Quaternion.Euler(0, 0, currentAngle);

                yield return null;
            }

            // 振り終わったらcolliderを無効にする
            transform.rotation = Quaternion.Euler(0, 0, lastAngle);
            boxCollider.enabled = false;

            IsAttacking = false;

            gameObject.SetActive(false);

            swordView.ResetView();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // ここに攻撃時の処理を書く
            if(other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(baseAttackPower * playerStatus.AttackMultiplier);
            }

            // 以下お試し用(後で消す)
            Trial trial = other.GetComponent<Trial>();
            if (trial != null)
            {
                effectsManager.ShowEffect(transform.position,other.transform.position);
            }
        }
    }
}