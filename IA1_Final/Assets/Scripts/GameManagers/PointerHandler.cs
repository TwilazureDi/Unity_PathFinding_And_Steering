using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointerHandler : MonoBehaviour
{


    [Header("Touch Settings")]
    [SerializeField] LayerMask _groundMask;
    [SerializeField] float _radius;
    [SerializeField] float _touchTime;
    Vector3 _point;
    bool _seeingTouch;


    public static event Action OnmouseOverExit;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) ClickEntity();
        MouseWandering();

    }


    private void MouseWandering()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            var prop = hit.transform.gameObject;
            if (prop.TryGetComponent<ITouchable>(out ITouchable touchedProp))
            {
                touchedProp.OnMouseOver();
            }
            else
            {
                OnmouseOverExit?.Invoke();
            }
        }
    }

    private void ClickEntity()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            var prop = hit.transform.gameObject;
            if (prop.TryGetComponent<ITouchable>(out ITouchable touchedProp))
            {
                touchedProp.OnSelect();
            }
            else
            {
                Debug.Log("No se detecto nada");
            }

        }

    }

    private void Order()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            var prop = hit.transform.gameObject;
            if (prop.TryGetComponent<ITouchable>(out ITouchable touchedProp))
            {
                touchedProp.OnSelect();
            }
            else
            {
                Debug.Log("No se detecto nada");
            }

        }

    }

    private IEnumerator touchTimer(float time)
    {
        _seeingTouch = true;
        yield return new WaitForSeconds(time);
        _seeingTouch = false;
    }


    private void OnDrawGizmos()
    {
        if (_seeingTouch)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(_point, _radius);
        }
        else
        {
            Gizmos.color = Color.clear;
            Gizmos.DrawSphere(_point, _radius);
        }
    }



}
