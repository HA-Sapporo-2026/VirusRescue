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
                    Debug.Log($"マップが解放されました。{UnLockCount}回目");
                    break;
                case 2:
                    Debug.Log($"マップが解放されました。{UnLockCount}回目");
                    break;
                case 3:
                    Debug.Log($"マップが解放されました。{UnLockCount}回目");
                    break;
                case 4:
                    Debug.Log($"マップが解放されました。{UnLockCount}回目");
                    break;
                case 5:
                    Debug.Log($"マップが解放されました。{UnLockCount}回目");
                    break;
                default:
                    Debug.Log($"マップが解放されました。{UnLockCount}回目");
                    break;
            }
        }
    }
}