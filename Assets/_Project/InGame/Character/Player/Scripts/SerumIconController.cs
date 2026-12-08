using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    public class SerumIconController : MonoBehaviour
    {
        [SerializeField] VirusRescue.SerumController serumManager;
        // 完成度を表すSlider
        [SerializeField] Slider progressSlider;
        // 血清の画像
        [SerializeField] Image[] serumImages;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            progressSlider.maxValue = 1.0f;
            progressSlider.value = 0.0f;

            // 持っている血清分画像を表示、そうでない場合は非表示
            for (int i = 0; i < serumImages.Length; ++i)
            {
                if (i < serumManager.CurrentSerums)
                {
                    serumImages[i].gameObject.SetActive(true);
                    continue;
                }
                serumImages[i].gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 血清の完成度を表示する関数
        /// </summary>
        /// <param name="progress"></param>
        public void SetSerumProgress(float progress)
        {
            // Sliderを値に合わせて動かす
            progressSlider.value = (progress / 100.0f);
        }

        /// <summary>
        /// 血清が完成したら呼ばれる関数
        /// </summary>
        public void IncreaseSerumImage()
        {
            serumImages[serumManager.CurrentSerums - 1].gameObject.SetActive(true);
        }
        
        /// <summary>
        /// 血清を使用した時に呼ばれる関数
        /// </summary>
        public void DecreaseSerumImage()
        {
            serumImages[serumManager.CurrentSerums].gameObject.SetActive(false);
        }
    }
}