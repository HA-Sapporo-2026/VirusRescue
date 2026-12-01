using UnityEngine;

public interface IState
{
    void Enter();   // 状態に入った時に呼ばれる処理
    void Exit();    // 状態から抜けた時に呼ばれる処理
    void Update(StateMachine stateMachine);  // 状態の更新処理
}
