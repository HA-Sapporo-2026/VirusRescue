using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static System.TimeZoneInfo;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartFade()
    {
        if (fade != null)
        {
            Debug.Log("フェード開始");
            fade.FadeIn(fadeTime);
            Debug.Log("フェード遷移開始");
            Invoke(nameof(StartTransition), fadeTime);
            Debug.Log("フェード完了");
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
