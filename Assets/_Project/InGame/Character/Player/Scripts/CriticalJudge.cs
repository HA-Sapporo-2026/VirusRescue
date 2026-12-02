using UnityEngine;

namespace VirusRescue
{
    [RequireComponent(typeof(VirusRescue.PlayerStatus))]
    public class CriticalJudge : MonoBehaviour
    {
        VirusRescue.PlayerStatus playerStatus;

        // HPの低下によるクリティカル上昇値
        [SerializeField] int dyingCritical = 18;

        // ↑のHPの値
        [SerializeField] float dyingHP = 10.0f;

        private void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();
        }

        /// <summary>
        /// クリティカルかどうかを判断する関数
        /// </summary>
        /// <returns></returns>
        public bool CriticalProbability()
        {
            // レベルが99に達していたら、
            // クリティカル率が100%なのでリターンする
            if (playerStatus.Level >= 99)
                return true;

            // 現在のクリティカル率を取得
            int critical = playerStatus.Critical;

            // 感染度が90%を超えていたら、クリティカル率を+18%する
            // →HPが残り10以下になったら
            /*
             if( 現在のHP <= dyingHP)
             {
                critical = Mathf.Min(critical+ dyingCritical,100);
              }
            */

            // ランダムな数字を抽選
            int number = Random.Range(1, 101);

            // 現在のクリティカル値(クリティカル率)が、
            // ランダムで出た数字よりも大きかったら、
            // クリティカルが発生したとする
            if (critical >= number)
            {
                Debug.Log("クリティカル発生！");
                return true;
            }
            else
            {
                Debug.Log("クリティカルじゃないよ");
                return false;
            }
        }
    }
}