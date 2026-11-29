using System;
using System.Collections;
using TMPro.EditorUtilities;
using UnityEngine;

[RequireComponent(typeof(ActorController))]
public abstract class AttackBase : MonoBehaviour
{
    // ---------- Members ----------
    [Header("--- AttackBase Settings ---")]
    [SerializeField] protected int m_damage = 1;
    public int damage
    {
        get => m_damage;
        protected set => m_damage = value;
    }

    [SerializeField] protected float m_cooldown = 1;
    public float cooldown
    {
        get => m_cooldown;
        protected set => m_cooldown = value;
    }

    [SerializeField] protected float m_range = 1;
    public float range
    {
        get => m_range;
        protected set => m_range = value;
    }

    [SerializeField] protected float m_knockbackForce = 15;
    public float knockbackForce
    {
        get => m_knockbackForce;
        protected set => m_knockbackForce = value;
    }

    [SerializeField] protected float m_knockbackDuration = 0.1f;
    public float knockbackDuration
    {
        get => m_knockbackDuration;
        protected set => m_knockbackDuration = value;
    }

    protected bool m_onCooldown = false;
    public bool onCooldown
    {
        get => m_onCooldown;
        protected set => m_onCooldown = value;
    }

    protected ActorController actor;

    protected Transform target = null;


    // ---------- Events ---------- 
    // NOTE: Please read the note further down.
    public event Action<GameObject> OnAttackHit;
    public event Action OnAttackEnd;


    // ---------- Unity Methods ----------
    protected virtual void Awake()
    {
        actor = GetComponent<ActorController>();
        Debug.Assert(actor != null, $"object {name} doesn't have an ActorController component");
    }

    protected virtual void OnEnable()
    {
        actor.OnAttackAnimationEnd += AttackAnimationEndHandler;
    }

    protected virtual void OnDisable()
    {
        actor.OnAttackAnimationEnd -= AttackAnimationEndHandler;
    }

    protected virtual void OnValidate()
    {
        damage = m_damage;
        cooldown = m_cooldown;
        range = m_range;
    }


    // ---------- Animation Event Methods ---------- 
    public bool StartAttack()
    {
        return StartAttack(actor.faceDir);
    }

    public virtual bool StartAttack(Vector2 direction)
    {
        if (!actor.isAttacking && !onCooldown) {
            actor.Attack(direction.normalized);

            StartCoroutine(AttackCooldownCR(cooldown));

            return true;
        }

        return false;
    }

    public virtual bool StartAttack(Transform target)
    {
        Vector2 attackDir = (target.position - transform.position).normalized;
        bool canAttack = StartAttack(attackDir);
        this.target = canAttack ? target : null;
        return canAttack;
    }

    public virtual void EndAttack()
    {
        target = null;
        OnAttackEnd?.Invoke();
    }


    // ---------- Protected Methods ----------
    // NOTE: This method MUST be called from child classes when they detect
    // by their own means that a hit actually happened. C# doesn't allow for
    // child classes to Invoke parent's events so we have to create this
    // wrapper and force children to use it.
    protected virtual void RaiseEventsOnHit(GameObject hit)
    {
        OnAttackHit?.Invoke(hit);
    }


    // ---------- Coroutines ----------
    protected IEnumerator AttackCooldownCR(float cooldown)
    {
        onCooldown = true;
        yield return new WaitForSeconds(cooldown);
        onCooldown = false;
    }

    // ---------- Event Handlers ---------- 
    protected virtual void AttackAnimationEndHandler()
    {
        EndAttack();
    }
}
