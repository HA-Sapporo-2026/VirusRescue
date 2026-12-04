using System.Collections;
using Unity.VectorGraphics;
using UnityEditor.SearchService;
using UnityEngine;

namespace VirusRescue
{
    public class SceneLoader : SingletonMonoBehaviour<SceneLoader>
    {
        [SerializeField] Canvas endCheckCanvas; // ゲームを終了するかどうかの確認用のキャンバスを指定するための変数
        [SerializeField] Canvas titleCheckCanvas; // タイトルに戻るかどうかの確認用のキャンバスを指定するための変数
        [SerializeField] float fadeTime; // フェード時間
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
        public void OnClickedEndGame()
        {
            StartCoroutine(EndGameCoroutine("EndScene", fadeTime));
        }
        public IEnumerator LoadSceneCoroutine(string sceneName, float fadeTime)
        {
            yield return new WaitForSeconds(fadeTime); // 指定された時間待機
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
        public IEnumerator EndGameCoroutine(string sceneName, float fadeTime)
        {
            yield return new WaitForSeconds(fadeTime); // 指定された時間待機
            UnityEditor.EditorApplication.isPlaying = false;
        }
        public void OnClickedLoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneCoroutine(sceneName, fadeTime));
        }
        public void FadeOut()
        {

        }
    }
}