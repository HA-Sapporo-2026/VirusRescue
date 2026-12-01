using UnityEngine;


namespace VirusRescue
{

    public class MoveState : IState
    {
        

        Rigidbody2D rigidbody;
        Transform transform;
        float moveSpeed;

        HumanManager humanManager;
        // プレイヤーにのみ距離に補正値をかける
        float playerDistanceAverage = 5.0f;
        GameObject target;
        GameObject[] targetList;

        GameObject player;
        GameObject[] humans;
        GameObject[] tents;


        // 敵の進行方向
        Vector2 direction;

        public MoveState(
            Rigidbody2D rigidbody,
            float moveSpeed,
            Transform transform,
            GameObject target,
            HumanManager humanManager,
            GameObject player,
            GameObject[] humans,
            GameObject[] tents,
            GameObject[] targetList
            )
        {
            this.rigidbody = rigidbody;
            this.moveSpeed = moveSpeed;
            this.transform = transform;
            this.target = target;
            this.humanManager = humanManager;
            this.humans = humans;
            this.tents = tents;
            this.targetList = targetList; 
        }

        public void Enter()
        {

        }

        public void Exit()
        {

        }

        public void Update(StateMachine stateMachine)
        {
            SetTarget();

            Vector2 enemyPos = transform.position;
            Vector2 targetPos = (Vector2)target.transform.position;

            // プレイヤーとの距離
            float distance = Vector2.Distance(enemyPos, targetPos);

           

            direction = (targetPos - enemyPos).normalized;
            rigidbody.linearVelocity = direction * moveSpeed;
            //loopSource.Play();
        }
        void SetTarget()
        {
            float[] distance;
            //int distanceNum = 0;
            float minDistance = 99999;
            int minDistanceIndex = 0;
            distance = new float[1/*player*/+ humans.Length + tents.Length];
            for (int i = 0; i < targetList.Length; i++)
            {
                if (targetList[i].activeInHierarchy)
                {
                    distance[i] = Vector2.Distance(targetList[i].transform.position, transform.position);
                    if (targetList[i] == player)
                    {
                        distance[i] *= playerDistanceAverage;
                    }
                }
            }

            for (int i = 0; i < distance.Length; i++)
            {
                if (targetList[i].activeInHierarchy)
                    if (distance[i] < minDistance)
                    {
                        minDistance = distance[i];
                        minDistanceIndex = i;
                    }
            }
            target = targetList[minDistanceIndex];
        }
    }

    public class EnemyController : MonoBehaviour
    {
        StateMachine stateMachine;

        [SerializeField] Rigidbody2D rigidbody;

        [SerializeField] float moveSpeed = 1.0f;

        [SerializeField] HumanManager humanManager;
        // プレイヤーにのみ距離に補正値をかける
        [SerializeField] float playerDistanceAverage = 5.0f;
        [SerializeField] GameObject target;
        [SerializeField] GameObject[] targetList;

        [SerializeField] GameObject player;
        [SerializeField] GameObject[] humans;
        [SerializeField] GameObject[] tents;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            stateMachine = new StateMachine();

            
            player = GameObject.FindWithTag("Player");
            humanManager = FindAnyObjectByType<HumanManager>();
            humans = new GameObject[humanManager.maxHuman * 6];
            for (int i = 0; i < humanManager.maxHuman * 6; i++)
            {
                humans[i] = humanManager.human[i].gameObject;
            }
            tents = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                tents[i] = humanManager.tents[i];
            }
            targetList = new GameObject[1 + humanManager.maxHuman * 6 + 3];
            for (int i = 0; i < humanManager.maxHuman * 6; i++)
            {
                targetList[i] = humanManager.human[i].gameObject;
            }
            tents = new GameObject[3];
            for (int i = humanManager.maxHuman * 6; i < humanManager.maxHuman * 6 + 3; i++)
            {
                targetList[i] = humanManager.tents[i - humanManager.maxHuman * 6];
            }
            targetList[humanManager.maxHuman * 6 + 3] = player;
            target = player;

            MoveState moveState = new MoveState(
                rigidbody,               
                moveSpeed,
                transform,
                target,
                humanManager,
                player,
                humans,
                tents,
                targetList
            );

            stateMachine.Register(moveState);
            stateMachine.ChangeState<MoveState>();
        }

        // Update is called once per frame
        void Update()
        {
            stateMachine.Update();
        }
    }
}