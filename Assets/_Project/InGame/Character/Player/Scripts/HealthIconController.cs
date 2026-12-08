using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    public class HealthIconController : MonoBehaviour
    {
        [SerializeField] VirusRescue.PlayerHealth playerHealth;
        [SerializeField] Image healthImage;
        [SerializeField] Sprite[] sprites;
        [SerializeField] TextMeshProUGUI healthText;

        void Start()
        {
            if(sprites.Length != 6)
            {
                Debug.LogError("HP用のスプライトは6枚必要です。");
            }

            UpdateHealthUI();
        }

        void Update()
        {
            UpdateHealthUI();
        }
        // HPの値に合わせて画像と文字の表示を更新する関数
        public void UpdateHealthUI()
        {
            healthText.text = playerHealth.Current.ToString();

            // それぞれ対応した画像に変更する
            // HPが10を下回ったら、
            if (playerHealth.Current <= 10.0f)
            {
                healthImage.sprite = sprites[5];
            }
            // HPが20以下になったら、
            else if (playerHealth.Current <= 20.0f)
            {
                healthImage.sprite = sprites[4];
            }
            // HPが40以下になったら、
            else if (playerHealth.Current <= 40.0f)
            {
                healthImage.sprite = sprites[3];
            }
            // HPが60以下になったら、
            else if (playerHealth.Current <= 60.0f)
            {
                healthImage.sprite = sprites[2];
            }
            // HPが80以下になったら、
            else if (playerHealth.Current <= 80.0f)
            {
                healthImage.sprite = sprites[1];
            }
            // それ以上なら
            else
            {
                healthImage.sprite = sprites[0];
            }
        }
    }
}