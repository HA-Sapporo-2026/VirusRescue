using UnityEngine;

    /// <summary>
    /// 実験用スクリプトです。プレイヤーに経験値を与えるときを想定して作っています。
    /// </summary>
public class ProtoStatus : MonoBehaviour
{
    [SerializeField] int experience;
    [SerializeField] int score;
    public void GetExperience(int experience)
    {
        this.experience += experience;
    }
}
