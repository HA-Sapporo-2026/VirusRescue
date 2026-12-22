using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    public class RescueRequestManager : SingletonMonoBehaviour<RescueRequestManager>
    {
        /// <summary>
        /// テント3つを入れておく配列
        /// </summary>
        [SerializeField] Tent[] tents;
        /// <summary>
        /// 救助中のテントを入れておく変数
        /// </summary>
        [SerializeField] Tent rescuingTent;
        /// <summary>
        /// 救助要請イベントの為のタイマー変数
        /// </summary>
        [SerializeField] float rescueTimer = 0;
        /// <summary>
        /// テントの中の生存者1名にかかる時間
        /// ※まだ救助にかかる時間の仕様には記載がないので、
        /// 人数分この変数を加算するようにしておきます。
        /// </summary>
        [SerializeField] float timeForOneRescuee = 10;
        /// <summary>
        /// 救助要請イベント後に得られるスコアを保存しておく変数
        /// </summary>
        [SerializeField] int rescueExperience = 0;
        /// <summary>
        /// 救助要請イベントの生存者一人につき得られる経験値
        /// </summary>
        [SerializeField] int experienceForOneRescuee = 200;
        /// <summary>
        /// バスの登場アニメーションのスクリプトを入れておく変数
        /// </summary>
        [SerializeField] AppearingBus appearingBus;
        /// <summary>
        /// バスの登場位置を調整する為の変数
        /// </summary>
        [SerializeField] float busPosition = 0.5f;
        [SerializeField] Slider timerGauge;
        [SerializeField] PlayerStatus status;
        private void Update()
        {
            if (rescueTimer > 0)
            {
                rescueTimer -= Time.deltaTime;
                timerGauge.value = rescueTimer;
                if(!appearingBus.gameObject.activeInHierarchy)
                {
                    rescuingTent.EndRescue();
                }
                if (rescueTimer <= 0)
                {
                    Debug.Log("救助完了");
                    rescuingTent.EndRescue();
                    appearingBus.gameObject.SetActive(false);
                    // バスの退場アニメーションのゲームオブジェクトを有効化する処理
                    status.IncreaseExperience(rescueExperience);
                    rescuingTent = null;
                }
            }
        }
        public void OnRequested(Tent tent)
        {
            if (tent.IsRescuing || tent.RescueeCount/*GetRescueeCount()*/ <= 0 || rescuingTent != null) return;
            timerGauge = tent.GetGauge();
            rescueTimer = tent.RescueeCount/*GetRescueeCount()*/ * timeForOneRescuee;
            rescueExperience = tent.RescueeCount/*GetRescueeCount()*/ * experienceForOneRescuee;
            tent.StartRescue();
            timerGauge.maxValue = rescueTimer;
            timerGauge.value = rescueTimer;
            Vector3 appearingPosition = tent.gameObject.transform.position;
            appearingPosition -= new Vector3(0, busPosition, 0);
            appearingBus.transform.position = appearingPosition;
            appearingBus.gameObject.SetActive(true);
            rescuingTent = tent;
        }
    }
}