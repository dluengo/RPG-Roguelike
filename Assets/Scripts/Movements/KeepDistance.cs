using UnityEngine;

public class KeepDistance : MovementBase
{
    // ---------- Members ----------
    [Header("--- KeepDistance Settings ---")]
    [SerializeField] protected float m_minDistance = 3;
    public float minDistance
    {
        get => m_minDistance;
        protected set => m_minDistance = value;
    }

    [SerializeField] protected float m_maxDistance = 4;
    public float maxDistance
    {
        get => m_maxDistance;
        protected set => m_maxDistance = value;
    }

    [HideInInspector] public Transform target;


    // ---------- Unity Methods ----------
    protected override void OnValidate()
    {
        base.OnValidate();

        minDistance = m_minDistance;
        maxDistance = m_maxDistance;
    }

    protected void Start()
    {
        Debug.Assert(target != null, $"object {name} doesn't have a target assigned");
    }

    protected virtual void Update()
    {
        if (target == null) {
            return;
        }

        Vector2 dir = (target.position - transform.position).normalized;
        float dist = Vector2.Distance(target.position, transform.position);
        if (dist < minDistance) {
            direction = -dir; // Move away from the target
        }
        else if (dist > maxDistance) {
            direction = dir; // Move towards the target
        }
        else {
            //actor.faceDir = dir; // Face the target
            direction = Vector2.zero; // Stay in place
        }
    }
}
