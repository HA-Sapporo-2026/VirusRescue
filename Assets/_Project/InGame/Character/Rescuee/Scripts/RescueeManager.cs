using System.Collections.Generic;
using UnityEngine;

namespace VirusRescue
{
    public class RescueeManager : SingletonMonoBehaviour<RescueeManager>
    {
        // プレハブの生存者のクローンを入れるオブジェクトプール
        [SerializeField] Rescuee[] rescuees;
        // 生存者のプレハブを全種類入れておくための配列
        [SerializeField] Rescuee[] variants;

        // 種類ごとの要救助者の最大数
        [SerializeField] int maxRescueesPerType;
        // 要救助者がマップに現れるまでのタイマー変数
        [SerializeField] float appearTimer;
        [SerializeField] float appearTime;



        // マップ上に出せる要救助者の最大数
        //public int MaxRescueesCanAppear { get; private set; }
        [SerializeField] int maxRescueesCanAppear = 4;
        // 一度に出てくる要救助者の数
        [SerializeField] int rescueesAppearNum;
        // 要救助者が出てくる確率
        [SerializeField] float appearProbability;
        // 要救助者が現れることができるマップの範囲    の   数
        [SerializeField] int rangeCanSelect;
        // そこに現れることができるかどうかの変数
        [SerializeField] bool[] rangeDontSelect;
        // 要救助者が現れてよいマップの範囲の右上部分
        [SerializeField] Vector2[] appearRangePlus;
        // 要救助者が現れてよいマップの範囲の左下部分
        [SerializeField] Vector2[] appearRangeMinus;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // 指定された最大人数分の配列を生成する
            rescuees = new Rescuee[maxRescueesPerType * variants.Length];

            for (int i = 0; i < variants.Length; i++)
            {
                Rescuee prefab = variants[i];
                for (int j = 0; j < maxRescueesPerType; j++)
                {
                    int index = j + (i * maxRescueesPerType);
                    rescuees[index] = Instantiate(prefab);
                    rescuees[index].gameObject.SetActive(false);
                }
            }
            rangeDontSelect = new bool[maxRescueesPerType * variants.Length];
            appearTimer = appearTime;
        }
        // Update is called once per frame
        void Update()
        {
            // 現在の要救助者の数を測定するために、1度リセットします
            int appearedRescuee = 0;

            for (int i = 0; i < rescuees.Length; i++)
            {
                // 要救助者がアクティブであれば、加算します。
                if (rescuees[i].gameObject.activeInHierarchy) appearedRescuee++;
                //if (activeRescuees[i].gameObject.activeInHierarchy && !activeRescuees[i].IsTargeted)
                //{
                //    // ここに処理を追加
                //    RescueeDirectionManager.Instance.GetTarget();
                //}
            }

            for (int f = 0; f < rangeDontSelect.Length; f++)
            {
                if (f < rangeCanSelect)
                {
                    rangeDontSelect[f] = false;
                }
                else
                {
                    rangeDontSelect[f] = true;
                }
            }
            // アクティブな要救助者の人数が、登場できる人数に満たなければ、
            if (appearedRescuee < maxRescueesCanAppear)
            {
                // 生成タイマーを作動させ、タイマーが0を下回ったら一定確率で生成する。
                if (appearTimer <= 0)
                {
                    float per = 0;
                    if (appearedRescuee <= 0)
                    {
                        per = 100;
                    }
                    else
                    {
                        per = UnityEngine.Random.Range(0, 100f);
                    }
                    // 生成される確率のチェック
                    if (per >= 100 - appearProbability)
                    {
                        int appeared = 0;
                        // 生成可能な要救助者を検索
                        for (int i = 0; i < rescuees.Length; i++)
                        {
                            if (!rescuees[i].gameObject.activeInHierarchy)
                            {
                                //int index = UnityEngine.Random.Range(0, variants.Length) * maxRescueesPerType;
                                PositionSearch(i);
                                appeared++;
                                appearedRescuee++;
                                rescuees[i].gameObject.SetActive(true);
                            }
                            // 1度に出てくる要救助者の数を超えたら、ループを抜ける
                            if (appearedRescuee >= maxRescueesCanAppear || appeared >= rescueesAppearNum)
                            {
                                break;
                            }
                        }
                    }
                    appearTimer = appearTime;
                }
                else
                {
                    appearTimer -= Time.deltaTime;
                }
            }
        }
        public void PositionSearch(int num)
        {
            // 要救助者が生成されてよい範囲の中から、ランダムで座標を決定する
            int range = UnityEngine.Random.Range(0, rangeCanSelect);
            for (; !rangeDontSelect[range];)
            {
                if (rangeDontSelect[range])
                {
                    range = UnityEngine.Random.Range(0, rangeCanSelect);
                }
                else
                {
                    break;
                }
            }
            // ランダムで座標を決める
            Vector3 position = new Vector3(UnityEngine.Random.Range(appearRangeMinus[range].x, appearRangePlus[range].x), UnityEngine.Random.Range(appearRangeMinus[range].y, appearRangePlus[range].y), 0);
            rescuees[num].gameObject.transform.position = position;
        }
        // 同時に有効化していられる要救助者の最大数を返す関数
        public int GetMaxCanAppear()
        {
            return maxRescueesCanAppear;
        }
        // 指定された要救助者がすでに方角を示されているとする関数
        // ※　プレイヤー、エネミーには影響しません。
        //public void Targeted(int num)
        //{
        //    rescuees[num].OnTargeted();
        //}
        public void Targeted(Rescuee rescuee)
        {
            rescuee.OnTargeted();
        }
        public void PlusRangeCanSelect()
        {
            rangeCanSelect++;
        }
        public void GetActiveRescuees(HashSet<Rescuee> activeRescuees)
        {
            activeRescuees.Clear();
            for (int i = 0; i < rescuees.Length; i++)
            {
                if (rescuees[i] != null && rescuees[i].gameObject.activeInHierarchy)
                {
                    activeRescuees.Add(rescuees[i]);
                }
            }
        }
        public Rescuee GetRescuee (int num)
        {
            return rescuees[num];
        }
    }
}