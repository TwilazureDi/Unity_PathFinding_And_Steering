using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PF_NodeV1
{ 
  
    private GridXZGeneric<PF_NodeV1> _grid;
    private int _x;
    private int _z;

    public int x { get => _x; }
    public int z {  get => _z; }

    public float gCost; //Generated Cost
    public float hCost; //Heuristic cost
    public float fCost; //final cost
    public bool isWalkable;

    public PF_NodeV1 cameFromNode;

    public PF_NodeV1(GridXZGeneric<PF_NodeV1> grid, int x, int z)
    {
        this._grid = grid;
        this._x = x;
        this._z = z;
        isWalkable = true;
    }

    public void SetIsWalkable(bool isWalkable)
    {
        this.isWalkable = isWalkable;
        _grid.TriggerOnValueChanged(_x, _z);
    }

    public void CalculateFCost()
    {
        fCost = gCost + hCost;
    }

    public override string ToString()
    {
        return _x + "," + _z;
    }
}
