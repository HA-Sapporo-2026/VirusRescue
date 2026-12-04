using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Trial: MonoBehaviour
{
    // お試し用スクリプト
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //gameObject.SetActive(false);
    }
}
