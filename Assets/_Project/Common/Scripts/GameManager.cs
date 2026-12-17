using UnityEngine;

namespace VirusRescue
{
    public class GameManager : SingletonMonoBehaviour<GameManager>
    {
        // 今どのくらいマップが解放されているか
        public int UnLockCount { get; private set; } = 0;

        /// <summary>
        /// マップの解放レベルを上げる関数
        /// </summary>
        public void IncreaseUnLockCount()
        {
            UnLockCount++;

            OnUnLockCountChanged();
        }

        // 解放レベルに応じてコライダーを変更するための関数
        void OnUnLockCountChanged()
        {
            switch (UnLockCount)
            {
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    break;
                default:
                    Debug.Log("解放レベルに該当しない値が入っています");
                    break;
            }
        }
    }
}