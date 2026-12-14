using UnityEngine;

namespace VirusRescue
{
    public class PlayerRescue : MonoBehaviour
    {
        // 一度に助けられる生存者
        [SerializeField] int rescuedCount = 5;
        // 今助けている生存者(プレイヤーが触れた生存者)
        int currentRescuedCount = 0;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // 触れたのが救助者なら
            if(collision.TryGetComponent<VirusRescue.Rescuee>(out _))
            {
                // 助けられる人数に到達していなければ助けることができる
                if(currentRescuedCount < rescuedCount)
                {
                    // カウントを増やし、救助者のオブジェクトを非表示にする
                    ++currentRescuedCount;
                    collision.gameObject.SetActive(false);
                    Debug.Log($"助けた人数:{currentRescuedCount}");
                }
            }

            // 触れたのがテントなら
            if(collision.TryGetComponent<Tent>(out Tent tent))
            {
                if(tent.IsRescuing)
                {
                    return;
                }
                tent.PlusRescuee(currentRescuedCount);
                // ここにテントに救助者を入れられるか確認し、
                // 問題なければテントに救助者を入れて、カウントリセット
                currentRescuedCount = 0;
                Debug.Log(" ");
            }
        }
    }
}