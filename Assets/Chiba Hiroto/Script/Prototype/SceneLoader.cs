using System.Collections;
using Unity.VectorGraphics;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    public class SceneLoader : SingletonMonoBehaviour<SceneLoader>
    {
        [SerializeField] Canvas endCheckCanvas; // ゲームを終了するかどうかの確認用のキャンバスを指定するための変数
        [SerializeField] Canvas titleCheckCanvas; // タイトルに戻るかどうかの確認用のキャンバスを指定するための変数
        [SerializeField] float fadeTime; // フェード時間
        [SerializeField] Canvas fadeCanvas; // フェードイン・フェードアウトのキャンバスを指定するための変数
        [SerializeField] Image fade; // フェードイン・フェードアウトの画像を指定するための変数
        public void OnClickedEndGame()
        {
            StartCoroutine(FadeCoroutine(fadeTime));
            StartCoroutine(EndGameCoroutine("EndScene", fadeTime));
        }
        public IEnumerator EndGameCoroutine(string sceneName, float fadeTime)
        {
            yield return new WaitForSeconds(fadeTime); // 指定された時間待機
            UnityEditor.EditorApplication.isPlaying = false;
        }
        public void OnClickedLoadScene(string sceneName)
        {
            //StartCoroutine(FadeCoroutine(fadeTime));
            FadeOnLoad.Instance.FadeIn(fadeTime);
            StartCoroutine(LoadSceneCoroutine(sceneName, fadeTime));
        }
        public IEnumerator LoadSceneCoroutine(string sceneName, float fadeTime)
        {
            yield return new WaitForSeconds(fadeTime); // 指定された時間待機
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
        public IEnumerator FadeCoroutine(float fadeTime)
        {
            fadeCanvas.gameObject.SetActive(true);
            fade.color = new Color(0f, 0f, 0f ,fade.color.a - Time.deltaTime);
            yield return new WaitForSeconds(fadeTime);
        }
        public void EnableEndCheck()
        {
            endCheckCanvas.gameObject.SetActive(true);
        }
        public void DisableEndCheck()
        {
            endCheckCanvas.gameObject.SetActive(false);
        }
        public void EnableTitleCheck()
        {
            titleCheckCanvas.gameObject.SetActive(true);
        }
        public void DisableTitleCheck()
        {
            titleCheckCanvas.gameObject.SetActive(false);
        }
    }
}