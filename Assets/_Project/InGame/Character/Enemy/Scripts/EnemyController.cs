using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VirusRescue
{
    public class MoveState : IState
    {
        Rigidbody2D rigidbody;
        Transform transform;
        float moveSpeed;

        /// <summary>
        /// 要救助者の管理をするスクリプト
        /// (後で新調したスクリプトに変更する)
        /// </summary>
        HumanManager humanManager;
        // プレイヤーにのみ距離に補正値をかける
        float playerDistanceAverage = 5.0f;
        GameObject target;
        GameObject[] objects;
        IDamageable[] damageables;

        //GameObject player;
        //GameObject[] humans;
        //GameObject[] tents;

        // 敵の進行方向
        Vector2 direction;

        public MoveState(
            Rigidbody2D rigidbody,
            float moveSpeed,
            Transform transform,
            GameObject target,
            //GameObject player,
            //GameObject[] humans,
            //GameObject[] tents,
            GameObject[] objects,
            IDamageable[] damageables
            )
        {
            this.rigidbody = rigidbody;
            this.moveSpeed = moveSpeed;
            this.transform = transform;
            this.target = target;
            //this.humans = humans;
            //this.tents = tents;
            this.objects = objects;
            this.damageables = damageables;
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
            direction = (targetPos - enemyPos).normalized;
            rigidbody.linearVelocity = direction * moveSpeed;
            //loopSource.Play();
        }
        /// <summary>
        /// 追うべきターゲットを距離を参照して切り替える関数です。
        /// </summary>
        void SetTarget()
        {
            // Enterの中か、もしくはEnemyController.Startとかで
            // シーン上に存在するゲームオブジェクトからIDamageableを継承したコンポーネントを持っている
            // gameObject.TryGetComponet<IDamageable>(out IDamageable damageable)
            // ゲームオブジェクトを配列に格納する

            // IDamageableをもったゲームオブジェクトたちとの距離を測る
            // GameObject[] damageables, IDamageable[] damageables:
            // 距離を測った際にIDamageable.Priorityを見る
            // 今現在で一番近いIDamageableとGameObjectをローカル変数として持つ
            // それらとループでみているターゲットとの距離、優先度（Priority）を見ます

            float[] distance;
            IDamageable minDamageable = null;
            int minDamageableIndex = 0;
            distance = new float[objects.Length];
            //float minDistance = float.PositiveInfinity;
            //int minDistanceIndex = 0;
            //for (int i = 0; i < objects.Length; i++)
            //{
            //    Debug.Log("i = " + i);
            //    if (objects[i].activeInHierarchy)
            //    {
            //        distance[i] = Vector2.Distance(objects[i].transform.position, transform.position);
            //        if (objects[i].gameObject.activeInHierarchy)
            //            distance[i] -= damageables[i].Priority;
            //        else
            //            distance[i] = float.PositiveInfinity;
            //    }
            //}
            //for (int i = 0; i < distance.Length; i++)
            //{
            //    if (objects[i].activeInHierarchy)
            //        if (distance[i] < minDistance /*&& damageables[i].Priority > damageables[minDistanceIndex].Priority*/)
            //        {
            //            minDistance = distance[i];
            //            minDistanceIndex = i;
            //        }
            //}
            //誰より近かったターゲットリストのオブジェクトを
            //追いかけるターゲットに設定する
            //target = objects[minDistanceIndex];
            //if(!target.activeInHierarchy)
            //{

            //}
            for(int i = 0;i < damageables.Length; i++)
            {
                if (minDamageable == null)
                {
                    minDamageable = damageables[i];
                    minDamageableIndex = i;
                }
                if (objects[i].activeInHierarchy)
                {
                    if (damageables[i].Priority > minDamageable.Priority)
                    {
                        minDamageable = damageables[i];
                        minDamageableIndex = i;
                    }
                    else if (damageables[i].Priority == minDamageable.Priority)
                    {
                        if (Vector2.Distance(objects[i].transform.position, transform.position) < Vector2.Distance(objects[minDamageableIndex].transform.position, transform.position))
                        {
                            minDamageable = damageables[i];
                            minDamageableIndex = i;
                        }
                    }
                    target = objects[minDamageableIndex];
                }
            }
            Debug.Log(target.name);
        }
    }

    public class EnemyController : MonoBehaviour
    {
        StateMachine stateMachine;

        public Vector2 direction;

        [SerializeField] Rigidbody2D rigidbody;

        [SerializeField] float moveSpeed = 1.0f;
        // プレイヤーにのみ距離に補正値をかける
        [SerializeField] float playerDistanceAverage = 5.0f;
        [SerializeField] GameObject target;
        [SerializeField] GameObject[] objects;

        //[SerializeField] GameObject player;
        //[SerializeField] GameObject[] rescuees;
        //[SerializeField] GameObject[] tents;
        [SerializeField] IDamageable[] damageables;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            stateMachine = new StateMachine();
            damageables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IDamageable>().ToArray();

            objects = new GameObject[damageables.Length];
            GameObject[] components = SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i].TryGetComponent<IDamageable>(out IDamageable damageable))
                {
                    for(int f = 0; f < damageables.Length; f++ )
                    {
                        if (objects[f] != null) continue;
                        objects[f] = components[i];
                        damageables[f] = objects[f].GetComponent<IDamageable>();
                        break;
                    }
                }
            }
            for(int i = 0; i < objects.Length; i++)
            {
                //if (objects[i].GetComponent<IDamageable>() == damageables[i])
                    Debug.Log("ターゲットがオブジェクトとコンポーネントで違う : " + objects[i].name + "と" + damageables[i]);
                    //Debug.LogError("ターゲットがオブジェクトとコンポーネントで違う : " + objects[i].name + "と" + damageables[i]);
            }

            //player = GameObject.FindWithTag("Player");
            //rescuees = new GameObject[RescueeManager.Instance.GetMaxCanAppear()];
            //// ターゲットたちを一つの配列にまとめます。
            //for (int i = 0; i < rescuees.Length; i++)
            //{
            //    Debug.Log("要救助者を検索");
            //    if (RescueeManager.Instance.Rescuees[i] != null)
            //    {
            //        if(RescueeManager.Instance.Rescuees[i].gameObject.activeInHierarchy)
            //        Debug.Log("要救助者を発見");
            //        rescuees[i] = RescueeManager.Instance.Rescuees[i].gameObject;
            //    }
            //}
            //objects = new GameObject[1 + rescuees.Length + 3];
            //for (int i = 0; i < rescuees.Length; i++)
            //{
            //    objects[i] = rescuees[i];
            //}
            //for (int i = rescuees.Length; i < rescuees.Length + 3; i++)
            //{
            //    objects[i] = tents[i - rescuees.Length];
            //}
            //objects[rescuees.Length + 3] = player;
            //target = player;

            MoveState moveState = new MoveState(
                rigidbody,
                moveSpeed,
                transform,
                target,
                objects,
                damageables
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