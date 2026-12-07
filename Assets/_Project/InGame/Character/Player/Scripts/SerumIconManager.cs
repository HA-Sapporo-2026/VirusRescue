using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    public class SerumIconManager : MonoBehaviour
    {
        [SerializeField] VirusRescue.SerumManager serumManager;
        // 完成度を表すSlider
        [SerializeField] Slider progressSlider;
        // 血清の画像
        [SerializeField] Image[] serumImages;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            progressSlider.maxValue = 1.0f;
            progressSlider.value = 0.0f;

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

        public void SetSerumProgress(float progress)
        {
            progressSlider.value = (progress / 100.0f);
        }

        public void IncreaseSerumImage()
        {
            serumImages[serumManager.CurrentSerums - 1].gameObject.SetActive(true);
        }

        public void DecreaseSerumImage()
        {
            serumImages[serumManager.CurrentSerums].gameObject.SetActive(false);
        }
    }
}