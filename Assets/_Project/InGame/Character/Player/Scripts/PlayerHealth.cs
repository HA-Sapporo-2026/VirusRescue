using UnityEngine;

namespace VirusRescue
{
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    public class PlayerHealth : VirusRescue.Health
    {
        VirusRescue.PlayerStatus playerStatus;
        float damageTimer = 0.0f;
        [SerializeField] float virusDamage = 1.0f;

        private void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
        }

        // Update is called once per frame
        void Update()
        {
            PeriodicDamage();
        }

        void PeriodicDamage()
        {
            // 継続ダメージ用のタイマーを加算
            // PlayerStatusから時間を参照して、超えたらダメージを受ける
            damageTimer += Time.deltaTime;

            if (damageTimer >= playerStatus.VirusDamageTime)
            {
                damageTimer = 0.0f;
                TakeDamage(virusDamage);
            }
        }

        protected override bool CanDamage()
        {
            // プレイヤーレベルが99(最大)になっていたら、
            // ウイルスダメージが無効化されるので、falseを返す
            if (playerStatus.Level >= 99)
                return false;
            else
                return true;
        }

        protected override void OnDead()
        {
            base.OnDead();
            // ここにリザルト画面へ映るための処理を書く
        }

        /// <summary>
        /// 血清使用時の関数(回復用)
        /// </summary>
        /// <param name="heal"></param>
        public void Cure(float heal)
        {
            // 最大HPを超えないように回復する
            Current += Mathf.Max(Current + heal, max);
        }
    }
}