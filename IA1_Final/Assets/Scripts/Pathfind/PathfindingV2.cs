using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathfindingV2 
{

    public List<PF_NodeV2> ConstructPathAStar(PF_NodeV2 startingNode, PF_NodeV2 goalNode)
    {
        if (!startingNode || !goalNode) return null;

        PriorityQueue frontier = new();
        frontier.Put(startingNode, startingNode.cost);//Enqueue = Add

        Dictionary<PF_NodeV2, PF_NodeV2> cameFrom = new();
        cameFrom.Add(startingNode, null);

        Dictionary<PF_NodeV2, float> costSoFar = new();
        costSoFar.Add(startingNode, startingNode.cost);

        while (frontier.Count > 0)
        {
            PF_NodeV2 current = frontier.Get();//Get + Remove

            if (current == goalNode)
            {
                List<PF_NodeV2> path = new();
                PF_NodeV2 nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (PF_NodeV2 next in current.GetNeightbors())
            {
                if (next.isBlocked) continue;
                float dist = Vector3.Distance(goalNode.transform.position, next.transform.position);
                //float dist = ManhattanHeuristic(goalNode.transform.position, next.transform.position);//Con ManhattanHeuristic

                float newCost = costSoFar[current] + dist;
                float priority = newCost + dist;
                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Put(next, priority);
                    cameFrom.Add(next, current);
                    costSoFar.Add(next, newCost);
                }
                else if (newCost < costSoFar[next])
                {
                    frontier.Put(next, priority);
                    cameFrom[next] = current;
                    costSoFar[next] = newCost;
                }
            }
        }

        return null;
    }

    public List<PF_NodeV2> ConstructThetaStar(PF_NodeV2 startingNode, PF_NodeV2 goalNode, LayerMask obstacleLayer)
    {
        List<PF_NodeV2> listnodes = ConstructPathAStar(startingNode, goalNode);
        int current = 0;

        while (current + 2 < listnodes.Count)
        {
            if (LineOfSight(listnodes[current].transform.position, listnodes[current + 2].transform.position, obstacleLayer))
            {
                listnodes.RemoveAt(current + 1);
            }
            else
            {
                current++;
            }
        }
        return listnodes;
    }

    private bool LineOfSight(Vector3 start, Vector3 end, LayerMask obstacleLayer)
    {
        Vector3 dir = end - start;
        return !Physics.Raycast(start, dir, dir.magnitude, obstacleLayer);
    }
}
