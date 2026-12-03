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
        public void ShowEffect(Vector3 swordPosition,Vector3 enemyPosition)
        {
            // オブジェクトプールから、非表示になっているものを探して、
            // 見つけたら敵の位置にエフェクトを表示する
            for(int i = 0; i < maxEffects; i++)
            {
                if (slashEffects[i].gameObject.activeSelf)
                    continue;

                // 生成場所は敵の位置
                slashEffects[i].transform.position = enemyPosition;

                // 敵の位置と、剣の位置を使って方向を取る
                // Rotationでエフェクトの角度を調整する
                // (なぜか-110すると丁度良くなったので一時的に書いてる)
                Vector2 direction = (enemyPosition - swordPosition).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                slashEffects[i].transform.rotation = Quaternion.Euler(0, 0, angle - 110);

                // オブジェクトを表示してbreak
                slashEffects[i].gameObject.SetActive(true);
                break;
            }
        }
    }
}