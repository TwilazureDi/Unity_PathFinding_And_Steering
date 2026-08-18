using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[RequireComponent(typeof(StatsComponent))]
public class Entity : MonoBehaviour
{
    public NPCTypes faction;

    [SerializeField] bool _canAttack;

    [Header("Pathfinding")]
    [SerializeField] private List<PF_NodeV2> _path;
    [SerializeField] protected PF_NodeV2 _actualNode, _goalNode;

    [Header("Scripts y stats")]
    [SerializeField] protected Movement_SO _dataMov;
    [SerializeField] protected StatsComponent _statComponent;
    [SerializeField] protected float _attackTimer = 0;

    [Header("Visual")]
    [SerializeField] protected SkinnedMeshRenderer _skinnedMeshRenderer;
    [SerializeField] protected Material _mat;


    protected Vector3 _velocity;
    private Vector3 _lastPos;
    protected bool _isDead;
    public float attackTimer { get => _attackTimer; set => _attackTimer = value; }
    public bool canAttack { get => _canAttack; set => _canAttack = value; }
    public SkinnedMeshRenderer skinnedMesh { get => _skinnedMeshRenderer; }
    public Material mat { get => _mat; }
    public Vector3 Velocity { get => _velocity; }
    public PF_NodeV2 actualNode { get => _actualNode; set => _actualNode = value; }
    public PF_NodeV2 goalNode { get => _goalNode; set => _goalNode = value; }
    public Movement_SO dataMov { get => _dataMov; }
    public bool isDead { get => _isDead; set => _isDead = value; }
   
    public List<PF_NodeV2> path { get => _path; set => _path = value; }

    private bool moving;
    public Action<bool> IsMoving;
    public Action Ondead;
    public Action OnAttack;
    public Action OnHit;
    public Action OnHeal;

    protected BaseState _currentState;

    public void SwitchState(BaseState state)
    {
        _currentState = state;
        state.EnterState();
    }

    #region StatsComponent

    

    public void ChangeOutlineWhite(Material mat)
    {
        mat.SetColor("_Color_1", Color.white);
    }

    public void ChangeOutlineBlack(Material mat)
    {
        mat.SetColor("_Color_1", Color.black);
    }

    public void ChangeOutlineRed(Material mat)
    {
        mat.SetColor("_Color_1", Color.red);
    }


    #endregion

    #region Steering Move
    public void OnUpdate()
    {
        //colocar como ultimo metodo en el update, actualiza la posicion de la entidad.

        _velocity.y = 0;
        transform.position += _velocity * Time.deltaTime;
        transform.forward = _velocity;

      
    }

    public Vector3 Flocking()
    {
        return Separation() * _dataMov.SeparationWeight + Cohesion() * _dataMov.CohesiveWheight + Alignment() * _dataMov.CohesiveWheight;

    }

    public Vector3 Seek(Vector3 targetPos)
    {
        if (targetPos == null) return default;
        Vector3 desired = targetPos - transform.position;
        desired.Normalize();
        desired *= _dataMov.maxSpeed;

        Vector3 steering = desired - _velocity;
        steering = Vector3.ClampMagnitude(steering, _dataMov.maxForce * Time.deltaTime);

        return steering;

        //para llamarlo se utiliza AddForce(Seek(something.position));
    }

    public Vector3 AddForce(Vector3 force)
    {
        return _velocity = Vector3.ClampMagnitude(_velocity + force, _dataMov.maxSpeed);
    }

    public Vector3 Flee(Vector3 targetPos)
    {
        return -Seek(targetPos);

        //para llamarlo se utiliza AddForce(Flee(something.position));
    }

    public Vector3 Arrive(Vector3 targetPos)
    {
        float dist = Vector3.Distance(transform.position, targetPos);
        if (dist < _dataMov.pauseDist) dist = 0;
        if (dist > _dataMov.radius) return Seek(targetPos);
        return Seek(targetPos, _dataMov.maxSpeed * (dist / _dataMov.radius));

        // AddForce(Arrive(something.position));

    }
    private Vector3 Seek(Vector3 targetPos, float speed) //seek para reducir la velocidad en el arrive. 
    {
        if (targetPos == null || speed <= 0)
        {
            _velocity = Vector3.zero;
            return default;
        }


        Vector3 desired = (targetPos - transform.position).normalized * speed;

        Vector3 steering = desired - _velocity;
        steering = Vector3.ClampMagnitude(steering, _dataMov.maxForce * Time.deltaTime);
        return steering;


    }

