using UnityEditor;
using UnityEngine;

namespace VirusRescue
{
    public class SlashEffect : MonoBehaviour
    {
        void HideEffect()
        {
            // エフェクトオブジェクトを非表示にする
            gameObject.SetActive(false);
        }
    }
}