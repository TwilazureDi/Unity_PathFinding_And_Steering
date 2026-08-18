using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.Image;

public class LeaderBehavior : Entity
{
    public Leader_IdleState idlestate;
    public Leader_PathState pathstate;
    public Leader_DeathState deathstate;
    public Leader_AttackState attackstate;

    [SerializeField] private bool _seeingEnemy;
    [SerializeField] private Entity _searchedEnemy;
    [SerializeField] private LeaderStates _state;
    [SerializeField] private LayerMask _obstacleLayer;



    // Start is called before the first frame update

    public Entity searchedEnemy { get => _searchedEnemy; set => _searchedEnemy = value; }
    public bool seeingEnemy { get => _seeingEnemy; }
    public LeaderStates state { get => state; }

    private void Awake()
    {
       
        idlestate = new Leader_IdleState(this);
        pathstate = new Leader_PathState(this);
        deathstate = new Leader_DeathState(this);
        attackstate = new Leader_AttackState(this);
        _statComponent = this.GetComponent<StatsComponent>();
        _statComponent.CheckState += CheckIfDead;

        _currentState = idlestate;
      
    }
    void Start()
    {
        GetTheLastNode();
        _mat = _skinnedMeshRenderer.materials[1];
        GameManager.Instance.AddtoList(this.gameObject);

        _currentState.EnterState();
    }

    // Update is called once per frame
    void Update()
    {
        _currentState.UpdateState();
        GetTheLastNode();
     
    }

    private void CheckIfDead(HealthStates state)
    {
        if (state == HealthStates.Death)
        {
            _isDead = true;
            Ondead?.Invoke();
        }
        

    }

    /// <summary>
    /// Esto solo es utilizado para tener una via visual en inspector del estado actual
    /// </summary>
    public void ChangeStateEnum( LeaderStates state)
    {
        _state = state;
    }

    protected override void GetTheLastNode()
    {
        base.GetTheLastNode();
        if(faction == NPCTypes.lizards)
        {
            GameManager.Instance.lizardLeaderLastNode = _actualNode;
        }
        else if(faction == NPCTypes.mouses)
        {
            GameManager.Instance.mouseLeaderLastNode = _actualNode;
        }
    }

    public void AttackFoV()
    {
        _seeingEnemy = false;
        if (_searchedEnemy == null) return;

        Vector3 origin = transform.position + Vector3.up;
        Vector3 target = _searchedEnemy.transform.position + Vector3.up;
        Vector3 dir = target - origin;

        if (dir.sqrMagnitude > dataMov.fovRadius * dataMov.fovRadius) return;
        //--- Field of View ----
        if (Vector3.Angle(transform.forward, dir) > dataMov.fovAngle / 2) return;
        //--- Line Of Sight ----
        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, dir.magnitude, _obstacleLayer))
        {
            Debug.DrawLine(origin, hit.point, Color.white);
        }
        else
        {
            _seeingEnemy = true;
            Debug.DrawLine(origin, target, Color.red);
            if(_searchedEnemy.isDead) searchedEnemy = null;
        }


    }

   
    public void RealizeAttack()
    {
        if(_searchedEnemy != null)
        {
            OnAttack?.Invoke();
            _searchedEnemy.TakeDamage(ReturnDamageDealt());
            _attackTimer = DamageCooldown();
        }
      
    }

  

}
