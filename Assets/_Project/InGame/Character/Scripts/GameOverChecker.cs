using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// ゲームオーバー条件を、ゲームオブジェクトの
    /// 変数で判定します。
    /// </summary>
    public class GameOverChecker : SingletonMonoBehaviour<GameOverChecker>
    {
        [SerializeField] GameObject player;
        [SerializeField] GameObject[] tents;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            player = GameObject.FindWithTag("Player");
            /// <summary>
            /// テントをどうやって取得するのかわからない。。。
            /// </summary>
        }
        /// <summary>
        /// 今、ゲームオーバーの条件が揃っているか判定し、
        /// そろっていればゲームオーバー画面に移行する関数を呼びます。
        /// </summary>
        public void CheckGameOver()
        {
            /// <summary>
            /// プレイヤーが非アクティブだったらゲームオーバーと判定します。
            /// </summary>
            if (player == null || !player.activeInHierarchy)
            {
                OnGameOver();
            }
            int tentsActiveNum = 0;
            for (int i = 0; i < tents.Length; i++)
            {
                if (tents[i].activeInHierarchy)
                {
                    tentsActiveNum++;
                }
            }
            /// <summary>
            /// アクティブなテントが0個だったらゲームオーバーと判定します。
            /// </summary>
            if (tentsActiveNum <= 0)
            {
                OnGameOver();
            }
        }
        /// <summary>
        /// ゲームオーバーだとして、リザルト画面に移るための関数です。
        /// </summary>
        public void OnGameOver()
        {
            // ここでリザルト画面に移る処理を入れる
            Debug.Log("GameOver");
        }
    }
}