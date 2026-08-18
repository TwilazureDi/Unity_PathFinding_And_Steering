using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soldier_SearchState : BaseState
{
    SoldierBehavior _soldier;

    public Soldier_SearchState(SoldierBehavior soldier)
    {
        _soldier = soldier;
    }

    public override void EnterState()
    {
        if(_soldier.GetHealthState() == HealthStates.Damaged)
        {
            _soldier.SwitchState(_soldier.recoverState);
        }
        _soldier.ChangeStateEnum(SoldierState.Search);
        _soldier.path = null;
        SearchingPath(_soldier.actualNode, _soldier.goalNode);
        

    }
        

    public override void UpdateState()
    {

        if(Vector3.Distance(_soldier.transform.position, _soldier.goalNode.transform.position) < 0.5f)
        {
            _soldier.DelaySearchState(0.3f);
            Debug.Log("llegado al nodo, buscando otra vez al lider" + _soldier.faction);
        }
        else
        {
            FollowPath();
        }

            _soldier.FoV();
    }

   

    private void SearchingPath(PF_NodeV2 startnode, PF_NodeV2 endNode)
    {
        Debug.Log("busco el camino solicitado");
        List<PF_NodeV2> searchPath = GameManager.Instance.pathfinding.ConstructThetaStar(startnode, endNode, _soldier.dataMov.obstacleLayer);
        if(searchPath != null)
        {
            _soldier.path = searchPath;
        }
        else
        {
            Debug.Log("No se encontro un camino");
        }
    }

    private void FollowPath()
    {
        if (_soldier.path.Count < 0) { Debug.Log("Sucedio un error en el seguimiento del camino"); return; }

        Vector3 dir = _soldier.path[0].transform.position - _soldier.transform.position;
        dir.y = 0f;

        if (dir.magnitude < 1f && _soldier.path[0] != _soldier.goalNode) _soldier.path.RemoveAt(0);

        if (dir.sqrMagnitude != 0f)
        {
            Quaternion rotation = Quaternion.LookRotation(dir);
            _soldier.transform.rotation = Quaternion.Slerp(_soldier.transform.rotation, rotation, 4*Time.deltaTime);
        }

        _soldier.transform.position += dir.normalized * _soldier.dataMov.maxSpeed * Time.deltaTime;
    }
}
   
