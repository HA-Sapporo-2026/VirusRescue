using Unity.VisualScripting;
using UnityEngine;
using VirusRescue;

public class Infection : MonoBehaviour
{
    // 時間経過ダメージのタイマー変数
    [SerializeField] float timer = 0f;
    [SerializeField] float time = 0f;
    // 時間経過ダメージの値を設定する変数
    [SerializeField] float infectionDamage = 0.5f;
    [SerializeField] Health health;
    private IDamageable damageable;
    private void Awake()
    {
        damageable = GetComponent<IDamageable>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = time;
        health = gameObject.GetComponent<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        // 時間経過ダメージの処理
        if (timer <= 0)
        {
            // 一定時間が経過したので経過ダメージを与える
            if (TryGetComponent(out IDamageable damageable))
            {
                // ダメージを与える
                damageable.TakeDamage(infectionDamage);
            }
            timer += time;
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }
}
