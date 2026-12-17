using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    TitleManager titleManager;
    Pause pauseManager;
    ResultManager resultManager;
    Fade fade;
    NoEndReqObj noEndReq;
    StartProcess startProcess;


    void Awake()
    {
        titleManager = FindAnyObjectByType<TitleManager>();
        pauseManager = FindAnyObjectByType<Pause>();
        resultManager = FindAnyObjectByType<ResultManager>();
        noEndReq = FindAnyObjectByType<NoEndReqObj>();
        startProcess = FindAnyObjectByType<StartProcess>();
    }


    // =========================
    // TitleScene
    // =========================

    // START
    public void TitleStart()
    {
        StartRequest();
    }

    // END確認画面を表示
    public void TitleEndRequest()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(true, 0);
        }
        if (titleManager != null)
        {
            titleManager.ChangeSelect(1);
        }
    }

    // END確認 → YES
    public void TitleEndYes()
    {
        SceneTransition(null);
    }

    // END確認 → NO
    public void TitleEndNo()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(false);
        }
        if (titleManager != null)
        {
            titleManager.ChangeSelect(0);
        }
    }


    // =========================
    // PauseScene
    // =========================

    public void PauseContinue()
    {
        pauseManager.Paused = false;
    }
    // リスタート確認画面を表示
    public void PauseRestartRequest()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(true, 0);
        }
        if (pauseManager != null)
        {
            pauseManager.ChangeSelect(1);
        }
    }

    // リスタート確認 → YES
    public void PauseRestartYes()
    {
        StartRequest();
    }

    // リスタート確認 → NO
    public void PauseRestartNo()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(false);
        }
        if (pauseManager != null)
        {
            pauseManager.ChangeSelect(0);
        }
    }

    public void PauseTitleRequest()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(true, 1);
        }
        if (pauseManager != null)
        {
            pauseManager.ChangeSelect(2);
        }
    }

    public void PauseTitleYes()
    {
        SceneTransition(pauseManager.TitleSceneName);
    }

    // タイトルへ戻る確認 → NO
    public void PauseTitleNo()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(false);
        }
        if (pauseManager != null)
        {
            pauseManager.ChangeSelect(0);
        }
    }


    // =========================
    // ResultScene
    // =========================

    // タイトルへ戻る確認画面
    public void ResultTitleRequest()
    {
        if (noEndReq != null)
        {
            noEndReq.EndRequest(true, 0);
        }
        if (resultManager != null)
        {
            resultManager.ChangeSelect(1);
        }
    }

    // タイトルへ戻る → YES
    public void ResultTitleYes()
    {
        if (fade != null && startProcess != null)
        {
            fade.FadeIn(startProcess.FadeTime); 
        }

        SceneTransition("TitleScene");
    }

    // タイトルへ戻る → NO
    public void ResultTitleNo()
    {
        if (resultManager != null)
        {
            resultManager.ChangeSelect(0);
        }
    }


    // =========================
    // 共通
    // =========================

    void SceneTransition(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }


    // START処理
    void StartRequest()
    {
        Debug.Log("1");
        if (startProcess != null)
        {
            Debug.Log("2");
            startProcess.StartFade();
        }
        else
        {
            Debug.Log("startProcessが見つかりません");
        }
    }
}