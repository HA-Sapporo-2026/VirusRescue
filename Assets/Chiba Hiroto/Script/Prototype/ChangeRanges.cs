using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// 生存者の生成範囲を広げ、破壊されてよいテントの数を変える関数を持ったスクリプトです。
    /// </summary>
    public class ChangeRanges : SingletonMonoBehaviour<ChangeRanges>
    {
        public void SetRanges(int num)
        {
            RescueeManager.Instance.SetRangeCanSelect(num);
        }
    }
}