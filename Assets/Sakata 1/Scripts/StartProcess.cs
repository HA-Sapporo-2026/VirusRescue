using UnityEngine;
using UnityEngine.SceneManagement;

public class StartProcess : MonoBehaviour
{
    Fade fade;

    [SerializeField] string StartSceneName;
    [SerializeField] float fadeTime;
    
    public int FadeTime
    {
        get { return (int)fadeTime; }
    }
    [SerializeField] float transitionTime;

    void Start()
    {
        fade = FindAnyObjectByType<Fade>();
    }

    public void StartFade()
    {
        Debug.Log("3");
        if (fade != null)
        {
            Debug.Log("フェード開始");
            fade.FadeIn(fadeTime);
            Debug.Log("フェード遷移開始");
            Invoke(nameof(StartTransition), fadeTime);
            Debug.Log("フェード完了");
        } else
        {
            Debug.Log("フェードが見つかりません");
        }
    }

    void StartTransition()
    {
        if (fade != null)
        {
            Invoke(nameof(SceneTransitionToStart), transitionTime);
        }
    }
    void SceneTransitionToStart()
    {
        SceneManager.LoadScene(/*StartSceneName*/"Chiba Hiroto");
    }
}
