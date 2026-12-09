using UnityEngine;
using UnityEngine.InputSystem;

public class CallingBus : MonoBehaviour
{
    // バスを呼ぶ関数を呼び出すためのスクリプトです。実装しません。   
    [SerializeField] InputAction interact;
    [SerializeField] Tent tent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interact.Enable();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<Tent>(out tent))
        tent = collision.GetComponent<Tent>();
    }

    // Update is called once per frame
    void Update()
    {
         if (interact.WasPressedThisFrame())
         {
            Debug.Log("バスを呼ぶボタンが押されました。");
            VirusRescue.RescueRequestManager.Instance.OnRequested(tent);
         }
    }
}
