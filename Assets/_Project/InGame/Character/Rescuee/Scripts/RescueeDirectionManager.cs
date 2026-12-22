using System.Collections.Generic;
using UnityEngine;

namespace VirusRescue
{
    public class RescueeDirectionManager : SingletonMonoBehaviour<RescueeDirectionManager>
    {
        // このスクリプトはカメラ外のPlayerから一定距離にいる要救助者(Human)を、
        // 何らかのマークで表示するためのものです。
        [SerializeField] GameObject player;

        // 表示されるマーク
        [SerializeField] RescueeDirection directionPrefab;
        [SerializeField] HashSet<Rescuee> activeRescuees;

        [SerializeField] RescueeDirection[] direction;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            player = GameObject.FindWithTag("Player");
            // 指定された最大人数分の配列を生成する
            direction = new RescueeDirection[RescueeManager.Instance.GetMaxCanAppear()];
            for (int j = 0; j < direction.Length; j++)
            {
                // Object.Instantiateを使用して
                // 要救助者オブジェクトを自動的に生成する
                direction[j] = Instantiate(directionPrefab);

                // 要救助者オブジェクトを非アクティブにする
                direction[j].gameObject.SetActive(false);
            }
            activeRescuees = new HashSet<Rescuee>(){};
        }
        // 方角を示すべき要救助者を検索する関数
        public void GetTarget()
        {
            int directionIndex = 0;
            for (int i = 0; i < direction.Length; i++)
            {
                //プレハブが無効だったら、そこに方角を示すべき要救助者を格納する
                if (!direction[i].gameObject.activeInHierarchy)
                {
                    directionIndex = i;
                    break;
                }
            }
            RescueeManager.Instance.GetActiveRescuees(activeRescuees);
            foreach (Rescuee rescuee in activeRescuees)
            {
                if (!rescuee.IsTargeted)
                {
                    direction[directionIndex].gameObject.SetActive(true);
                    // HashSetの変数からGameObjectを取り出す方法が必要
                    direction[directionIndex].SetTarget(rescuee.gameObject);
                    // 別のfor文で呼ぶ必要があるかもしれない。
                    RescueeManager.Instance.Targeted(rescuee/*.GetComponentIndex()*/);
                }
            }
        }
    }
}