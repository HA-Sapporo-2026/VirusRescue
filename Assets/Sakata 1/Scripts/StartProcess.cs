using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartProcess : MonoBehaviour
{
    Fade fade;

    [SerializeField] string startSceneName;
    [SerializeField] string titleSceneName;
    [SerializeField] float fadeTime;
    public float FadeTime
    {
        get { return fadeTime; }
    }
    [SerializeField] float transitionTime;

    void Start()
    {
        fade = FindAnyObjectByType<Fade>();
    }

    public void StartFade()
    {
        if (fade != null)
        {
            Debug.Log("フェード開始");
            fade.FadeIn(fadeTime, SceneTransitionToStart);
            Debug.Log("フェード遷移開始");
            Debug.Log("フェード完了");
        } else
        {
            Debug.Log("フェードが見つかりません");
        }
    }

    void SceneTransitionToStart()
    {
        SceneManager.LoadScene(startSceneName);
    }
    public void TitleFade()
    {
        if (fade != null)
        {
            Debug.Log("フェード開始");
            fade.FadeIn(fadeTime, SceneTransitionToTitle);
            Debug.Log("フェード遷移開始");
            Debug.Log("フェード完了");
        }
        else
        {
            Debug.Log("フェードが見つかりません");
        }
    }
    void SceneTransitionToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }
}
