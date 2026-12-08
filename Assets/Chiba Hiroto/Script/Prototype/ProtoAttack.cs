using System;
using UnityEngine;
using VirusRescue;

public class ProtoAttack : MonoBehaviour
{
    // 実験用攻撃スクリプト。実装しません。
    [SerializeField] float damage = 70f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IDamageable damageable))
        {
            Debug.Log("あたったよ");
            // ダメージを与える
            damageable.TakeDamage(damage);
        }
    }
}
