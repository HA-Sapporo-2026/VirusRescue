using UnityEngine;

public interface IState
{
    /// <summary>
    /// 状態に入った時に呼ばれる処理
    /// </summary>
    void Enter();
    /// <summary>
    /// 状態から抜けた時に呼ばれる処理
    /// </summary>
    void Exit();
    /// <summary>
    /// 状態の更新処理
    /// </summary>
    /// <param name="stateMachine"></param>
    void Update(StateMachine stateMachine);
}
