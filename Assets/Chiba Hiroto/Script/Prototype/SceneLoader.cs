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
        [SerializeField] string nextScene; // フェードイン・フェードアウトのキャンバスを指定するための変数
        private void Start()
        {
            FadeOnLoad.Instance.FadeIn(fadeTime);
        }
        public void OnClickedEndGame()
        {
            FadeOnLoad.Instance.FadeOut(fadeTime, "End");
            StartCoroutine(EndGameCoroutine("End", fadeTime));
        }
        public IEnumerator EndGameCoroutine(string sceneName, float fadeTime)
        {
            yield return new WaitForSeconds(fadeTime); // 指定された時間待機
            UnityEditor.EditorApplication.isPlaying = false;
        }
        public void OnClickedLoadScene(string sceneName)
        {
            FadeOnLoad.Instance.FadeOut(fadeTime, nextScene);
            StartCoroutine(LoadSceneCoroutine(sceneName, fadeTime));
        }
        public IEnumerator LoadSceneCoroutine(string sceneName, float fadeTime)
        {
            yield return new WaitForSeconds(fadeTime); // 指定された時間待機
            if (sceneName == "End")
                UnityEditor.EditorApplication.isPlaying = false;
            else
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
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