using UnityEngine;

namespace VirusRescue
{
    public class AppearingBus : MonoBehaviour
    {
        [SerializeField] GameObject bus;
        // バスの出現位置を調整するための高さの変数
        [SerializeField] float height = 10f;
        // バスのバウンド高度を調整するための高さの変数
        [SerializeField] float bounceHeight = 0.1f;
        // バスが地面についたかどうかを記憶するための変数
        [SerializeField] bool isOnGround = false;
        [SerializeField] Rigidbody2D rigidbody;
        [SerializeField] Collider2D collider;
        [SerializeField] float weight;

        private void OnEnable()
        {
            rigidbody = bus.GetComponent<Rigidbody2D>();
            collider = bus.GetComponent<Collider2D>();
            rigidbody.gravityScale = weight;
            rigidbody.bodyType = RigidbodyType2D.Dynamic;
            collider.enabled = false;
            // バスが出現したときに、バスのSEを再生する
            //SoundManager.Instance.PlaySE("BusSE");
            isOnGround = false;
            bus.transform.position = new Vector3(bus.transform.position.x, gameObject.transform.position.y + height, bus.transform.position.z);
        }

        // Update is called once per frame
        void Update()
        {
            if (bus.transform.position.y <= gameObject.transform.position.y )
            {
                if(!isOnGround)
                {
                    isOnGround = true;
                    // バスが地面についたときに、バスのSEを再生する
                    //SoundManager.Instance.PlaySE("BusSE");
                    rigidbody.linearVelocity *= -bounceHeight;
                    // 落ちて止まる地点より少しだけ高くする
                    bus.transform.position = new Vector3(bus.transform.position.x, gameObject.transform.position.y+bounceHeight, bus.transform.position.z);
                    return;
                }
                else
                {
                    Vector3 settingposition = new Vector3(bus.transform.position.x, gameObject.transform.position.y, bus.transform.position.z);
                    bus.transform.position = settingposition;
                    rigidbody.gravityScale = 0;
                    rigidbody.linearVelocity = Vector2.zero;
                    rigidbody.bodyType = RigidbodyType2D.Static;
                    collider.enabled = true;
                    
                }
            }
        }
    }
}