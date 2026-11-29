using UnityEngine;

public class Chase : MovementBase
{
    // ---------- Members ---------- 
    [Header("--- Chase Settings ---")]
    [SerializeField] protected Transform target;

    [SerializeField] protected float minDistance = 0.75f;


    // ---------- Unity Methods ---------- 
    protected override void Awake()
    {
        base.Awake();

        // NOTE: Bit of a trick to avoid having to set target here
        // if this component turns to be part of an EnemyController.
        if (target == null && actor is EnemyController) {
            target = (actor as EnemyController).target;
        }
    }

    protected virtual void Update()
    {
        Vector2 dir = target.position - transform.position;
        Vector2 dirNormalized = dir.normalized;

        if (dir.sqrMagnitude > minDistance) {
            direction = dirNormalized;
        }
        else {
            direction = Vector2.zero;
        }
    }
}
