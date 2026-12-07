using UnityEngine;
using UnityEngine.UI;
using VirusRescue;

namespace VirusRescue
{
    public class FadeOnLoad : SingletonMonoBehaviour<FadeOnLoad>
    {
        float timer;
        [SerializeField] float time;
        [SerializeField] string loadSceneName;
        [SerializeField] Image fadeImage;
        void Update()
        {
			if(timer > 0)
			{
				timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    Load(loadSceneName);
                }
			}
        }
        public void Load(string sceneName)
        {
            if (sceneName == "End")
                SceneLoader.Instance.OnClickedEndGame();
            else
                SceneLoader.Instance.OnClickedLoadScene(sceneName);
        }
	}
}