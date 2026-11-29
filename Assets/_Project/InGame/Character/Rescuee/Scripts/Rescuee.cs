using UnityEngine;

namespace VirusRescue
{
    public class Rescuee : MonoBehaviour
    {
        [SerializeField] float callTimer = 0;
        
        [SerializeField] float callTime = 5;
        // 要救助者の種類
        public int variant;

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
    }
}