using UnityEngine;
using UnityEngine.UI;

public class Tent : MonoBehaviour
{
    [SerializeField] Slider rescueeGauge;

    // テントの中の要救助者の人数
    [SerializeField] int rescueeInThis;
    // テントの中に避難できる要救助者の最大人数
    [SerializeField] int maxRescuee;
    // 要救助者がバスに乗り込むためのタイマー変数
    [SerializeField] float timerToRescue = 0f;
    // 要救助者1人分のタイマーの値を設定する変数
    [SerializeField] float timePerARescuee = 3.0f;
    [SerializeField] bool isRescuing = false;
    /// <summary>
    /// インタラクトボタンをわかりやすくするため、
    /// UIを点滅させボタン・キーを伝えます。
    /// </summary>
    [SerializeField] GameObject interactTutorial;
    // UIを点滅させるためのタイマー変数
    [SerializeField] float flashTimer = 0f;
    //  UIを点滅させるタイマーの値を設定する変数
    [SerializeField] float flashTime = 0.4f;
    // UIが点滅中かを示す変数
    [SerializeField] bool flashIsOn = false;

    void Start()
    {
        rescueeInThis = 0;
        rescueeGauge.maxValue = maxRescuee;
        rescueeGauge.value = rescueeInThis;
        interactTutorial.SetActive(false);
        flashIsOn = false;
    }
    /// <summary>
    /// Is Triggerの当たり判定にプレイヤーが触れたら、
    /// タイマーを作動させるため、flashIsOnをtrueにします。
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            interactTutorial.SetActive(true);
            flashIsOn = true;
            flashTimer = 0f;
        }

    }
    /// <summary>
    /// プレイヤーが出ていったら、インタラクトボタンの
    /// チュートリアルを非アクティブにします。
    /// </summary>
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            interactTutorial.SetActive(false);
            flashIsOn = false;
            flashTimer = 0f;
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (flashIsOn)
        {
            // プレイヤーが触れている間、インタラクトボタンのチュートリアルを点滅させます。
            flashTimer += Time.deltaTime;
            if (flashTimer >= flashTime)
            {
                interactTutorial.SetActive(!interactTutorial.activeInHierarchy);
                flashTimer = 0f;
            }
        }
        if (rescueeInThis <= 0)
        {
            rescueeGauge.gameObject.SetActive(false);
            isRescuing = false;
        }
        else
        {
            rescueeGauge.gameObject.SetActive(true);
        }
        if(isRescuing)
        {
            Debug.Log("要救助者が救助中です。残り時間: " + timerToRescue + "秒");
        }
        if (timerToRescue > 0)
        {
            timerToRescue -= Time.deltaTime;
            if(timerToRescue <= 0)
            {
                // 救助完了 
                Debug.Log("要救助者が全員救助されました。");
                // プレイヤーに経験値を与える処理
            }
        }
    }
    /// <summary>
    /// 引数の分、テントに要救助者を避難させます。
    /// </summary>
    /// <param name="num"></param>
    public void PlusRescuee(int num)
    {
        if (!isRescuing)
        {
            rescueeInThis += num;
            rescueeGauge.value = rescueeInThis;
        }
    }
    /// <summary>
    /// バスを呼び出し、救助開始させる関数です。
    /// </summary>
    public void StartRescue()
    {
        if (!isRescuing && rescueeInThis > 0)
        {
            timerToRescue = timePerARescuee * rescueeInThis;
            rescueeInThis = 0;
            isRescuing = true;
        }
    }
    public int GetRescueeCount()
    {
        return rescueeInThis;
    }
    public int GetMaxRescuee()
    {
        return maxRescuee;
    }
}
