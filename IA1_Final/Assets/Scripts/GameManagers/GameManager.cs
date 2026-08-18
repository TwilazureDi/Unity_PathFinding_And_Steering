using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Entity;

public class GameManager : MonoBehaviour
{
    [Header("Grid")]
    [SerializeField]  GridXZPFNode _grid;

    [Header("Leaders and npcs")]
    public PF_NodeV2 lizardLeaderLastNode;
    public PF_NodeV2 mouseLeaderLastNode;
    //---
    public PF_NodeV2 lizardBaseNode;
    public PF_NodeV2 mouseBaseNode;

    public List<GameObject> viewableEntities;

    [Header("Touch things")]
    [SerializeField] LeaderBehavior _selectedLeader;
    [SerializeField] Entity _selectedEnemy;
    [SerializeField] NPCTypes _Actualtype;
    [SerializeField] PF_NodeV2 _selectedNode;

    public Action ObstaclesChange;

    public static GameManager Instance;

    public PathfindingV2 pathfinding;

    private void Awake()
    {
        if (!Instance) Instance = this;
        else Destroy(gameObject);

    }

    private void Start()
    {
        pathfinding = new PathfindingV2();
    }
    // ||Seleccion y ordenes||
    //Raycast para seleccionar un lider o un nodo. Seleccionar un nodo antes que un lider no hara nada. 
    //Click izquierdo para seleccionar un lider y dar una orden tocando un lugar o un enemigo, una vez haga una orden se borra el lider y el nodo seleccionado.
    //Volver a tocar una unidad mientras realiza una orden, no la detendra. Darle una nueva orden sobreescribira la anterior. 
    //No puede seleccionarse obstaculos, de hacer click en un lugar asi cancelara la orden actual.
    //el raycast debe ignorar unidades aliadas, seleccionando un nodo en su lugar. 
    //El click derecho es para borrar la unidad seleccionada. 

    // || Efectos y feedback||
    //Seleccionando un lider cambiara el outline a blanco hasta que le des una orden, si seleccionas un nodo, en el lugar donde estuvo el nodo tirara un pequeno vfx de click
    // si seleccionas un enemigo, su outline se tornara rojo unos segundos para volver a negro y se dirigira hacia el.
    //Tocar un obstaculo no realizara el vfx de click
    //Tocar un soldado o el suelo sin haber seleccionado un lider debera soltar un vfx de tap
    //Si hay presupuesto, cambiar el mouser a rojo o algo que indique que no se puede clickear


    private void Update()
    {
        Pointer();
    }


    private void Pointer()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
               if(_selectedLeader == null)
               {
                    LeaderSelect(hit);
               }

               else
               {
                    if (hit.collider.gameObject.TryGetComponent<Entity>(out Entity entity) && entity.faction != _Actualtype && !entity.isDead)
                    {
                        EnemySelect(entity);
                    }
                    else
                    {
                        NodeSelect(hit);
                    }


               }
               
             
                
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            DeselectAll();
        }
    }


    private void LeaderSelect(RaycastHit hit)
    {
        if (hit.collider.gameObject.TryGetComponent<LeaderBehavior>(out LeaderBehavior leader) )
        {
            if(leader.isDead)
            {
                NodeSelect(hit); return;
            }


            _selectedLeader = leader;
            _Actualtype = leader.faction;
            _selectedLeader.ChangeOutlineWhite(_selectedLeader.mat);
        }
        else
        {
            Debug.Log("do nothing in LeaderSelect");
            DeselectAll();
        }
    }

    private void EnemySelect(Entity enemy)
    {
        if(_selectedLeader != null)
        {
            _selectedEnemy = enemy;
            OutlineRed(_selectedEnemy, 1);

            _selectedLeader.searchedEnemy = _selectedEnemy;
            _selectedLeader.goalNode = _selectedEnemy.actualNode;
            _selectedLeader.SwitchState(_selectedLeader.attackstate);
            StartCoroutine(DeselectDelay(0.2f));

        }
        else
        {
            DeselectAll();
        }
    }

    private void NodeSelect(RaycastHit hit)
    {
        if( _selectedLeader != null )
        {
            Vector3 mousePosition = hit.point;
            _grid.GetXZ(mousePosition, out int x, out int z);
                _selectedNode = _grid.GetGridObject(x, z);
            if (_selectedNode == null) return;
            Debug.Log("Select Node: " + x + " " + z);

            MoveToNode();
            StartCoroutine(DeselectDelay(0.2f));
        }
        else
        {
            Debug.Log("do nothing in Node Select");
            DeselectAll();
        }
    }

    private void MoveToNode()
    {
        _selectedLeader.goalNode = _selectedNode;
        _selectedLeader.SwitchState(_selectedLeader.pathstate);
        _selectedLeader.ChangeOutlineBlack(_selectedLeader.mat);

    

    }

    private void OutlineRed(Entity enemy, float timer)
    {
        StartCoroutine(outlineRedCoroutine(enemy, timer));
    }

    IEnumerator outlineRedCoroutine(Entity enemy, float timer)
    {
        enemy.ChangeOutlineRed(enemy.mat);

        yield return new WaitForSeconds(timer);

        enemy.ChangeOutlineBlack(enemy.mat);
    }

    public void AddtoList(GameObject entity)
    {
        viewableEntities.Add(entity);
    }
    private IEnumerator DeselectDelay(float time)
    {
        yield return new WaitForSeconds(time);

        DeselectAll();
    }

    public void DeselectAll()
    {
        if( _selectedLeader != null) _selectedLeader.ChangeOutlineBlack(_selectedLeader.mat);

        _selectedLeader = null;
        _selectedNode = null;
        Debug.Log("enter on deselect all");
    }

    public void PaintGameObject(GameObject obj, Color color)
    {
        obj.GetComponent<Renderer>().material.color = color;
    }
}
