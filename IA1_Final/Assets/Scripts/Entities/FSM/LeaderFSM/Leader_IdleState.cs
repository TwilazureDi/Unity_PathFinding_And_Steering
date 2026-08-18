using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leader_IdleState : BaseState
{
    private LeaderBehavior _leader;
    public Leader_IdleState(LeaderBehavior leader)
    {
        _leader = leader;
    }
    public override void EnterState()
    {
        _leader.ChangeStateEnum(LeaderStates.idle);
        Debug.Log("enter on Idle");
    }
        

    public override void UpdateState()
    {
        
    }
}
