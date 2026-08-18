using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class SoldierBehavior : Entity
{

    [Header("State Info")]
    [SerializeField] SoldierState _state;

 
    [SerializeField] Entity _enemy;
    [SerializeField] LeaderBehavior _leader;
    [SerializeField] LayerMask _obstacleLayeroforFoV;

    [Tooltip("Aqui debe ir SIEMPRE asignado el lider que corresponda para que no pierda la bendita referencia")]
    public LeaderBehavior leaderNodeHelper; 

    [SerializeField] float _separationToLeader;

    public Soldier_FollowState idleState;
    public Soldier_PursuitState pursuitState;
    public Soldier_RecoverState recoverState;
    public Soldier_SearchState searchState;
    public Soldier_DeathState deathState;

    public float separationToLeader { get => _separationToLeader; }
    public SoldierState state { get => _state ; set => _state = value; }
    public Entity enemy { get => _enemy; set => _enemy = value; }
    public LeaderBehavior leader { get => _leader; set => _leader = value; }


    private void Awake()
    {
        pursuitState = new Soldier_PursuitState(this);
        idleState = new Soldier_FollowState(this);
        recoverState = new Soldier_RecoverState(this);
        searchState = new Soldier_SearchState(this);
        deathState = new Soldier_DeathState(this);

        _currentState = idleState;
        _statComponent = this.GetComponent<StatsComponent>();
        _mat = _skinnedMeshRenderer.materials[1];
        _statComponent.CheckState += CheckIfNeedRecover;
    }
    void Start()
    { 
        GameManager.Instance.AddtoList(this.gameObject);
        GetTheLastNode();

        _currentState.EnterState();
    }

    // Update is called once per frame
    void Update()
    {
        GetTheLastNode();
        _currentState.UpdateState();
       // CheckIsMoving();
    }


    private void CheckIfNeedRecover(HealthStates state)
    {

        switch (state)
        {
            case HealthStates.Damaged:
                GetBaseNode();
                SwitchState(recoverState);
                break;

            case HealthStates.Death:
                _isDead = true;
                SwitchState(deathState);
                Ondead?.Invoke();
                break;
        }
        
    }
    private void GetBaseNode()
    {
        switch (faction)
        {
            case NPCTypes.lizards:
                _goalNode = GameManager.Instance.lizardBaseNode;
                break;

            case NPCTypes.mouses:
                _goalNode = GameManager.Instance.mouseBaseNode;
                break;
        }
    }

    /// <summary>
    /// Esto solo es utilizado para tener una via visual en inspector del estado actual
    /// </summary>
    public void ChangeStateEnum(SoldierState state)
    {
        _state = state;
    }

    public void AnotherLoS()
    {
        // --- Line of Sight ----
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, dataMov.obstacleLayer) && !hit.transform.gameObject.TryGetComponent<Entity>(out Entity something))
        {
            Debug.DrawLine(transform.position, hit.point, Color.magenta);
        
            _leader = null;
            _enemy = null;
        }
        else
        {
            Debug.DrawLine(transform.position, transform.position + (transform.forward * (dataMov.fovRadius)), Color.magenta);
        }
             
    }

    public void FoV()
    {
        //AnotherLoS();

       foreach (var entity in GameManager.Instance.viewableEntities)
        {
            Vector3 dir = entity.transform.position - transform.position;
            if (dir.magnitude > dataMov.fovRadius) continue;
            // ----- Field of View -----
            if (Vector3.Angle(transform.forward, dir) < dataMov.fovAngle / 2)
            {
                // --- Line of Sight ----
                if(!Physics.Raycast(transform.position, entity.transform.position, out RaycastHit hit, dir.magnitude, _obstacleLayeroforFoV))
                {
                    Debug.DrawLine(transform.position, entity.transform.position, Color.red);

                    if(entity.TryGetComponent<Entity>(out Entity enemy) && enemy.faction != faction && _enemy == null && !enemy.isDead)
                    {
                        _enemy = enemy;
                        SwitchState(pursuitState);
                    }
                    else if (entity.TryGetComponent<LeaderBehavior>(out LeaderBehavior leader) && leader.faction == faction)
                    {
                        _leader = leader;
                        SwitchState(idleState);
                    }
                }
                

                   



            }
            else
            {
              DelayNullify();
            }
            

        }
    }

    public void DelayNullify()
    {
        StartCoroutine(DelayNullifyCo());
    }
    IEnumerator DelayNullifyCo()
    {
        yield return new WaitForSeconds(3);
        _enemy = null;
        _leader = null;
    }

    public void DelaySearchState(float delay)
    {
        StartCoroutine(DelaySearchStateCoroutine(delay));
    }
    IEnumerator DelaySearchStateCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        goalNode = leaderNodeHelper.actualNode;
        SwitchState(searchState);
    }

    public void RealizeAttack()
    {
        if (_enemy != null)
        {
            OnAttack?.Invoke();
            _enemy.TakeDamage(ReturnDamageDealt());
            _attackTimer = DamageCooldown();
        }

    }

}
