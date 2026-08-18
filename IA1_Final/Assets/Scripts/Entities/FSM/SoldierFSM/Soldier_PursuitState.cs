using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soldier_PursuitState : BaseState
{
    SoldierBehavior _soldier;

    public Soldier_PursuitState(SoldierBehavior soldier)
    {
        _soldier = soldier;
    }
    public override void EnterState()
    {
        if (_soldier.GetHealthState() == HealthStates.Damaged)
        {
            _soldier.SwitchState(_soldier.recoverState);
        }
        _soldier.ChangeStateEnum(SoldierState.Pursuit);
    }

    public override void UpdateState()
    {
        _soldier.FoV();
        PursuitEnemy();
        AnotherSearchCheck();
    }

    private void AnotherSearchCheck()
    {
        if (!_soldier.leader && !_soldier.enemy)
        {
            _soldier.DelaySearchState(5f);
        }
    }

    private void PursuitEnemy()
    {
        if(_soldier.enemy != null)
        {
            if (!_soldier.ObstacletoAvoid(_soldier.dataMov.obstacleLayer) && Vector3.Distance(_soldier.transform.position, _soldier.enemy.transform.position) > 0.6)
            {
                _soldier.AddForce(_soldier.Pursuit(_soldier.enemy));
                _soldier.OnUpdate();
            }
            else //smooth loook.... AND BLEED!
            {
                _soldier.RunAttackTimer();
                //rotation
                Vector3 dir = _soldier.enemy.transform.position - _soldier.transform.position;
                dir.y = 0;
                if (dir.sqrMagnitude != 0f)
                {
                    Quaternion rotation = Quaternion.LookRotation(dir);
                    _soldier.transform.rotation = Quaternion.Slerp(_soldier.transform.rotation, rotation, 4 * Time.deltaTime);
                }

                //attack
                if(_soldier.CanAttack())
                {
                    _soldier.RealizeAttack();
                }
            }
        }
    }

}
