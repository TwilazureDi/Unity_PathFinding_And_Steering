using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PF_NodeV2 : MonoBehaviour
{
    [SerializeField] private LayerMask _obstacleMask;
    public float cost = 1;
    public bool isBlocked = false;
    [SerializeField] private List<PF_NodeV2> _neighbors = new();
    private GridXZPFNode _grid = default;
    [SerializeField] private int _x = 0, _y = 0;


    public List<PF_NodeV2> GetNeightbors()
    {
        if (_neighbors.Count != 0) return _neighbors;
        PF_NodeV2 neighbor = _grid.GetGridObject(_x, _y - 1); //Up
        if (neighbor) _neighbors.Add(neighbor);
        neighbor = _grid.GetGridObject(_x + 1, _y); //Right
        if (neighbor) _neighbors.Add(neighbor);
        neighbor = _grid.GetGridObject(_x, _y + 1); //Down
        if (neighbor) _neighbors.Add(neighbor);
        neighbor = _grid.GetGridObject(_x - 1, _y); //Left
        if (neighbor) _neighbors.Add(neighbor);

        return _neighbors;
    }

    public void Initialize(int x, int y, Vector3 pos, GridXZPFNode grid)
    {
        _x = x;
        _y = y;
        transform.position = pos;
        _grid = grid;
        CheckisBlocked();
    }

    public void ChangeState(bool blocked)
    {
        if (blocked)
        {
            isBlocked = true;
           // GameManager.Instance.PaintGameObject(gameObject, Color.black);
        }
        else
        {
            isBlocked = false;
            //GameManager.Instance.PaintGameObject(gameObject, Color.white);
        }


    }

    private void CheckisBlocked()
    {
        Collider[] sphereHit = Physics.OverlapSphere(gameObject.transform.position, 0.8f, _obstacleMask);
        foreach (Collider collider in sphereHit)
        {
            if (collider)
            {
                ChangeState(true);
                break;
            }
            else
            {
                ChangeState(false);
            }
        }


    }


}
