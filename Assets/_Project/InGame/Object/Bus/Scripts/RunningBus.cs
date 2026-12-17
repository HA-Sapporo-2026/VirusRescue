using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    /// <summary>
    /// バスが救助要請イベントを終えて逃げていくアニメーション。
    /// イベント成功時に有効化します。
    /// </summary>
    public class RunningBus : MonoBehaviour
    {
        [SerializeField] Rigidbody2D rigidbody;
        /// <summary>
        /// バスの加速度を設定する
        /// </summary>
        [SerializeField] float accelerator;
        /// <summary>
        /// バスが透けて消えていく早さ
        /// </summary>
        [SerializeField] float beingInvisible;
        [SerializeField] SpriteRenderer busRenderer;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void OnEnable()
        {
            rigidbody.linearVelocity = Vector2.zero;
            busRenderer.color = Color.white;
        }

        // Update is called once per frame
        void Update()
        {
            rigidbody.linearVelocity += new Vector2(accelerator, 0);
            Color color = busRenderer.color;
            color.a -= beingInvisible;
            busRenderer.color = color;
            if (busRenderer.color.a <= 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}