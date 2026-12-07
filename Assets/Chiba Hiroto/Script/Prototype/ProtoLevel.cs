using UnityEngine;

public class ProtoLevel : MonoBehaviour
{
    [SerializeField] int level = 1;

    private void OnEnable()
    {
        //VirusRescue.BarrierManager.Instance.DisableBarrier(level);
    }
}
