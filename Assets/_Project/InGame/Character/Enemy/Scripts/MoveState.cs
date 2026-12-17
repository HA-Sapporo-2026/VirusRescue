using UnityEngine;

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
        // 敵の進行方向
        Vector2 direction;
        readonly (GameObject obj, IDamageable damageable)[] targets;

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
}
