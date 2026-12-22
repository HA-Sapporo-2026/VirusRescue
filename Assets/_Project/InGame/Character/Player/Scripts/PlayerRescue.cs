using UnityEngine;
using UnityEngine.InputSystem;

namespace VirusRescue
{
    [RequireComponent (typeof (VirusRescue.PlayerStatus))] 
    
    public class PlayerRescue : MonoBehaviour
    {
        // 一度に助けられる生存者
        [SerializeField] int rescuedCount = 5;
        [SerializeField] InputActionReference interactActionRef;
        [SerializeField] int oneRescueExperience = 200;
        Tent currentTent;
        VirusRescue.PlayerStatus playerStatus;
        // 今助けている生存者(プレイヤーが触れた生存者)
        int currentRescuedCount = 0;
        bool canRescue = false;

        private void Awake()
        {
            playerStatus = GetComponent<VirusRescue.PlayerStatus>();  
        }
        private void OnEnable()
        {
            interactActionRef.action.Enable();
        }

        private void OnDisable()
        {
            interactActionRef.action.Disable();
        }

        void Update()
        {
            // ボタンが押された、フラグがtrue、テントの近くにいる、
            // この３つ全て満たした時に救助イベントを発生させる
            if(interactActionRef.action.WasPressedThisFrame() && 
                canRescue && currentTent != null)
            {
                if (currentTent.IsRescuing)
                    return;

                Debug.Log("StartRescue");
                RescueRequestManager.Instance.OnRequested(currentTent);
                //currentTent.StartRescue();
            }

        }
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
                    Debug.Log($"助けている人数:{currentRescuedCount}");
                }
            }

            // 触れたのがテントなら
            if(collision.TryGetComponent<Tent>(out Tent tent))
            {
                if(tent.IsRescuing)
                {
                    return;
                }
                // ここにテントに救助者を入れられるか確認し、
                // 問題なければテントに救助者を入れて、カウントリセット
                canRescue = true;
                currentTent = tent;
                tent.PlusRescuee(currentRescuedCount);
                // 経験値を入れる
                playerStatus.IncreaseExperience(currentRescuedCount * oneRescueExperience);
                Debug.Log(playerStatus.Level);
                currentRescuedCount = 0;
                Debug.Log($"助けている人数:{currentRescuedCount}");
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.TryGetComponent<Tent>(out Tent tent))
            {
                if (tent.IsRescuing)
                {
                    return;
                }

                canRescue = false;
                currentTent = null;
            }
        }
    }
}