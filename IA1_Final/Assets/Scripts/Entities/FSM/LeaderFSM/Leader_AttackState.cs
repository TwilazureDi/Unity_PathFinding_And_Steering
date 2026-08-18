using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leader_AttackState : BaseState
{
    private LeaderBehavior _leader;
  

    public Leader_AttackState(LeaderBehavior leader)
    {
        _leader = leader;
    }

    public override void EnterState()
    {
        _leader.ChangeStateEnum(LeaderStates.Attack);
        _leader.ResetTime();
        _leader.SearchingPath(_leader.actualNode, _leader.goalNode);
    }

    public override void UpdateState()
    {
        _leader.AttackFoV();

        if(_leader.searchedEnemy)
        {
            if (_leader.seeingEnemy)
            {
                PursuitEnemy();
            }
            else
            {
                if (Vector3.Distance(_leader.transform.position, _leader.goalNode.transform.position) < 1f)
                {
                    _leader.goalNode = _leader.searchedEnemy.actualNode;
                    _leader.SwitchState(_leader.attackstate); //vuelve a buscar el enemigo con pathfinding
                    Debug.Log("Llegaste al nodo buscado");
                }
                else
                {
                    _leader.FollowPath();
                }
            }
        }
        else
        {
            _leader.SwitchState(_leader.idlestate);
        }
       
        
    }

    private void PursuitEnemy()
    {
        Debug.Log("Enter on pursuit");
        if(!_leader.ObstacletoAvoid(_leader.dataMov.obstacleLayer) && Vector3.Distance(_leader.transform.position, _leader.searchedEnemy.transform.position) > 1)
        {
            _leader.AddForce(_leader.Pursuit(_leader.searchedEnemy));
            _leader.OnUpdate();
        }
        else
        {
            _leader.RunAttackTimer();
            //rotation
            Vector3 dir = _leader.searchedEnemy.transform.position - _leader.transform.position;
            dir.y = 0;
            if (dir.sqrMagnitude != 0f)
            {
                Quaternion rotation = Quaternion.LookRotation(dir);
                _leader.transform.rotation = Quaternion.Slerp(_leader.transform.rotation, rotation, 4 * Time.deltaTime);
            }

            //attack
            if (_leader.CanAttack())
            {
               _leader.RealizeAttack();
            }
        }
    }

   
}
