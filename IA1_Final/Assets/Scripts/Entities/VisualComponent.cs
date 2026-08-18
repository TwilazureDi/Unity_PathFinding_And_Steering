using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisualComponent : MonoBehaviour
{
    [SerializeField] private Animator _anim;
    [SerializeField] private Entity _entity;

    [SerializeField] private ParticleSystem _healPS;
    [SerializeField] private ParticleSystem _attackPS;
    [SerializeField] private ParticleSystem _deathPS;


    private void Awake()
    {
        _anim = gameObject.GetComponent<Animator>();
        _entity = gameObject.GetComponent<Entity>();
    }
    void Start()
    {
        _entity.OnAttack += PlayAttackSFX;
        _entity.OnAttack += SetAttackAnim;

        _entity.OnHeal += PlayHealSFX;

        _entity.Ondead += PlayDeadSFX;
        _entity.Ondead += SetDeathAnim;

        _entity.OnHit += SetHitAnim;

        _entity.IsMoving += SetMovingAnim;
    }

    
    public void PlayHealSFX()
    {
        _healPS.Play();
    }

    public void PlayAttackSFX()
    {
        _attackPS.Play();
    }

    public void PlayDeadSFX()
    {
        _deathPS.Play();
    }

    public void SetMovingAnim(bool isMoving)
    {
        _anim.SetBool("onMove", isMoving);
    }

    public void SetHitAnim()
    {
        _anim.SetTrigger("onHit");
        Debug.Log("Realiza animacion de ser golpeado");
    }

    public void SetAttackAnim()
    {
        _anim.SetTrigger("onAttack");
        Debug.Log("Realiza animacion de ataque");
    }

    public void SetDeathAnim()
    {
        _anim.SetTrigger("onDeath");
        Debug.Log("Realiza animacion de muerte");
    }
    
}
