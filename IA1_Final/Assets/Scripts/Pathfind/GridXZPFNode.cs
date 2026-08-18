using CodeMonkey.Utils;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GridXZPFNode : MonoBehaviour
{
    public event EventHandler<OnGridValueChangedEventArgs> OnGridValueChanged;
    public class OnGridValueChangedEventArgs : EventArgs { public int x; public int z; }

    [SerializeField] private int _width;
    [SerializeField] private int _height;
    [SerializeField] private float _cellSize;
    [SerializeField] private GameObject[,] _gridArray;
    [SerializeField] private Vector3 _originPosition;
    [SerializeField] private GameObject _prefab;

    private void Start()
    {
        _originPosition = transform.position;
        CreateGrid();
    }

    public void CreateGrid()
    {

        _gridArray = new GameObject[_width, _height];

        for(int x = 0; x < _gridArray.GetLength(0); x++)
        {
            for(int z = 0; z < _gridArray.GetLength(1); z++)
            {
                GameObject prefab = Instantiate(_prefab);
                _gridArray[x, z] = prefab;
                prefab.GetComponent<PF_NodeV2>().Initialize(x, z, SetNodePos(x, z), this);  
            }
        }

        bool debug = true;
        if (debug) //Debug Visual
        {
           
            for (int x = 0; x < _gridArray.GetLength(0); x++)
            {
                for (int z = 0; z < _gridArray.GetLength(1); z++)
                {
                    Debug.DrawLine(GetWorldposition(x, z), GetWorldposition(x, z + 1), Color.white, 100f);
                    Debug.DrawLine(GetWorldposition(x, z), GetWorldposition(x + 1, z), Color.white, 100f);

                }
            }
            Debug.DrawLine(GetWorldposition(0, _height), GetWorldposition(_width, _height), Color.white, 100f);
            Debug.DrawLine(GetWorldposition(_width, 0), GetWorldposition(_width, _height), Color.white, 100f);

            
        }

    }

   private Vector3 SetNodePos(int x, int z)
    {
        return GetWorldposition(x, z) + new Vector3(_cellSize, 0, _cellSize)*0.5f;
    }

    public int GetWidth()
    {
        return _width;
    }

    public int GetHeight()
    {
        return _height;
    }

    public float GetCellSize()
    {
        return _cellSize;
    }

    public Vector3 GetWorldposition(int x, int z)
    {
        return new Vector3(x, 0, z) * _cellSize + _originPosition;
    }

    public void GetXZ(Vector3 worldPosition, out int x, out int z)
    {
        x = Mathf.FloorToInt((worldPosition - _originPosition).x / _cellSize);
        z = Mathf.FloorToInt((worldPosition - _originPosition).z / _cellSize);
    }

    public PF_NodeV2 GetGridObject(int x, int z)
    {
        if (x >= 0 && z >= 0 && x < _width && z < _height)
        {
            PF_NodeV2 nodeToReturn = _gridArray[x, z].GetComponent<PF_NodeV2>();
            if(!nodeToReturn.isBlocked) return nodeToReturn;
            else return null;
        }

        else return null;
    }

    public PF_NodeV2 GetGridObject(Vector3 worldPosition)
    {
        int x, z;
        GetXZ(worldPosition, out x, out z);
        return GetGridObject(x, z);
    }
}
