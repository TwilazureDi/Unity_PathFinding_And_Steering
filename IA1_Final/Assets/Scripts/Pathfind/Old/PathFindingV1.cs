using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PathFindingV1
{

    private const int STRAIGHT_MOV_COST = 10;
    private const int DIAGONAL_MOV_COST = 14;

    public static PathFindingV1 Instance { get; private set; }

    private GridXZGeneric<PF_NodeV1> _grid;
    private List<PF_NodeV1> _openlist;
    private List<PF_NodeV1> _closelist;
    
    public PathFindingV1(int width, int height, Vector3 gridPos)
    {
        Instance = this;
        _grid = new GridXZGeneric<PF_NodeV1>(width, height, 10f, gridPos, (GridXZGeneric<PF_NodeV1> g,int x, int z) => new PF_NodeV1(g,x,z));
    }



    public List<PF_NodeV1> FindPathThetaStar(int startX, int startZ, int endX,int endZ)
    {
        PF_NodeV1 startnode = _grid.GetGridObject(startX, startZ);
        PF_NodeV1 endnode = _grid.GetGridObject(endX, endZ);

        if (startnode == null || endnode == null) return null;

        _openlist = new List<PF_NodeV1> { startnode };
        _closelist = new List<PF_NodeV1>();

        for (int x = 0; x < _grid.GetWidth(); x++)
        {
            for (int z = 0; z < _grid.GetHeight(); z++)
            {
                PF_NodeV1 pfNode = _grid.GetGridObject(x, z);
                pfNode.gCost = Mathf.Infinity;
                pfNode.CalculateFCost();
                pfNode.cameFromNode = null;
            }
        }

        startnode.gCost = 0;
        startnode.hCost = EuclideanDistance(startnode, endnode);
        startnode.CalculateFCost();

        while(_openlist.Count > 0)
        {
            PF_NodeV1 currentNode = GetLowestFCostNode(_openlist);
            if(currentNode == endnode)
            {
                return CalculatePath(endnode);
            }

            _openlist.Remove(currentNode);
            _closelist.Add(currentNode);

            foreach(PF_NodeV1 neighbourNode in GetNeightBourList(currentNode))
            {
                if (_closelist.Contains(neighbourNode)) continue;
                if(!neighbourNode.isWalkable)
                {
                    _closelist.Add(neighbourNode);
                    continue;
                }

                //--- //
                if (currentNode.cameFromNode != null && LineOfSight(currentNode.cameFromNode, neighbourNode)) //Salta al nodo siguiente del siguiente para suavizar la trayectioria
                {
                  PF_NodeV1 parentNode = currentNode.cameFromNode;
                    float newGCost = parentNode.gCost + EuclideanDistance(parentNode, neighbourNode);
                    if(newGCost < neighbourNode.gCost)
                    {
                        neighbourNode.cameFromNode = parentNode;
                        neighbourNode.gCost = newGCost;
                        neighbourNode.hCost = EuclideanDistance(neighbourNode, endnode);
                        neighbourNode.CalculateFCost();
                        if(!_openlist.Contains(neighbourNode)) _openlist.Add(neighbourNode);
                    }
                }
                else //Calculo normal como A Star
                {
                    float tentativeGCost = currentNode.gCost + EuclideanDistance(currentNode, neighbourNode);
                    if(tentativeGCost < neighbourNode.gCost)
                    {
                        neighbourNode.cameFromNode = currentNode;
                        neighbourNode.gCost = tentativeGCost;
                        neighbourNode.hCost = EuclideanDistance(neighbourNode, endnode);
                        neighbourNode.CalculateFCost();

                        if(!_openlist.Contains(neighbourNode)) _openlist.Add(neighbourNode);
                    }
                }

            }


        }

        return null;

    }


    private bool LineOfSight(PF_NodeV1 nodeA, PF_NodeV1 nodeB)
    {
        int aX = nodeA.x;
        int aZ = nodeA.z;
        int bX = nodeB.x;
        int bZ = nodeB.z;

        int distX = Mathf.Abs(aX - bX); //distancia horizontal
        int distZ = -Mathf.Abs(aZ - bZ); //distancia vertical
        int stepX = aX < bX ? 1 : -1; // if(ax < bx) sx = 1; else sx = -1; | 1 detecha/arriba. -1 izquierda/abajo
        int stepZ = aZ < bZ ? 1 : -1;
        int diff = distX - distZ;

        while(true)
        {
            PF_NodeV1 nodeCheck = _grid.GetGridObject(aX, aZ);
            if (nodeCheck != null || !nodeCheck.isWalkable) return false; //verificar si el nodo esta disponible

            if (aX == bX && aZ == bZ) break;

            int diff2 = 2 * diff;
            if (diff2 >= distZ)
            {
                diff += distZ;
                aX += stepX;
            }
            if (diff2 <= distX)
            {
                diff += distX;
                aZ += stepZ;
            }

        }
        return true;

 
       /*if (x0 < x1) sx = 1;
        else sx = -1;*/
    }

    private float EuclideanDistance (PF_NodeV1 a, PF_NodeV1 b)
    {
        return Vector3.Distance(new Vector3 (a.x, 0, a.z), new Vector3(b.x,0, b.z));
    }



    #region FindPathAStar
    public List<Vector3> FindPathAStar(Vector3 startWorldPos, Vector3 endWorldPos)
    {
        _grid.GetXZ(startWorldPos, out int startX, out int startZ);
        _grid.GetXZ(endWorldPos, out int endX, out int endZ);

        List<PF_NodeV1> path = FindPathAStar(startX, startZ, endX, endZ);
        if (path != null) { return null; }
        else
        {
            List<Vector3> vectorPath = new List<Vector3>();
            foreach (PF_NodeV1 pfNode in path)
            {
                vectorPath.Add(new Vector3(pfNode.x, pfNode.z) * _grid.GetCellSize() + Vector3.one * _grid.GetCellSize() * 0.5f);
            }
            return vectorPath;
        }
    }

    public List<PF_NodeV1> FindPathAStar(int startX, int startZ, int endX, int endZ)
    {

        PF_NodeV1 startnode = _grid.GetGridObject(startX, startZ);
        PF_NodeV1 endnode = _grid.GetGridObject(endX, endZ);

        if (startnode == null || endnode == null) return null;

        _openlist = new List<PF_NodeV1> { startnode };
        _closelist = new List<PF_NodeV1>();


        for (int x = 0; x < _grid.GetWidth(); x++)
        {
            for (int z = 0; z < _grid.GetHeight(); z++)
            {
                PF_NodeV1 pfNode = _grid.GetGridObject(x, z);
                pfNode.gCost = 999999999;
                pfNode.CalculateFCost();
                pfNode.cameFromNode = null;
            }
        }


        startnode.gCost = 0;
        startnode.hCost = ManhattanHeuristic(startnode, endnode);
        startnode.CalculateFCost();


        while (_openlist.Count > 0)
        {
            PF_NodeV1 currentNode = GetLowestFCostNode(_openlist);
            if (currentNode == endnode)
            {
                return CalculatePath(endnode);
            }

            _openlist.Remove(currentNode);
            _closelist.Add(currentNode);

            foreach (PF_NodeV1 neighbourNode in GetNeightBourList(currentNode))
            {
                if (_closelist.Contains(neighbourNode)) continue;
                if (!neighbourNode.isWalkable)
                {
                    _closelist.Add(neighbourNode);
                    continue;
                }

                float tentativeGCost = currentNode.gCost + ManhattanHeuristic(currentNode, neighbourNode);
                if (tentativeGCost < neighbourNode.gCost)
                {
                    neighbourNode.cameFromNode = currentNode;
                    neighbourNode.gCost = tentativeGCost;
                    neighbourNode.hCost = ManhattanHeuristic(neighbourNode, endnode);
                    neighbourNode.CalculateFCost();

                    if (!_openlist.Contains(neighbourNode))
                    {
                        _openlist.Add(neighbourNode);
                    }
                }
            }
        }

        //fuera de los nodos de la lista disponible
        return null;
    }




    private List<PF_NodeV1> CalculatePath(PF_NodeV1 endNode)
    {
        List<PF_NodeV1> path = new List<PF_NodeV1>();
        path.Add(endNode);
        PF_NodeV1 currentNode = endNode;
        while (currentNode.cameFromNode != null)
        {
            path.Add(currentNode.cameFromNode);
            currentNode = currentNode.cameFromNode;

        }
        path.Reverse();
        return path;
    }

    private int ManhattanHeuristic(PF_NodeV1 a, PF_NodeV1 b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int zDistance = Mathf.Abs(a.z - b.z);
        int remaining = Mathf.Abs(xDistance - zDistance);
        return DIAGONAL_MOV_COST * Mathf.Min(xDistance, zDistance + STRAIGHT_MOV_COST * remaining);
    }

    private PF_NodeV1 GetLowestFCostNode(List<PF_NodeV1> pathNodeList)
    {
        PF_NodeV1 lowestFCostNode = pathNodeList[0];
        for (int i = 1; i < pathNodeList.Count; i++)
        {
            if (pathNodeList[i].fCost < lowestFCostNode.fCost)
            {
                lowestFCostNode = pathNodeList[i];
            }
        }

        return lowestFCostNode;

    }
    #endregion


    #region GettersFunctions
    public GridXZGeneric<PF_NodeV1> GetGrid()
    {
        return _grid;
    }
    public PF_NodeV1 GetNode(int x, int z)
    {
        return _grid.GetGridObject(x, z);
    }

    private List<PF_NodeV1> GetNeightBourList(PF_NodeV1 currentNode)
    {
        List<PF_NodeV1> neighbourList = new List<PF_NodeV1>();

        if (currentNode.x - 1 >= 0)
        {
            // Left
            neighbourList.Add(GetNode(currentNode.x - 1, currentNode.z));
            // Left Down
            if (currentNode.z - 1 >= 0) neighbourList.Add(GetNode(currentNode.x - 1, currentNode.z - 1));
            // Left Up
            if (currentNode.z + 1 < _grid.GetHeight()) neighbourList.Add(GetNode(currentNode.x - 1, currentNode.z + 1));
        }
        if (currentNode.x + 1 < _grid.GetWidth())
        {
            // Right
            neighbourList.Add(GetNode(currentNode.x + 1, currentNode.z));
            // Right Down
            if (currentNode.z - 1 >= 0) neighbourList.Add(GetNode(currentNode.x + 1, currentNode.z - 1));
            // Right Up
            if (currentNode.z + 1 < _grid.GetHeight()) neighbourList.Add(GetNode(currentNode.x + 1, currentNode.z + 1));
        }
        // Down
        if (currentNode.z - 1 >= 0) neighbourList.Add(GetNode(currentNode.x, currentNode.z - 1));
        // Up
        if (currentNode.z + 1 < _grid.GetHeight()) neighbourList.Add(GetNode(currentNode.x, currentNode.z + 1));

        return neighbourList;
    } 
    #endregion


}
