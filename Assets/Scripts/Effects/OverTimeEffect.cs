using System.Collections;
using UnityEngine;

public abstract class OverTimeEffect : EffectBase
{
    // ---------- Members ----------
    [Header("--- OverTimeEffect Settings ---")]
    [SerializeField] protected float m_tickRate = 0.5f;
    public float tickRate
    {
        get => m_tickRate;
        protected set => m_tickRate = value;
    }

    [SerializeField] protected float m_duration = 5f;
    public float duration
    {
        get => m_duration;
        protected set => m_duration = value;
    }

    protected ActorController actor;


    // ---------- Unity Methods ----------
    protected virtual void Awake()
    {
        actor = GetComponent<ActorController>();
        Debug.Assert(actor != null, $"object {name} doesn't have an ActorController component");
    }

    protected virtual void OnValidate()
    {
        tickRate = m_tickRate;
        duration = m_duration;
    }

    protected virtual void Start()
    {
        StartCoroutine(ApplyTickCR(actor.gameObject));
    }

    // ---------- Abstract Methods ----------
    public abstract bool ApplyTick(GameObject target);


    // ---------- Coroutines ----------
    private IEnumerator ApplyTickCR(GameObject target)
    {
        float remainingTime = duration;
        while (remainingTime > 0) {
            ApplyTick(target);
            yield return new WaitForSeconds(tickRate);
            remainingTime -= tickRate;
        }
    }
}
