using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static System.TimeZoneInfo;

public class StartProcess : MonoBehaviour
{
    Fade fade;

    public string StartSceneName;

    public float fadeTime;
    public float transitionTime;

    void Start()
    {
        fade = FindAnyObjectByType<Fade>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartFade()
    {
        if (fade != null)
        {
            Debug.Log("Starting fade process.");
            fade.FadeIn(fadeTime);
            Debug.Log("fade transition started.");
            Invoke(nameof(StartTransition), fadeTime);
            Debug.Log("fade done.");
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
