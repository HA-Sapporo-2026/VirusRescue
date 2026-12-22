using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using VirusRescue;

public class PlayerStatus : MonoBehaviour
{
    //public HumanManager humanManager;

    //// カウントアップして今、要救助者を最大まで連れているかどうか確かめる
    //public int nowEscorted = 0;

    //// 今、連れている要救助者の人数
    //public int escortedHumanNum = 0;

    //// 救助した人の現在Hp
    //public int[] escorted_Hp;

    //// 連れられる要救助者の最大数
    //[SerializeField] int maxCanEscort;

    //// 救助した人のHp初期化用変数
    //public int human_Hp = 5;

    //public int human_damage = 1;

    //// レベルアップに使う経験値
    //public int experience = 0;

    //// 要救助者を避難させて稼ぐスコア
    //public int score = 0;

    //public int saved = 0;
    //// 要救助者一人当たりの経験値
    //public int expFor_A_Human = 200;
    //// 要救助者一人当たりのスコア
    //public int scoreFor_A_Human = 200;

    //public StatusDisplay status_Display;

    //// プレイヤーの現在レベル(最大レベル：９９)
    //public int playerLevel = 1;

    //// レベルが上がる経験値の量

    //public int levelUpBorder = 500;

    //// 次のレベルが10の倍数だった時
    //public int borderOnTen = 1000;
    //// 次のレベルが5の倍数だった時
    //public int borderOnFive = 800;
    //// 次のレベルが上記に当てはまらなかったとき
    //public int borderOnOthers = 500;

    //public bool clear = false;

    //public PlayerMove playerMove;
    //public Sword sword;
    //public CameraMoving cameraMoving;
    //public PlayerAttack playerAttack;
    //public infectionManager infectionManager;

    //public AudioSource audioSource;
    //public AudioClip levelUp;
    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    humanManager = FindAnyObjectByType<HumanManager>();
    //    status_Display = FindAnyObjectByType<StatusDisplay>();
    //    cameraMoving = FindAnyObjectByType<CameraMoving>();
    //    escorted_Hp = new int[maxCanEscort];
    //    for (int i = 0; i < escorted_Hp.Length; i++)
    //    {
    //        escorted_Hp[i] = -99;
    //    }

    //    //DontDestroyOnLoad(this);

    //}


    //// Update is called once per frame
    //void Update()
    //{
    //    Pause pause = FindAnyObjectByType<Pause>();
    //    if (pause.Paused) return;
    //    //スコア
    //    status_Display.score_Num.text = score.ToString();
    //    //連れている要救助者の人数
    //    nowEscorted = 0;
    //    for (int i = 0; i < escorted_Hp.Length; i++)
    //    {
    //        if (escorted_Hp[i] > 0)
    //        {
    //            nowEscorted++;
    //        }
    //    }
    //    status_Display.human_Num.text =
    //        nowEscorted.ToString();
    //    escortedHumanNum = nowEscorted;
    //    nowEscorted = 0;
    //    //レベル

    //    if ((playerLevel + 1) % 10 == 0)
    //    {
    //        levelUpBorder = borderOnTen;
    //    }
    //    else if ((playerLevel + 1) % 5 == 0)
    //    {
    //        levelUpBorder = borderOnFive;
    //    }
    //    else
    //    {
    //        levelUpBorder = borderOnOthers;
    //    }
    //    if (experience >= levelUpBorder)
    //    {
    //        playerLevel++;
    //        LevelUpStatusUp(playerLevel);

    //        if (playerLevel % 10 == 0)
    //        {
    //            borderOnTen += 500;
    //            borderOnFive += 500;
    //            borderOnOthers += 500;
    //        }
    //        experience -= levelUpBorder;
    //        //levelUpBorder += BorderUpValue;
    //    }
    //    status_Display.pl_level.text =
    //        playerLevel.ToString();
    //    // ゲームオーバー
    //    if (infectionManager.infectionLevel >= infectionManager.maxInfectionLevel)
    //    {

    //        //    GameOver = true;
    //        //}
    //        //if (GameOver)
    //        //{
    //        //    //Time.timeScale = 0;
    //        //    float time = 0.1f;
    //        //    //Instance = this;

