using System;
using UnityEngine;
using VirusRescue;

namespace VirusRescue
{
    public class RescueeDirectionManager : SingletonMonoBehaviour<RescueeDirectionManager>
    {
        // このスクリプトはカメラ外のPlayerから一定距離にいる要救助者(Human)を、
        // 何らかのマークで表示するためのものです。
        public GameObject player;

        // 表示されるマーク
        public RescueeDirection directionPrefab;

        public RescueeDirection[] direction;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            player = GameObject.FindWithTag("Player");
            // 指定された最大人数分の配列を生成する
            direction = new RescueeDirection[RescueeManager.Instance.GetMaxCanAppear()];

            // 要救助者用のプレハブを一つの配列に格納する
            RescueeDirection[] prefabs =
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
        // 方角を示すべき要救助者を検索する関数
        public void GetTarget()
        {
            int directionIndex = 0;
            for (int i = 0; i < direction.Length; i++)
            {
                // プレハブが無効だったら、そこに方角を示すべき要救助者を格納する
                if (!direction[i].gameObject.activeInHierarchy)
                {
                    directionIndex = i;
                    break;
                }
            }
            for (int i = 0; i < RescueeManager.Instance.GetMaxCanAppear(); i++)
            {
                if (RescueeManager.Instance.Rescuees[i] != null)
                {
                    // 要救助者が有効で、かつまだ方角を示されていなければ、方角を示す
                    if (RescueeManager.Instance.Rescuees[i].gameObject.activeInHierarchy
                            && !RescueeManager.Instance.Rescuees[i].IsTargeted)
                    {
                        direction[directionIndex].gameObject.SetActive(true);
                        direction[directionIndex].targetHuman = RescueeManager.Instance.Rescuees[i].gameObject;
                        RescueeManager.Instance.Targeted(i);
                        direction[directionIndex].isTarget = true;
                    }
                }
            }
        }
    }
}