    public Vector3 AvoidObstacle(LayerMask obstacleMask)
    {

        if (Physics.Raycast(transform.position + transform.forward * 0.1f, transform.forward, _dataMov.radius * 0.5f, obstacleMask))
            return Seek(transform.position - transform.right);
        else if (Physics.Raycast(transform.position - transform.forward * 0.1f, transform.forward, _dataMov.radius * 0.5f, obstacleMask))
            return Seek(transform.position + transform.right);

        return Vector3.zero;
    }

    public bool ObstacletoAvoid(LayerMask obstacleMask)
    {
        return AvoidObstacle(obstacleMask) != Vector3.zero;

        //if (obstaletoAvoid(_layer)
        // { Addforce(AvoidObstacle(_layer)); } 
    }

    public Vector3 Pursuit(Entity target)
    {
        Vector3 futurePosition = target.transform.position + target.Velocity;
        return Seek(futurePosition);

        //if (!ObstacletoAvoid(_layer)) Addforce(Pursuit(_target));
    }
    public Vector3 Alignment()
    {
        Vector3 desiredd = Vector3.zero;
        int count = 0;
        Collider[] hitColliders = Physics.OverlapSphere(desiredd, _dataMov.cohesiveradius, _dataMov.flockLayer);
        foreach (var item in hitColliders)
        {
            if (item.TryGetComponent<Entity>(out Entity friend) && friend.faction == this.faction)
            {
                Entity tempp = GetComponent<Entity>();
                if (item == this.gameObject) continue;
                if (Vector3.Distance(transform.position, item.transform.position) > _dataMov.cohesiveradius) continue;
                count++;

                desiredd += tempp.Velocity;

            }
                
        }
        return default;
    }
    public Vector3 Evade(Entity target)
    {
        return -Pursuit(target);

        //if(vector3.distance(transform.position, _evadetarget.transform.position) < _evadeDist)
    }
    protected Vector3 CalculateSteering(Vector3 desired)
    {
        Vector3 steering = desired - _velocity;
        return Vector3.ClampMagnitude(steering, _dataMov.maxForce * Time.deltaTime); ;
    }
    public Vector3 Separation()
    {
        Vector3 desiredd = Vector3.zero;
        int count = 0;
        Collider[] hitColliders = Physics.OverlapSphere(desiredd, _dataMov.cohesiveradius, _dataMov.flockLayer);
        foreach (var item in hitColliders)
        {
            //if (item == this.gameObject) continue;
            if(item.TryGetComponent<Entity>(out Entity friend) && friend.faction == this.faction)
            {
                Vector3 dir = item.transform.position - transform.position;
                if (dir.sqrMagnitude > _dataMov.separationradius * _dataMov.separationradius) continue;
                count++;
                desiredd += dir;
            }
            
        }
        if (count == 0) return desiredd;
        desiredd /= count;
        desiredd *= -1;
        return CalculateSteering(desiredd.normalized * _dataMov.maxSpeed);
    }
    public Vector3 Cohesion()
    {
        Vector3 desiredd = Vector3.zero;
        int count = 0;
        Collider[] hitColliders = Physics.OverlapSphere(desiredd, _dataMov.cohesiveradius, _dataMov.flockLayer);
        foreach (var item in hitColliders)
        {
            if (item.TryGetComponent<Entity>(out Entity friend) && friend.faction == this.faction)
            {
                //if (item == this.gameObject) continue;
                if (Vector3.Distance(transform.position, item.transform.position) > _dataMov.cohesiveradius) continue;
                count++;
                desiredd += item.transform.position;
            }
               
        }
        if (count == 0) return desiredd;
        desiredd /= count;
        return Seek(desiredd);
    }
    #endregion

    #region Others
    protected virtual void GetTheLastNode()
    {
        Collider[] hit = Physics.OverlapSphere(transform.position, _dataMov.radius);
        foreach (Collider colliders in hit)
        {
            PF_NodeV2 node = colliders.GetComponent<PF_NodeV2>();
            if (node != null && !node.isBlocked)
            {
                _actualNode = node;
            }
        }
    }

