using UnityEngine;

public class AppearingBus : MonoBehaviour
{
    [SerializeField] GameObject bus;
    // バスの出現位置を調整するための高さの変数
    [SerializeField] float height = 10f;

    private void OnEnable()
    {
        // バスが出現したときに、バスのSEを再生する
        //SoundManager.Instance.PlaySE("BusSE");
        bus.transform.position = new Vector3(bus.transform.position.x, gameObject.transform.position.y + height, bus.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (bus.transform.position.y <= gameObject.transform.position.y )
        {
            Vector3 settingposition = new Vector3(bus.transform.position.x, gameObject.transform.position.y, bus.transform.position.z);
            bus.transform.position = settingposition;
            Rigidbody2D busRigidbody = bus.GetComponent<Rigidbody2D>();
            busRigidbody.gravityScale = 0;
            busRigidbody.linearVelocity = Vector2.zero;
            //// バスが出現したら、バスのSEを再生する
            //SoundManager.Instance.PlaySE("BusSE");
            //// バスのSEを再生したら、このスクリプトを無効化する
            //this.enabled = false;
        }
    }
}
