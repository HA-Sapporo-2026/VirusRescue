using UnityEngine;

namespace VirusRescue
{
    /// <summary>
    /// バリアの管理をするクラスです。
    /// </summary>
    /// <remarks>
    /// バリアはレベルが上がると消えていきます。
    /// </remarks>
    public class BarrierManager : SingletonMonoBehaviour<BarrierManager>
    {
        /// <summary>
        /// バリアがなくなるレベルの配列(低い方から入れていきます)
        /// </summary>
        [SerializeField] int[] levels;
        /// <summary>
        /// バリアの配列(なくなるレベルの低い方から入れていきます)
        /// </summary>
        [SerializeField] GameObject[] barriers;

        /// <summary>
        /// レベルを参照して当てはまるバリアを消す関数
        /// レベルアップの後に呼んでください
        /// </summary>
        /// <param name="level"></param>
        public void DisableBarrier(int level)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                if (level >= levels[i])
                {
                    barriers[i].SetActive(false);
                }
            }
        }
    }
}
