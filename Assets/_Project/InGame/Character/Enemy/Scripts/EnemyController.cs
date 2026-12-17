using System.Linq;
using UnityEngine;

namespace VirusRescue
{
    public class EnemyController : MonoBehaviour
    {
        StateMachine stateMachine;

        [SerializeField] Rigidbody2D rigidbody;

        [SerializeField] float moveSpeed = 1.0f;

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