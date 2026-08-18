using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Soldier_FollowState : BaseState
{
    SoldierBehavior _soldier;


    //Este estado inicial debe servir para transicionar a diversos estados:
    // prioridad 0: - Al inicio chequeara cuanta vida tiene actualmente. Si tiene menos de cierta cantidad, cambiara a RecoverState.  (realizado como evento en el soldierbehavior)

    // prioridad 1: - Si ve un enemigo mientras esta quieto, cambiara al pursuit state. 
    // prioridad 2: - Al estar a x cantidad de distancia de su lider dentro de su fov, no hara nada. 
    // prioridad 3: - si el lider se aleja dentro de su fov, cambiara al followState 
    // prioridad 4: - si el lider se aleja y lo pierde de vista, cambiara al SearchState
    public Soldier_FollowState(SoldierBehavior soldier)
    {
        _soldier = soldier;
    }

    public override void EnterState()
    {
        if (_soldier.GetHealthState() == HealthStates.Damaged)
        {
            _soldier.SwitchState(_soldier.recoverState);
        }
        _soldier.ChangeStateEnum(SoldierState.Follow);

    }

    public override void UpdateState()
    {
        _soldier.FoV();
        FollowLeader();
        AnotherSearchCheck();
       
    }

    private void AnotherSearchCheck()
    {
        if(!_soldier.leader && !_soldier.enemy )
        {
            _soldier.DelaySearchState(1f);
        }
        if(_soldier.enemy)
        {
            _soldier.SwitchState(_soldier.pursuitState);
        }
    }

    private void FollowLeader()
    {
        if(_soldier.leader != null)
        {
            if(!_soldier.ObstacletoAvoid(_soldier.dataMov.obstacleLayer) && Vector3.Distance(_soldier.transform.position, _soldier.leader.transform.position) > _soldier.separationToLeader)
            {
                _soldier.AddForce(_soldier.Arrive(_soldier.leader.transform.position) + _soldier.Separation() * _soldier.dataMov.SeparationWeight);
                _soldier.OnUpdate();
            }
            else // just look the leader
            {
                Vector3 dir = _soldier.leader.transform.position - _soldier.transform.position;
                dir.y = 0;
                if (dir.sqrMagnitude != 0f)
                {
                    Quaternion rotation = Quaternion.LookRotation(dir);
                    _soldier.transform.rotation = Quaternion.Slerp(_soldier.transform.rotation, rotation, 4 * Time.deltaTime);
                }
            }
           
           
        }
    }

   



}
