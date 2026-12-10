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
                if(currentRescuedCount < rescuedCount)
                {
                    ++currentRescuedCount;
                    collision.gameObject.SetActive(false);
                    Debug.Log($"現在助けた救助者数:{currentRescuedCount}");
                }
            }

            // 触れたのがテントなら
            if(collision.TryGetComponent<Tent>(out Tent tent))
            {
                // ここにテントに救助者を入れられるか確認し、
                // 問題なければテントに救助者を入れて、カウントリセット
                currentRescuedCount = 0;
            }
        }
    }
}