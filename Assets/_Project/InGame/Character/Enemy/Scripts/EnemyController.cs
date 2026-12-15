using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VirusRescue
{
    public class EnemyTargetData
    {
        public GameObject GameObject { get; }
        public IDamageable Damageable { get; }
        //public EnemyTargetData()

    }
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
        // 敵の進行方向
        Vector2 direction;
        [SerializeField] (GameObject obj, IDamageable damageable)[] targets;

        public MoveState(
            Rigidbody2D rigidbody,
            float moveSpeed,
            Transform transform,
            GameObject target,
            (GameObject obj, IDamageable damageable)[] targets
            )
        {
            this.rigidbody = rigidbody;
            this.moveSpeed = moveSpeed;
            this.transform = transform;
            this.target = target;
            this.targets = targets;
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
            IDamageable minDamageable = null;
            int minDamageableIndex = 0;
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i].obj.activeInHierarchy)
                {
                    if (minDamageable == null)
                    {
                        minDamageable = targets[i].damageable;
                        minDamageableIndex = i;
                    }
                    if (targets[i].damageable.Priority > minDamageable.Priority)
                    {
                        minDamageable = targets[i].damageable;
                        minDamageableIndex = i;
                    }
                    else if (targets[i].damageable.Priority == minDamageable.Priority)
                    {
                        if (Vector2.Distance(targets[i].obj.transform.position, transform.position) < Vector2.Distance(targets[minDamageableIndex].obj.transform.position, transform.position))
                        {
                            minDamageable = targets[i].damageable;
                            minDamageableIndex = i;
                        }
                    }
                    target = targets[minDamageableIndex].obj;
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
        [SerializeField] IDamageable[] damageables;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Log("EnemyControlller.Start");
            stateMachine = new StateMachine();

            (GameObject obj, IDamageable damageable)[] targets =
                FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(x => x is IDamageable)
                .Where(x => x is not EnemyHealth)
                .Select(x => (x.gameObject, (IDamageable)x))
                .ToArray();

            MoveState moveState = new MoveState(
                rigidbody,
                moveSpeed,
                transform,
                target,
                targets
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