using UnityEngine;

public class NoEndReqObj : MonoBehaviour
{
	[SerializeField] GameObject[] endRequestObj;
	public GameObject[] EndRequestObj
    {
        get { return endRequestObj; }
    }

    [SerializeField] GameObject[] noEndReqObj;

	[SerializeField] int endRequestNum = 0;
	public int EndRequestNum
	{
		get { return endRequestNum; }
	}
	[SerializeField] bool showed = false;
	public bool Showed
    {
        get { return showed; }
        set { showed = value; }
    }

    void Start()
	{
		if (endRequestObj == null)
			return;

		for (int i = 0; i < endRequestObj.Length; i++)
		{
			// If the field references a prefab asset (not a scene instance) we need to instantiate
			// it into the scene first.
			if (endRequestObj[i] != null && !endRequestObj[i].scene.IsValid())
			{
				endRequestObj[i] = Instantiate(endRequestObj[i], transform);
			}

			if (endRequestObj[i] != null)
				endRequestObj[i].SetActive(false);
		}
	}

    //void Update()
    //{

    //}
    // Toggle all end-request objects on/off and invert noEndReqObj visibility
    public void EndRequest(bool ifClick)
	{
        if (endRequestObj != null)
		{
            showed = ifClick;
            for (int i = 0; i < endRequestObj.Length; i++)
			{
				if (endRequestObj[i] != null)
					endRequestObj[i].SetActive(ifClick);
			}
		}
	}
	// Toggle a specific end-request object by index. If showOnly is true, hide others.
	public void EndRequest(bool ifClick, int typeNum, bool showOnly = true)
	{

		if (endRequestObj == null || endRequestObj.Length == 0)
			return;

		// Clamp index
		if (typeNum < 0 || typeNum >= endRequestObj.Length)
		{
			Debug.LogWarning($"NoEndReqObj: typeNum {typeNum} is out of range.");
			return;
		}

		if (showOnly)
		{
			for (int i = 0; i < endRequestObj.Length; i++)
			{
                showed = ifClick;
                if (endRequestObj[i] != null)
					endRequestObj[i].SetActive(i == typeNum ? ifClick : false);
			}
		}
		else
		{
            showed = ifClick;
            if (endRequestObj[typeNum] != null)
				endRequestObj[typeNum].SetActive(ifClick);
		}

		endRequestNum = typeNum;
	}

	// Helper to set a specific index active/inactive
	public void SetActiveByIndex(int typeNum, bool active)
	{
		if (endRequestObj == null || typeNum < 0 || typeNum >= endRequestObj.Length)
			return;
		if (endRequestObj[typeNum] != null)
			endRequestObj[typeNum].SetActive(active);
	}
}