    //        SceneManager.LoadScene("ResultScene");
    //    }
    //}
    //public void Escape(Collider2D tent)
    //{
    //    Tent tentScript = tent.gameObject.GetComponent<Tent>();
    //    if (tentScript != null)
    //    {
    //        for (int i = 0; i < escorted_Hp.Length; i++)
    //        {
    //            if (escorted_Hp[i] > 0)
    //            {
    //                if (tentScript.RescueeCount/*GetRescueeCount()*/ >= tentScript.GetMaxRescuee())
    //                {
    //                    Debug.Log("テントが満員です");
    //                    return;
    //                }
    //                escorted_Hp[i] = -99;
    //                experience += expFor_A_Human;
    //                score += scoreFor_A_Human;
    //                saved++;
    //                tentScript.PlusRescuee(1);
    //            }
    //        }
    //    }
    //}
    //public void Damage(Collider2D enemy)
    //{
    //    for (int i = 0; i < escorted_Hp.Length; i++)
    //    {
    //        if (escorted_Hp[i] > 0)
    //        {
    //            escorted_Hp[i] -= human_damage;
    //        }
    //    }
    //}
    //public void Escort(Collider2D escortedHuman)
    //{
    //    nowEscorted = 0;
    //    for (int i = 0; i < escorted_Hp.Length; i++)
    //    {
    //        if (escorted_Hp[i] <= 0)
    //        {
    //            escorted_Hp[i] = human_Hp;
    //            escortedHuman.gameObject.SetActive(false);
    //            return;
    //        }
    //        else
    //        {
    //            nowEscorted++;
    //        }
    //        if (nowEscorted >= escorted_Hp.Length)
    //        {
    //            Debug.Log("まんいんです");
    //        }
    //    }
    //}
    //public void LevelUpStatusUp(int currentLevel)
    //{
    //    //audioSource.PlayOneShot(levelUp);
    //    //SoundManager.Instance.PlayAudio("LevelUpSE");
    //    VirusRescue.SoundManager.Instance.PlaySE("LevelUpSE");
    //    if (currentLevel == 5)
    //    {
    //        sword.attackAverage *= 1.1f;
    //    }
    //    if (currentLevel == 10)
    //    {
    //        // 血清の持てる数が4個になる
    //        infectionManager.serumCount = 4;
    //    }
    //    if (currentLevel == 15)
    //    {
    //        playerMove.moveSpeed *= 1.05f;
    //        cameraMoving.CameraSpeed *= 1.05f;
    //    }
    //    if (currentLevel == 20)
    //    {
    //        sword.attackAverage *= 1.1f;
    //    }
    //    if (currentLevel == 25)
    //    {
    //        sword.critical.critical += 1;
    //        sword.critical.dyingCritical += 1;
    //    }
    //    if (currentLevel == 30)
    //    {
    //        // 毎秒受けるウィルスが2秒から4秒になる
    //        infectionManager.time = 4f;
    //    }
    //    if (currentLevel == 35)
    //    {
    //        sword.critical.critical += 2;
    //        sword.critical.dyingCritical += 2;
    //    }
    //    if (currentLevel == 40)
    //    {
    //        // 血清の回復量が10あがる
    //        infectionManager.serumRecover += 10;
    //    }
    //    if (currentLevel == 45)
    //    {
    //        sword.critical.critical += 1;
    //        sword.critical.dyingCritical += 1;
    //    }
    //    if (currentLevel == 50)
    //    {
    //        playerMove.moveSpeed *= 1.05f;
    //        cameraMoving.CameraSpeed *= 1.05f;
    //    }
    //    if (currentLevel == 55)
    //    {
    //        // 血清の回復量が5あがる
    //        infectionManager.serumRecover += 5;
    //    }
    //    if (currentLevel == 60)
    //    {
    //        playerMove.moveSpeed *= 1.05f;
    //        cameraMoving.CameraSpeed *= 1.05f;
    //    }
    //    if (currentLevel == 65)
    //    {
    //        playerAttack.maxChargeTime = 2;
    //        playerAttack.mediumChargeTime = playerAttack.maxChargeTime / 3 * 2;
    //        playerAttack.smallChargeTime = playerAttack.maxChargeTime / 3 * 1;
    //    }
    //    if (currentLevel == 70)
    //    {
    //        sword.attackAverage *= 1.1f;
    //    }
    //    if (currentLevel == 75)
    //    {
    //        playerMove.moveSpeed *= 1.05f;
    //        cameraMoving.CameraSpeed *= 1.05f;
    //    }
    //    if (currentLevel == 80)
    //    {
    //        // 血清の持てる数が4個になる
    //        infectionManager.serumCount = 5;
    //    }
    //    if (currentLevel == 85)
    //    {
    //        sword.attackAverage *= 1.1f;
    //    }
    //    if (currentLevel == 90)
    //    {
    //        sword.attackAverage *= 1.1f;
    //    }
    //    if (currentLevel == 95)
    //    {
    //        sword.attackAverage *= 1.1f;
    //    }
    //    if (currentLevel == 99)
    //    {
    //        // 完全耐性
    //        sword.critical.critical = 100;
    //    }
    //}
}
