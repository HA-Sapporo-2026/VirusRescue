using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Trial: MonoBehaviour
{
    [SerializeField] VirusRescue.SerumController serumManager;
    // お試し用スクリプト
    private void OnTriggerEnter2D(Collider2D collision)
    {
        serumManager.CreateSerum(5);
    }
}
