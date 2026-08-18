using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soldier_DeathState : BaseState
{
    private SoldierBehavior _soldier;

    public Soldier_DeathState(SoldierBehavior soldier)
    {
        _soldier = soldier;
    }

    public override void EnterState()
    {
        _soldier.ChangeStateEnum(SoldierState.Death);
        Debug.Log("itsFuckingdead");
    }

    public override void UpdateState()
    {
        
    }
}
