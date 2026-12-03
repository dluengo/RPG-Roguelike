using UnityEngine;
using System;


public class Knockback : OnHitEffect
{
    // ---------- Members ----------
    [SerializeField] protected float m_force = 10f;
    public float force {
        get => m_force;
        protected set => m_force = value;
    }

    [SerializeField] protected float m_duration = 0.1f;
    public float duration
    {
        get => m_duration;
        protected set => m_duration = value;
    }


    // ---------- Events ----------
    public event Action<GameObject> OnKnockbackApplied;


    // ---------- Unity Methods ----------
    protected void OnValidate()
    {
        force = m_force;
        duration = m_duration;
    }


    // ---------- Public Methods ----------
    public override bool Apply(GameObject target)
    {
        ActorController actor = target.GetComponent<ActorController>();
        if (actor != null) {
            Vector2 dirKb = (target.transform.position - transform.position).normalized;
            bool ret = actor.Knockback(dirKb, force, duration);
            if (ret) {
                OnKnockbackApplied?.Invoke(target);
            }

            return ret;
        }

        return false;
    }
}
