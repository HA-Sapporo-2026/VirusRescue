using System;
using UnityEngine;
using VirusRescue;

namespace VirusRescue
{
    public class RescueDirectionManager : SingletonMonoBehaviour<RescueDirectionManager>
    {
        // このスクリプトはカメラ外のPlayerから一定距離にいる要救助者(Human)を、
        // 何らかのマークで表示するためのものです。

        // プレイヤーにオブジェクト追加し、そこにつけてもよいでしょう。

        public GameObject player;

        // 表示されるマーク
        public RescueDirection directionPrefab;

        public RescueDirection[] direction;

        // マークを表示できる要救助者の距離

        // 表示するマークの最大数
        // HumanManagerのmaxHumanで調整します
        //public int maxDisplay;

        //public HumanManager humanManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            player = GameObject.FindWithTag("Player");
            // 指定された最大人数分の配列を生成する
            direction = new RescueDirection[RescueeManager.Instance.GetMaxCanAppear()];

            // 要救助者用のプレハブを一つの配列に格納する
            RescueDirection[] prefabs =
                { directionPrefab };
            for (int i = 0; i < 1; i++)
            {
                // このループで生成するプレハブを取得する
                //DisplayPrefab = prefabs[i];

                for (int j = 0; j < direction.Length; j++)
                {
                    int index = j + (i * direction.Length);

                    // Object.Instantiateを使用して
                    // 要救助者オブジェクトを自動的に生成する
                    direction[index] = Instantiate(directionPrefab);

                    // 要救助者オブジェクトを非アクティブにする
                    direction[index].gameObject.SetActive(false);
                }
            }
        }

        public void GetTarget()
        {
            int directionIndex = 0;
            for (int i = 0; i < direction.Length; i++)
            {
                if (!direction[i].gameObject.activeInHierarchy)
                {
                    directionIndex = i;
                    break;
                }
            }
            for (int i = 0; i < RescueeManager.Instance.GetMaxCanAppear(); i++)
            {
                if (RescueeManager.Instance.Rescuees[i] != null)
                    if (RescueeManager.Instance.Rescuees[i].gameObject.activeInHierarchy
                            && !RescueeManager.Instance.Rescuees[i].IsTargeted)
                    {
                        direction[directionIndex].gameObject.SetActive(true);
                        direction[directionIndex].targetHuman = RescueeManager.Instance.Rescuees[i].gameObject;
                        RescueeManager.Instance.Targeted(i);
                        direction[directionIndex].isTarget = true;
                        //return direction[i];
                    }
                //else
                //{
                //    displays[i].isTarget = false;
                //    humanManager.human[i].isTargeted = false;
                //}
            }

            //return null;
        }

        // Update is called once per frame
        void Update()
        {
            //GetDisplay();
        }
    }
}