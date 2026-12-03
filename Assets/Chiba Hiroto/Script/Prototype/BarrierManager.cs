using UnityEngine;

public class BarrierManager : SingletonMonoBehaviour<BarrierManager>
{
    /// <summary>
    /// バリアがなくなるレベルの配列(低い方から入れていきます)
    /// </summary>
    [SerializeField] int[] levels;
}
