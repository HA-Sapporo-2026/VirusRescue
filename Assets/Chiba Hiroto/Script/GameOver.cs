using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject[] tents;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }
    private void Update()
    {
        CheckGameOver();
    }
    public void CheckGameOver()
    {
        if(player == null || !player.activeInHierarchy)
        {
            IsGameOver();
        }
        int tentsActiveNum = 0;
        for(int i = 0;i < tents.Length; i++)
        {
            if(tents[i].activeInHierarchy)
            {
                tentsActiveNum++;
            }
        }
        if (tentsActiveNum <= 0)
        {
            IsGameOver();
        }
    }
    public void IsGameOver()
    {
        Debug.Log("GameOver");
    }
}
