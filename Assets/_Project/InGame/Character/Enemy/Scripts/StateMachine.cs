using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StateMachine
{
    // このステートマシンで稼働させる状態のリスト。
    HashSet<IState> states = new();

    // 現在動作している状態
    IState currentState;

    /// <summary>
    /// 引数の状態を稼働させる状態として登録する
    /// </summary>
    /// <param name="state"></param>
    public void Register(IState state)
    {
        states.Add(state);
    }

    public void ChangeState<TState>() where TState : IState
    {
        // 登録済みのリストの中から指定した型の
        // 状態があるか探す
        IState newState = states.First( x  => x.GetType() == typeof(TState));

        // 現在の状態の終了処理を呼び出す
        currentState?.Exit();

        currentState = newState;

        // 新しい状態の開始処理を呼び出す
        currentState?.Enter();
    }

    public void Update()
    {
        // 現在の状態の更新処理を呼び出す
        currentState?.Update(this);
    }
}

