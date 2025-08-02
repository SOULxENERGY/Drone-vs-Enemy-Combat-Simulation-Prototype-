using System.Collections.Generic;
using UnityEngine;

public class FSM<TContext>
{
    public FsmBaseState<TContext> CurrentState { get; private set; }
    public List<FsmBaseState<TContext>> CurrentStates { get; private set; } = new List<FsmBaseState<TContext>>();
    public bool MultiStateEnabled = false;


    public void ChangeState(FsmBaseState<TContext> newState, TContext context)
    {
        if (MultiStateEnabled)
        {
            Debug.LogWarning("ChangeState is ignored in MultiState mode. Use AddState or RemoveState instead.");
            return;
        }

        CurrentState?.LeaveState(context);
        CurrentState = newState;
        CurrentState?.EnterState(context);
    }

    
    public void AddState(FsmBaseState<TContext> newState, TContext context)
    {
        if (!MultiStateEnabled)
        {
            Debug.LogWarning("AddState is only available in MultiState mode.");
            return;
        }

        if (!CurrentStates.Contains(newState))
        {
            CurrentStates.Add(newState);
            newState.EnterState(context);
        }
    }

   
    public void RemoveState(FsmBaseState<TContext> state, TContext context)
    {
        if (!MultiStateEnabled)
        {
            Debug.LogWarning("RemoveState is only available in MultiState mode.");
            return;
        }

        if (CurrentStates.Contains(state))
        {
            state.LeaveState(context);
            CurrentStates.Remove(state);
        }
    }

   
    public void Update(float deltaTime, TContext context)
    {
        if (MultiStateEnabled)
        {
            foreach (var state in CurrentStates)
            {
                state.UpdateState(deltaTime, context);
            }
        }
        else
        {
            CurrentState?.UpdateState(deltaTime, context);
        }
    }


    public void FixedUpdate(float fixedDeltaTime, TContext context)
    {
        if (MultiStateEnabled)
        {
            foreach (var state in CurrentStates)
            {
                state.FixedUpdateState(fixedDeltaTime, context);
            }
        }
        else
        {
            CurrentState?.FixedUpdateState(fixedDeltaTime, context);
        }
    }
}