    virtual protected void FieldOfView()
    {
        foreach (var entity in GameManager.Instance.viewableEntities)
        {
            Vector3 dir = entity.transform.position - transform.position;
            if (dir.magnitude > dataMov.fovRadius * dataMov.fovRadius) return;

            //field of view
            if (Vector3.Angle(transform.forward, dir) <= dataMov.fovAngle / 2)
            {
                //line of sight 
                if (!Physics.Raycast(transform.position, entity.transform.position, out RaycastHit hit, dir.magnitude, dataMov.obstacleLayer))
                {
                    Debug.DrawLine(transform.position, entity.transform.position, Color.red);
                    entity.gameObject.GetComponent<Renderer>().material.color = Color.green;
                }
                else
                {
                    Debug.DrawLine(transform.position, entity.transform.position, Color.white);
                }
            }
           
        }
    }

    protected void CheckIsMoving()
    {
        float distanceMoved =  Vector3.Distance(transform.forward, _lastPos);

        moving = distanceMoved > 1f;
        IsMoving?.Invoke(moving);

        _lastPos = transform.position;
        
    }

    #endregion

    #region Gizmos
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, _dataMov.fovRadius);


        //esto es para dibujar el rango de vision
        Vector3 lineA = GetVectorFromAngle(_dataMov.fovAngle / 2 + transform.eulerAngles.y);
        Vector3 lineB = GetVectorFromAngle(-_dataMov.fovAngle / 2 + transform.eulerAngles.y);

        Gizmos.DrawLine(transform.position, transform.position + lineA * _dataMov.fovRadius);
        Gizmos.DrawLine(transform.position, transform.position + lineB * _dataMov.fovRadius);

        //dibuja el radio del rango del overslap sphere para tomar el nodo actual
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _dataMov.radius);
    }

    private Vector3 GetVectorFromAngle(float angle)
    {
        return new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0, Mathf.Cos(angle * Mathf.Deg2Rad));
    }
    #endregion

    #region PathFinding
    public void FollowPath()
    {
        if (_path.Count < 0) { Debug.Log("Sucedio un error en el seguimiento del camino"); return; }

        Vector3 dir = _path[0].transform.position - transform.position;
        dir.y = 0;
        if (dir.magnitude < 0.25f && _path[0] != _goalNode) path.RemoveAt(0);

        if (dir.sqrMagnitude != 0)
        {
            Quaternion rotation = Quaternion.LookRotation(dir);
            transform.rotation = rotation;
        }

        transform.position += dir.normalized * _dataMov.maxSpeed * Time.deltaTime;
    }

    public void SearchingPath(PF_NodeV2 startNode, PF_NodeV2 endNode)
    {
        Debug.Log("Busca el camino solicitado");

        List<PF_NodeV2> searchPath = GameManager.Instance.pathfinding.ConstructThetaStar(startNode, endNode, _dataMov.obstacleLayer);
        if (searchPath != null)
        {
            SetPath(searchPath);
        }
        else
        {
            Debug.Log("No se pudo encontrar un camino");
        }
    }

    private void SetPath(List<PF_NodeV2> path)
    {
        if (path.Count < 0) { Debug.Log("Sucedio un error en la busqueda del camino"); return; }

        Debug.Log("establesco un camino para: " + gameObject + faction.ToString());
        _path = path;
    }
    #endregion

    #region StatsComponentThings
    #region Attack
    public void RunAttackTimer()
    {
        _attackTimer -= Time.deltaTime;
    }
    public bool CanAttack()
    {
        return _attackTimer <= 0;
    }
    public void ResetTime()
    {
        _attackTimer = DamageCooldown();
    }

    public float DamageCooldown()
    {
        return _statComponent.dataStats.attackCooldown;
    }

    public float ReturnDamageDealt()
    {
        return _statComponent.dataStats.damage;
    }
    public void TakeDamage(float damage)
    {
        OnHit?.Invoke();
        _statComponent.TakeDamage(damage);
    }
    #endregion

    public HealthStates GetHealthState()
    {
        return _statComponent.healthState;
    }

    public void Healing(float healAmount)
    {
        OnHeal?.Invoke();
        _statComponent.Healing(healAmount);
    }
    #endregion
}
