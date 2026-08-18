using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leader_DeathState : BaseState
{
    private LeaderBehavior _leader;

    public Leader_DeathState( LeaderBehavior leader )
    {
        _leader = leader;
    }

    public override void EnterState()
    {
        _leader.ChangeStateEnum(LeaderStates.Death);
    }

    public override void UpdateState()
    {
        
    }
}
