using System.Net;
using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{

    [SerializeField] InputAction PauseButton;

    [SerializeField] GameObject[] pauseObj;
    [SerializeField] GameObject level;
    [SerializeField] bool paused = false;
    public bool Paused
    {
        get { return paused; }
        set { paused = value; }
    }
    [SerializeField] GameObject mainSelect;
    [SerializeField] string titleSceneName;
    public string TitleSceneName
    {
        get { return titleSceneName; }
        //set { titleSceneName = value; }
    }
    // 0: メイン画面
    // 1: リスタート確認画面
    // 2: タイトル移動確認画面
    [SerializeField] Select[] selects;
    NoEndReqObj noEndReq;
    public static Pause Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        noEndReq = FindAnyObjectByType<NoEndReqObj>();
    }

    void Start()
    {
        PauseButton.Enable();
        ChangeSelect(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (paused)
        {
            // ポーズされていたら
            // ポーズ画面を表示
            if (pauseObj != null)
            {
                for (int j = 0; j < pauseObj.Length; j++)
                {
                    if (pauseObj[j] != null)
                        pauseObj[j].SetActive(true);
                }
            }
            //screen.SetActive(true);
            // レベルを左上に表示
            level.SetActive(true);
            // 時を止める
            Time.timeScale = 0.0f;
        }
        else
        {
            // ポーズされていなかったら
            if (pauseObj != null)
            {
                for (int j = 0; j < pauseObj.Length; j++)
                {
                    if (pauseObj[j] != null)
                        pauseObj[j].SetActive(false);
                }
                for (int i = 0; i < noEndReq.EndRequestObj.Length; i++)
                {
                    if (noEndReq.EndRequestObj[i] != null)
                    {
                        noEndReq.EndRequestObj[i].SetActive(false);
                    }
                }
                ChangeSelect(0);
                if (noEndReq != null)
                {
                    noEndReq.EndRequest(false);
                }
            }
            //screen.SetActive(false);
            level.SetActive(false);
            Time.timeScale = 1.0f;
        }


        //if (PauseButton.IsPressed())
        //{
        if (PauseButton.WasPressedThisFrame())
        {

            if (paused)
            {
                paused = false;
                return;
            }
            if (!paused)
            {
                paused = true;
                return;
            }
        }
        //}
    }
    public void ChangeSelect(int index)
    {
        if (selects == null)
            return;

        for (int i = 0; i < selects.Length; i++)
        {
            if (selects[i] != null)
            {
                selects[i].gameObject.SetActive(false);
                selects[i].enabled = false;
            }
        }

        if (index >= 0 && index < selects.Length)
        {
            if (selects[index] != null)
            {
                selects[index].gameObject.SetActive(true);
                selects[index].enabled = true;
                selects[index].ResetSelection();
            }
        }
    }
}