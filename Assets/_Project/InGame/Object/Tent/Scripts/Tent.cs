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

    // Update is called once per frame
    void Update()
    {
        rescueeGauge.maxValue = maxRescuee;
        rescueeGauge.value = rescueeInThis ;
        if(rescueeInThis <= 0)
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
                rescueeInThis = 0;
                // 救助完了 
                Debug.Log("要救助者が全員救助されました。");
            }
        }
    }
    public void PlusRescuee(int num)
    {
        rescueeInThis += num;
    }
    public void StartRescue()
    {
            timerToRescue = timePerARescuee * rescueeInThis;
        rescueeInThis = 0;
        isRescuing = true;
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
