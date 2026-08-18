using CodeMonkey.Utils;
using System;
using UnityEngine;

public class GridXZGeneric<T> 
{
    public event EventHandler<OnGridValueChangedEventArgs> OnGridValueChanged;
    public class OnGridValueChangedEventArgs : EventArgs { public int x; public int z; }

    private int _width;
    private int _height;
    private float _cellSize;
    private T[,] _gridArray;
    private Vector3 _originPosition;
    private TextMesh[,] _debugTextArray;

    public GridXZGeneric(int width, int height, float cellSize, Vector3 originPos, Func<GridXZGeneric<T>, int, int, T> createGridObject)
    {
        this._width = width;
        this._height = height;
        this._cellSize = cellSize;
        this._originPosition = originPos;

        _gridArray = new T[width, height];

        for (int x = 0; x < _gridArray.GetLength(0); x++)
        {
            for (int z = 0; z < _gridArray.GetLength(1); z++)
            {
                _gridArray[x, z] = createGridObject(this, x, z);
             
            }
        }



        bool debug = true;
        if (debug) //Debug Visual
            {
                _debugTextArray = new TextMesh[width, height];
                for (int x = 0; x < _gridArray.GetLength(0); x++)
                {
                    for (int z = 0; z < _gridArray.GetLength(1); z++)
                    {
                        Debug.DrawLine(GetWorldposition(x, z), GetWorldposition(x, z + 1), Color.white, 100f);
                        Debug.DrawLine(GetWorldposition(x, z), GetWorldposition(x + 1, z), Color.white, 100f);
                        _debugTextArray[x, z] = UtilsClass.CreateWorldText(_gridArray[x, z]?.ToString(), null, GetWorldposition(x, z) + new Vector3(cellSize, 0, cellSize) * 0.5f, 30, Color.white, TextAnchor.MiddleCenter);
                        _debugTextArray[x, z].transform.rotation = Quaternion.Euler(90, 0, 0);

                    }
                }
                Debug.DrawLine(GetWorldposition(0, height), GetWorldposition(width, height), Color.white, 100f);
                Debug.DrawLine(GetWorldposition(width, 0), GetWorldposition(width, height), Color.white, 100f);

                OnGridValueChanged += (object sender, OnGridValueChangedEventArgs eventArgs) => { _debugTextArray[eventArgs.x, eventArgs.z].text = _gridArray[eventArgs.x, eventArgs.z]?.ToString(); };
            }
        

       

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

    public void TriggerOnValueChanged(int x, int z)
    {
        if (OnGridValueChanged != null) OnGridValueChanged(this, new OnGridValueChangedEventArgs { x = x, z = z });
    }


    public void SetGridObject(int x, int z, T value)
    {
        if (x >= 0 && z >= 0 && x < _width && z < _height)
        {
            _gridArray[x, z] = value;
            _debugTextArray[x, z].text = _gridArray[x, z].ToString();
            if (OnGridValueChanged != null) OnGridValueChanged(this, new OnGridValueChangedEventArgs { x = x, z = z });
        }

    }



    public void SetGridObject(Vector3 worldPosition, T value)
    {
        int x, z;
        GetXZ(worldPosition, out x, out z);
        SetGridObject(x, z, value);
    }

    public T GetGridObject(int x, int z)
    {
        if (x >= 0 && z >= 0 && x < _width && z < _height) return _gridArray[x, z]; 

        else return default(T);
    }

    public T GetGridObject(Vector3 worldPosition)
    {
        int x, z;
        GetXZ(worldPosition, out x, out z);
        return GetGridObject(x, z);
    }
}
