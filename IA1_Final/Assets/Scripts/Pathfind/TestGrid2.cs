using CodeMonkey.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TestGrid2 : MonoBehaviour
{

    private PathfindingV2 _pathfinding;
    [SerializeField] private GridXZPFNode _grid;
    private bool _switch;
    List<PF_NodeV1> path;
    [SerializeField] GameObject _nodePrefab;

    [SerializeField] PF_NodeV2 _node;
    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit raycastHit))
            {
                Vector3 mousePosition = raycastHit.point;
                _grid.GetXZ(mousePosition, out int x, out int z);
                Debug.Log("Select Node: "+ x+" "+z);
                _node = _grid.GetGridObject(x, z);
                   
               /* if(path != null)
                {
                    for(int i = 0; i < path.Count - 1; i++)
                    {
            

                        Vector3 posA = _grid.GetWorldposition(path[i].x, path[i].z);
                        Vector3 posB = _grid.GetWorldposition(path[i + 1].x, path[i + 1].z);

                        float cellzie = _grid.GetCellSize();
                        Vector3 centerOffset = new Vector3(cellzie, 0, cellzie)* 0.5f;

                        Debug.DrawLine(posA + centerOffset, posB + centerOffset, Color.green, 2f);

                    }
                }*/
                
            }

            
        }
    }
}
