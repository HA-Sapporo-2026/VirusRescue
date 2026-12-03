using Unity.VisualScripting;
using UnityEngine;

namespace VirusRescue
{
    public class EffectManager : MonoBehaviour
    {
        [SerializeField] VirusRescue.SlashEffect slashEffectPrefab;
        [SerializeField] int maxEffects = 10;
        VirusRescue.SlashEffect[] slashEffects;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // オブジェクトプールの作成
            slashEffects = new VirusRescue .SlashEffect[maxEffects];

            for(int i = 0; i < maxEffects; i++)
            {
                slashEffects[i] = Instantiate(slashEffectPrefab);

                slashEffects[i].gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 敵を攻撃させたときのエフェクトを表示させる関数
        /// </summary>
        /// <param name="enemyPosition"></param>
        public void ShowEffect(Vector3 enemyPosition)
        {
            // オブジェクトプールから、非表示になっているものを探して、
            // 見つけたら敵の位置にエフェクトを表示する
            for(int i = 0; i < maxEffects; i++)
            {
                if (slashEffects[i].gameObject.activeSelf)
                    continue;

                slashEffects[i].transform.position = enemyPosition;
                slashEffects[i].gameObject.SetActive(true);
                break;
            }
        }
    }
}