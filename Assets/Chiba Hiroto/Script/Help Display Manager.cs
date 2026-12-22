//using System;
//using UnityEngine;
//using VirusRescue;

//public class HelpDisplayManager : MonoBehaviour
//{
//    // このスクリプトはカメラ外のPlayerから一定距離にいる要救助者(Human)を、
//    // 何らかのマークで表示するためのものです。

//    // プレイヤーにオブジェクト追加し、そこにつけてもよいでしょう。

//    public GameObject Player;

//    // 表示されるマーク
//    public HelpDisplay DisplayPrefab;

//    public HelpDisplay[] displays;

//    // マークを表示できる要救助者の距離

//    // 表示するマークの最大数
//    // HumanManagerのmaxHumanで調整します
//    //public int maxDisplay;

//    //public HumanManager humanManager;
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        Player = GameObject.FindWithTag("Player");
//        // 指定された最大人数分の配列を生成する
//        displays = new HelpDisplay[RescueeManager.Instance.GetMaxCanAppear()];

//        // 要救助者用のプレハブを一つの配列に格納する
//        HelpDisplay[] prefabs =
//            { DisplayPrefab };
//        for (int i = 0; i < 1; i++)
//        {
//            // このループで生成するプレハブを取得する
//            //DisplayPrefab = prefabs[i];

//            for (int j = 0; j < displays.Length; j++)
//            {
//                int index = j + (i * displays.Length);

//                // Object.Instantiateを使用して
//                // 要救助者オブジェクトを自動的に生成する
//                displays[index] = Instantiate(DisplayPrefab);

//                // 要救助者オブジェクトを非アクティブにする
//                displays[index].gameObject.SetActive(false);
//            }
//        }
//    }

//    public HelpDisplay GetDisplay()
//    {
//        for (int i = 0; i < displays.Length; i++)
//        {
//            if (RescueeManager.Instance.GetRescuee(i)/*rescuees[i]*/ != null)
//            if (RescueeManager.Instance.GetRescuee(i)/*rescuees[i]*/.gameObject.activeInHierarchy
//                    && !RescueeManager.Instance.GetRescuee(i)/*rescuees[i]*/.IsTargeted)
//            {
//                displays[i].gameObject.SetActive(true);
//                displays[i].targetHuman = RescueeManager.Instance.GetRescuee(i)/*rescuees[i]*/.gameObject;
//                RescueeManager.Instance.Targeted(RescueeManager.Instance.GetRescuee(i));
//                displays[i].isTarget = true;
//                    return displays[i];
//            }
//            //else
//            //{
//            //    displays[i].isTarget = false;
//            //    humanManager.human[i].isTargeted = false;
//            //}
//        }

//        return null;
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        //GetDisplay();
//    }
//}
