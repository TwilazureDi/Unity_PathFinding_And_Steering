using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PriorityQueue 
{
    Dictionary<PF_NodeV2, float> _allNodes = new Dictionary<PF_NodeV2, float>();

    public int Count { get { return _allNodes.Count; } }

    public void Put(PF_NodeV2 node, float cost)
    {
        if (_allNodes.ContainsKey(node)) _allNodes[node] = cost;
        else _allNodes.Add(node, cost);
    }

    public PF_NodeV2 Get()
    {
        PF_NodeV2 node = null;
        float lowestValue = Mathf.Infinity;

        // [node, 10] [node, 2]
        foreach (var item in _allNodes)
        {
            if (item.Value < lowestValue)
            {
                lowestValue = item.Value;
                node = item.Key;
            }
        }
        _allNodes.Remove(node);
        return node;
    }
}
