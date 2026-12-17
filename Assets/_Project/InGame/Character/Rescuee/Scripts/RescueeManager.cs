using UnityEngine;
using UnityEngine.UIElements;
using VirusRescue;

namespace VirusRescue
{
    public class RescueeManager : SingletonMonoBehaviour<RescueeManager>
    {
        /*[SerializeField]*/public Rescuee[] Rescuees { get; private set; }
        [SerializeField] Rescuee[] variants;
        [SerializeField] Rescuee prefab;
        // マップのコライダー
        [SerializeField] CompositeCollider2D mapCollider;

        // 種類ごとの要救助者の最大数
        [SerializeField] int maxRescueesPerType;
        // 要救助者のスプライトの種類数
        [SerializeField] int rescueesTypeNum;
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
            Rescuees = new Rescuee[maxRescueesPerType * rescueesTypeNum];

            for (int i = 0; i < rescueesTypeNum; i++)
            {
                prefab = variants[i];
                for (int j = 0; j < maxRescueesPerType; j++)
                {
                    int index = j + (i * maxRescueesPerType);
                    Rescuees[index] = Instantiate(prefab);
                    Rescuees[index].gameObject.SetActive(false);
                }
            }
            rangeDontSelect = new bool[maxRescueesPerType * rescueesTypeNum];
            appearTimer = appearTime;
        }
        // Update is called once per frame
        void Update()
        {
            // 現在の要救助者の数を測定するために、1度リセットします
            int appearedRescuee = 0;

            for (int i = 0; i < Rescuees.Length; i++)
            {
                // 要救助者がアクティブであれば、加算します。
                if (Rescuees[i].gameObject.activeInHierarchy) appearedRescuee++;
                //if (Rescuees[i].gameObject.activeInHierarchy && !Rescuees[i].IsTargeted)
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
                        int rescueesAppeared = 0;
                        // 生成可能な要救助者を検索
                        for (int i = 0; i < Rescuees.Length; i++)
                        {
                            if (!Rescuees[i].gameObject.activeInHierarchy)
                            {
                                //int index = UnityEngine.Random.range(0, Rescuees.Length);
                                PositionSearch(i);
                                rescueesAppeared++;
                                Rescuees[i].gameObject.SetActive(true);
                            }
                            // 1度に出てくる要救助者の数を超えたら、ループを抜ける
                            if (rescueesAppeared >= rescueesAppearNum)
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
            //Vector3 position = new Vector3(UnityEngine.Random.Range(appearRangeMinus[range].x, appearRangePlus[range].x), UnityEngine.Random.Range(appearRangeMinus[range].y, appearRangePlus[range].y), 0);
            //Rescuees[num].gameObject.transform.position = position;
            Vector2 start = new Vector2(-23.0f, 18.0f);
            Vector2 end = new Vector2(20.0f, -22.0f);

            Vector2 position = GetRescueeSpawnPosition(start, end);
            Rescuees[num].gameObject.transform.position = new Vector3(position.x, position.y, 0.0f);
        }
        public Vector2 GetRescueeSpawnPosition(Vector2 start,Vector2 end)
        {
            Vector2 position;
            Vector2 closest;

            do
            {
                // ランダムなx座標とy座標を算出する
                float x = Random.Range(start.x, end.x);
                float y = Random.Range(start.y, end.y);

                position = new Vector2(x, y);

                // ランダムなスポーン座標候補から、
                // マップの当たり判定に一番近い座標を算出する
                closest = mapCollider.ClosestPoint(position);

                // 2点間の距離が0.01f未満なら当たり判定の中に
                // スポーンしようとしている為、再度計算をする
            } while ((closest - position).sqrMagnitude < 0.01f);

            return position;
        }

        // 同時に有効化していられる要救助者の最大数を返す関数
        public int GetMaxCanAppear()
        {
            return maxRescueesCanAppear;
        }
        // 指定された要救助者がすでに方角を示されているかどうかを返す関数
        // ※　プレイヤー、エネミーには影響しません。
        public void Targeted(int num)
        {
            Rescuees[num].OnTargeted();
        }
        public void PlusRangeCanSelect()
        {
            rangeCanSelect++;
        }
    }
}