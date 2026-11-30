using System.Net;
using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{

    public InputAction PauseButton;

    public GameObject[] pauseObj;
    public GameObject level;
    public bool Paused;
    public GameObject mainSelect;
    public string TitleSceneName;
    public Select[] selects;
    public static Pause Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PauseButton.Enable();
        ChangeSelect(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Paused)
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
            }
            //screen.SetActive(false);
            level.SetActive(false);
            Time.timeScale = 1.0f;
        }



        //if (PauseButton.IsPressed())
        //{
            if (PauseButton.WasPressedThisFrame()) { 
            
            if (Paused)
            {
                Paused = false;
                return;
            }
            if (!Paused)
            {
                Paused = true;
                return;
            }}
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
