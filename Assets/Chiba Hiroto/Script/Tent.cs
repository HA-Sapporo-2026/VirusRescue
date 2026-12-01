using UnityEngine;
using UnityEngine.UI;

public class Tent : MonoBehaviour
{
    [SerializeField] Slider rescueeGauge;

    // テントの中の要救助者の人数
    [SerializeField] int rescueeInThis;
    // テントの中に避難できる要救助者の最大人数
    [SerializeField] int maxRescuee;

    // Update is called once per frame
    void Update()
    {
        rescueeGauge.maxValue = maxRescuee;
        rescueeGauge.value = rescueeInThis ;
        if(rescueeInThis <= 0)
        {
            rescueeGauge.gameObject.SetActive(false);
        }
        else
        {
            rescueeGauge.gameObject.SetActive(true);
        }
    }
    public void PlusRescuee(int num)
    {
        rescueeInThis += num;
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
