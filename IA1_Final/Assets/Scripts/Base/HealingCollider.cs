using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingCollider : MonoBehaviour
{
    [SerializeField] NPCTypes _faction;
    [SerializeField] float _radius;
    [SerializeField] float _healAmount;
    [SerializeField] float _healCooldown;
    float _timer;
    void Start()
    {
        _timer = _healCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        _timer -= Time.deltaTime;

        if(_timer <= 0)
        {
            HealingZone();
            Debug.Log("Enter on Healing!");
        }
    }

    private void HealingZone()
    {
        Collider[] hit = Physics.OverlapSphere(transform.position, _radius);
        foreach (Collider colliders in hit)
        {
            if(colliders.TryGetComponent<Entity>(out Entity target) && target.faction == _faction )
            {
                target.Healing(_healAmount);
               
            }

            
        }
        _timer = _healCooldown;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _radius);
      
    }

}
