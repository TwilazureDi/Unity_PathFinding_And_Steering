using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Leader_PathState : BaseState
{

    private LeaderBehavior _leader;
    public Leader_PathState(LeaderBehavior leader)
    {
        _leader = leader;
    }
    public override void EnterState()
    {
        _leader.ChangeStateEnum(LeaderStates.Pathfinding);
        _leader.SearchingPath(_leader.actualNode, _leader.goalNode);

    }

    public override void UpdateState()
    {
        if(Vector3.Distance(_leader.transform.position, _leader.goalNode.transform.position) < 0.5f)
        {
            _leader.SwitchState(_leader.idlestate);
            Debug.Log("Llegaste al nodo buscado");
        }
        else
        {
            _leader.FollowPath();
        }
    }

    private void FollowPath()
    {
        if (_leader.path.Count < 0) { Debug.Log("Sucedio un error en el seguimiento del camino"); return; }

        Vector3 dir = _leader.path[0].transform.position - _leader.transform.position;
        dir.y = 0f;

        if(dir.magnitude < 0.25f && _leader.path[0] != _leader.goalNode) _leader.path.RemoveAt(0);

        if (dir.sqrMagnitude != 0f)
        {
            Quaternion rotation = Quaternion.LookRotation(dir);
            _leader.transform.rotation = rotation;
        }

        _leader.transform.position += dir.normalized * _leader.dataMov.maxSpeed * Time.deltaTime;
    }


    private void SearchingPath(PF_NodeV2 startnode, PF_NodeV2 endnode)
    {
        Debug.Log("Busca el camino solicitado");

        List<PF_NodeV2> searchPath = GameManager.Instance.pathfinding.ConstructThetaStar(startnode, endnode, _leader.dataMov.obstacleLayer);  
        if (searchPath != null )
        {
            SetPath(searchPath);
        }
        else
        {
            Debug.Log("No se pudo encontrar un camino");
        }
    }

    private void SetPath(List<PF_NodeV2> path)
    {
        if (path.Count < 0) {  Debug.Log("Sucedio un error en la busqueda del camino"); return; }

        Debug.Log("establesco un camino para lider: " + _leader.faction.ToString());
        _leader.path = path;
    }
}
