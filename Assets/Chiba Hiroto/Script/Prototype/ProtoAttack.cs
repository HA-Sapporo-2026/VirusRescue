using UnityEngine;
using VirusRescue;

public class ProtoAttack : MonoBehaviour
{
    // 実験用攻撃スクリプト。実装しません。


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
        //Damage damage = collision.GetComponent<Damage>();
        //if (damage != null)
        //{
        //    Health targetHP = collision.GetComponent<Health>();
        //    if (targetHP != null)
        //    {
        //        //Health.CharaType targetType = Health.CharaType.notHuman;
        //        //targetHP.GetType(targetType);
        //        if (targetHP.GetType() != Health.CharaType.zombie)
        //        {
        //            damage.Hurt(targetHP, 70f);
        //        }
        //    }
        //}
    }
}
