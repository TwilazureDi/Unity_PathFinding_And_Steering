using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class StatsComponent : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField] protected Stats_SO _dataStats;
    [SerializeField] protected float _actualLife;
    [SerializeField] HealthStates _healthState;
    // Start is called before the first frame update

    public Stats_SO dataStats { get => _dataStats; }
    public HealthStates healthState { get => _healthState; }

    public Action<HealthStates> CheckState;


    private void Start()
    {
        _actualLife = _dataStats.maxLife;
        UpdateState();
    }

    public void TakeDamage(float damage)
    {
        _actualLife -= damage;
        if(_actualLife < 0 ) _actualLife = 0;

        UpdateState();
    }

    public void Healing(float Heal)
    {
        _actualLife += Heal;
        if(_actualLife > dataStats.maxLife) _actualLife = dataStats.maxLife;
        UpdateState();
    }

    public void UpdateState()
    {
      if(_actualLife <= 0)
        {
            _healthState = HealthStates.Death;
            CheckState?.Invoke(_healthState);
        }
      else if( _actualLife <= _dataStats.maxLife/2 )
        {
            _healthState = HealthStates.Damaged;
            CheckState?.Invoke(_healthState);
        }
      else if ( _actualLife <= _dataStats.maxLife-1)
        {
            _healthState = HealthStates.Good;
        }
      else
        {
            _healthState = HealthStates.NoDamage;
        }

   
    }
    
}
