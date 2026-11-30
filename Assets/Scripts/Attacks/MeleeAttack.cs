using UnityEngine;
using System.Collections.Generic;
using System;

public class MeleeAttack : AttackBase
{
    // ---------- Members ----------
    [SerializeField] protected Collider2D hitArea;
    [SerializeField] protected float m_moveWhileAttacking = 0f;
    public float moveWhileAttacking
    {
        get => m_moveWhileAttacking;
        protected set => m_moveWhileAttacking = Mathf.Clamp01(value);
    }


    // ---------- Unity Methods ----------
    protected override void Awake()
    {
        base.Awake();

        Debug.Assert(hitArea != null, $"object {name} doesn't have a HitArea Collider2D");

        if (hitArea != null) {
            hitArea.enabled = false;
        }
    }


    // ---------- AttackBase Interfaces ----------
    public override bool StartAttack(Vector2 direction)
    {
        if (base.StartAttack(direction)) {
            if (moveWhileAttacking == 0) {
                actor.SetMovementEnable(false);
                actor.StopMoving();
            }
            else {
                actor.speed *= moveWhileAttacking;
            }
            
            return true;
        }

        return false;
    }

    public virtual void TryHit()
    {
        if (!ConsumeAnimationEvent()) {
            return;
        }

        List<RaycastHit2D> hits = new List<RaycastHit2D>();
        ContactFilter2D filter = new ContactFilter2D();
        filter.layerMask = actor.enemyLayers;

        // NOTE: This is the reason we need hitArea to have a Collider2D component.
        // In order to cast a non-standard shape in the world you need to use
        // Collider2D.Cast().
        hitArea.enabled = true;
        hitArea.Cast(Vector2.zero, filter, hits, 0, true);
        hitArea.enabled = false;
        foreach (RaycastHit2D hit in hits) {
            ActorController actorHit = hit.transform.GetComponent<ActorController>();
            if (actorHit) {
                RaiseEventsOnHit(actorHit.gameObject);
                actorHit.TakeDamage(damage);

                Vector2 kbDir = (actorHit.transform.position - transform.position).normalized;
                actorHit.Knockback(kbDir, knockbackForce, knockbackDuration);
            }
            //else {
            //    Debug.LogWarning($"{name}: TryHit(): object hit {hit.transform.name} doesn't have ActorController");
            //}
        }
    }

    public override void EndAttack()
    {
        if (moveWhileAttacking == 0) {
            actor.SetMovementEnable(true);
        }
        else {
            actor.speed /= moveWhileAttacking;
        }

        base.EndAttack();
    }
}
