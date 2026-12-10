using UnityEngine;

public class ProtoLevelUp : MonoBehaviour
{
    [SerializeField] PlayerStatus status;
    // Update is called once per frame
    void OnEnable()
    {
        if (status.playerLevel >= 3)
            VirusRescue.ChangeRanges.Instance.SetRanges(3);
        if (status.playerLevel >= 5)
            VirusRescue.ChangeRanges.Instance.SetRanges(4);
        if (status.playerLevel >= 7)
            VirusRescue.ChangeRanges.Instance.SetRanges(5);
    }
}
