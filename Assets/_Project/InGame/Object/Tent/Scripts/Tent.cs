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
    public bool IsRescuing { get; private set; }
    // ゲージの画像を入れておく変数
    [SerializeField] Image gaugeImage;
    // ゲージ背景の画像を入れておく変数
    [SerializeField] Image backGroundImage;
    // 中に要救助者が入っているときのゲージの色を設定する変数
    [SerializeField] Color escortingGaugeColor;
    // 救助要請イベント中のゲージの色を設定する変数
    [SerializeField] Color rescuingGaugeColor;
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
    public bool FlashIsOn { get; private set; }
    // バスの出現アニメーションを制御するための変数
    //[SerializeField] GameObject appearingBus;
    void Start()
    {
        rescueeInThis = 0;
        rescueeGauge.maxValue = maxRescuee;
        rescueeGauge.value = rescueeInThis;
        rescueeGauge.gameObject.SetActive(false);
        interactTutorial.SetActive(false);
        FlashIsOn = false;
        IsRescuing = false;
        gaugeImage.color = escortingGaugeColor;
        backGroundImage.color = rescuingGaugeColor;
    }
    /// <summary>
    /// Is Triggerの当たり判定にプレイヤーが触れたら、
    /// タイマーを作動させるため、flashIsOnをtrueにします。
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //interactTutorial.SetActive(true);
            FlashIsOn = true;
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
            FlashIsOn = false;
            flashTimer = 0f;
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (FlashIsOn && rescueeInThis >0)
        {
            // プレイヤーが触れている間、インタラクトボタンのチュートリアルを点滅させます。
            flashTimer += Time.deltaTime;
            if (flashTimer >= flashTime)
            {
                interactTutorial.SetActive(!interactTutorial.activeInHierarchy);
                flashTimer = 0f;
            }
        }
    }
    /// <summary>
    /// 引数の分、テントに要救助者を避難させます。
    /// </summary>
    /// <param name="num"></param>
    public void PlusRescuee(int num)
    {
        rescueeInThis += num;
        rescueeGauge.value = rescueeInThis;
        rescueeGauge.gameObject.SetActive(true);
    }
    /// <summary>
    /// バスを呼び出し、救助開始させる関数です。
    /// </summary>
    public void StartRescue()
    {
        interactTutorial.SetActive(false);
        IsRescuing = true;
        rescueeInThis = 0;
    }
    public void EndRescue()
    {
        IsRescuing = false;
        rescueeGauge.gameObject.SetActive(false);
    }
    public int GetRescueeCount()
    {
        return rescueeInThis;
    }
    public int GetMaxRescuee()
    {
        return maxRescuee;
    }
    public Slider GetGauge()
    {
        return rescueeGauge;
    }
}
