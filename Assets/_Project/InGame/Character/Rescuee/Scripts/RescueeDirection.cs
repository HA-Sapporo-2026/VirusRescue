using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// こちらが要救助者を表示するためのマークです。これがプレイヤーの周りに表示され、
    /// 要救助者がいる方向を示します。
    /// </summary>
    public class RescueeDirection : MonoBehaviour
    {
        [SerializeField] GameObject targetHuman;

        [SerializeField] bool isTarget = false;

        [SerializeField] GameObject player;

        [SerializeField] Vector2 direction;

        // カメラ外の表示されてよい要救助者の距離
        [SerializeField] float displayRange = 20f;

        [SerializeField] float displayDistance = 10;
        [SerializeField] SpriteRenderer spriteRenderer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            player = GameObject.FindWithTag("Player");

        }
        /// <summary>
        /// 非アクティブになったら、リセットする。
        /// </summary>
        void OnDisable()
        {
            targetHuman = null;
            isTarget = false;
        }
        // Update is called once per frame
        void Update()
        {
            if (!targetHuman.activeInHierarchy)
            {
                gameObject.SetActive(false);
            }
            if (!isTarget)
            {
                RescueeDirectionManager.Instance.GetTarget();
            }
            if (targetHuman == null || player == null) return;
            // ここで一定距離離れたら表示を消したい
            if (Vector3.Distance(targetHuman.transform.position, player.transform.position) > displayRange)
            {
                spriteRenderer.enabled = false;
            }
            else
            {
                spriteRenderer.enabled = true;
            }
            direction = (targetHuman.transform.position - player.transform.position);
            direction = direction.normalized * displayDistance;

            transform.position = direction + (Vector2)player.transform.position;
        }
        /// <summary>
        /// 方角を示すターゲットを指定する関数。
        /// </summary>
        /// <param name="human"></param>
        public void SetTarget(GameObject human)
        {
            targetHuman = human;
            isTarget = true;
        }
    }
}