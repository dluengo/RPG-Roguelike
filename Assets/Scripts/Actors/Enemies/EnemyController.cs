using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : ActorController
{
    // ---------- Members ---------- 
    [Header("--- EnemyController Settings ---")]
    [SerializeField] protected Transform m_target;
    public Transform target
    {
        get => m_target;
        protected set => m_target = value;
    }

    protected float distanceToTarget
    {
        get {
            //Collider2D targetCollider = target.GetComponent<Collider2D>();
            //return Vector2.Distance(targetCollider.ClosestPoint(transform.position), transform.position);
            return Vector2.Distance(target.transform.position, transform.position);
        }
    }

    protected Vector2 dirToTarget
    {
        get {
            //Collider2D targetCollider = target.GetComponent<Collider2D>();
            //return Vector2.Distance(targetCollider.ClosestPoint(transform.position), transform.position);
            return (target.position - transform.position).normalized;
        }
    }


    // ---------- Unity Methods ----------
    protected override void Awake()
    {
        base.Awake();

        // NOTE: In a better design this should be if movement is MovementWithTarget
        // or similar.
        if (movement is KeepDistance) {
            KeepDistance movement = this.movement as KeepDistance;
            movement.target = target;
        }
    }

    // NOTE: Children of this class SHOULD implement the logic of the specific
    // enemy in this method. By default enemies move with the logic implemented
    // in their move module and here we check if an enemy (the enemy of my enemy...
    // is actually the player) is in range and attack them if so.
    protected virtual void Update()
    {
        if (attack != null && target != null) {
            if (distanceToTarget <= attack.range /*&& !isAttacking && !attack.onCooldown*/) {
                attack.StartAttack(target);
            }
        }
    }


    // ---------- Gizmos ---------- 
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(transform.position, rangeStartAttacking);
        Gizmos.DrawWireSphere(transform.position, attack.range);
    }
}
