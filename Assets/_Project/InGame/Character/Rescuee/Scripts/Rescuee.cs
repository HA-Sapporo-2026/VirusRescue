using UnityEngine;

namespace VirusRescue
{
    public class Rescuee : MonoBehaviour
    {
        // 要救助者が「HELP!」と叫ぶためのタイマー変数
        [SerializeField] float callTimer = 0;
        
        [SerializeField] float callTime = 5;
        // 要救助者の種類
        // 今後、この変数を使って、要救助者の種類ごとに
        // 異なるボイスを再生するようにする予定です。
        public int variant;

        // この要救助者が生成されたとき、すでに
        // RescueeDirectionスクリプトがその方角を示しているかどうかを示す変数
        // ※　プレイヤー、エネミーには影響しません。
        public bool IsTargeted { get; private set; }

        // Update is called once per frame
        void Update()
        {
            if (callTimer <= 0)
            {
                //switch (variant)
                //{
                //    case == 1
                //}
                // ここでボイス再生
                SoundManager.Instance.PlaySE("HELPBoySE");
                // ここでボイス再生
                callTimer = callTime;
            }
            else 
            {
                callTimer -= Time.deltaTime;
            }
        }
        public void OnEnable()
        {
            // 有効化されたとき、方角を示されるように関数を呼び出す
            RescueDirectionManager.Instance.GetTarget();
        }
        public void OnDisable()
        {
            // 無効化されたら、方角表示を外す
            OffTargeted();
        }
        public void OnTargeted()
        {
            IsTargeted = true;
        }
        public void OffTargeted()
        {
            IsTargeted = false;
        }
    }
}