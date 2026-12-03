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

        private void OnEnable()
        {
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
                    Rigidbody2D rigidbody = bus.GetComponent<Rigidbody2D>();
                    rigidbody.linearVelocity *= -bounceHeight;
                    // 落ちて止まる地点より少しだけ高くする
                    bus.transform.position = new Vector3(bus.transform.position.x, gameObject.transform.position.y+bounceHeight, bus.transform.position.z);
                    return;
                }
                else
                {
                    Vector3 settingposition = new Vector3(bus.transform.position.x, gameObject.transform.position.y, bus.transform.position.z);
                    bus.transform.position = settingposition;
                    Rigidbody2D busRigidbody = bus.GetComponent<Rigidbody2D>();
                    busRigidbody.gravityScale = 0;
                    busRigidbody.linearVelocity = Vector2.zero;
                }
            }
        }
    }
}