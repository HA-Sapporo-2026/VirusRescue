using UnityEngine;
using UnityEngine.InputSystem;

namespace VirusRescue
{
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    [RequireComponent(typeof(VirusRescue.PlayerHealth))]
    public class SerumController : MonoBehaviour
    {
        VirusRescue.PlayerStatus playerStatus;
        VirusRescue.PlayerHealth playerHealth;
        [SerializeField] VirusRescue.SerumIconController serumIconManager;
        [SerializeField] InputActionReference serumActionRef;
        // 血清の完成度
        float serumProgress = 0.0f;
        // 現在の血清所持数
        // (UI表示するかもしれないので、念のためプロパティ)
        public int CurrentSerums { get; private set; } = 1;

        private void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
            playerHealth = GetComponent<VirusRescue.PlayerHealth>();
        }

        private void OnEnable()
        {
            serumActionRef.action.Enable();
        }

        private void OnDisable()
        {
            serumActionRef.action.Disable();
        }

        // Update is called once per frame
        void Update()
        {
            // 血清用の入力があれば、血清使用時の関数を呼び出す
            if(serumActionRef.action.WasPressedThisFrame())
            {
                UseSerum();
            }
        }

        /// <summary>
        /// 敵を倒した際、血清の完成度を上げる関数
        /// </summary>
        public void CreateSerum(float progress)
        {
            serumProgress += progress;
            Debug.Log($"血清完成度:{serumProgress}");
            serumIconManager.SetSerumProgress(serumProgress);

            if (serumProgress >= 100.0f)
            {
                CurrentSerums = Mathf.Min(CurrentSerums + 1, playerStatus.Serums);
                serumProgress -= 100.0f;
                Debug.Log($"血清完成！現在の所持数:{CurrentSerums}");
                serumIconManager.IncreaseSerumImage();
                serumIconManager.SetSerumProgress(serumProgress);
            }
        }

        // 血清を使用する際に呼ばれる関数
        void UseSerum()
        {
            // 血清所持数が1以上なら、HPを回復させる
            if(CurrentSerums >= 1)
            {
                playerHealth.Cure(playerStatus.SerumRecovery);
                --CurrentSerums;
                Debug.Log($"血清を使用しました。現在の所持数:{CurrentSerums}");
                serumIconManager.DecreaseSerumImage();
            }
            else
            {
                Debug.Log("血清を所持していません");
            }
        }
    }
}