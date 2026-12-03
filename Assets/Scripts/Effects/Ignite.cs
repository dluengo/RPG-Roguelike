using System.Collections;
using UnityEngine;

public class Ignite : OnHitEffect
{
    // ---------- Members ----------
    [Header("--- Ignite Settings ---")]
    [SerializeField] protected float m_duration = 5f;
    public float duration
    {
        get => m_duration;
        protected set => m_duration = value;
    }

    [SerializeField] protected float m_tickRate = 0.5f;
    public float tickRate
    {
        get => m_tickRate;
        protected set => m_tickRate = value;
    }

    [SerializeField] protected int m_damagePerTick = 1;
    public int damagePerTick
    {
        get => m_damagePerTick;
        protected set => m_damagePerTick = value;
    }


    // ---------- Public Methods ----------
    public override bool Apply(GameObject target)
    {
        HealthController targetHP = target.GetComponent<HealthController>();
        if (targetHP != null) {
            //DamageOverTimeEffect dotEffect = target.AddComponent<DamageOverTimeEffect>();
            StartCoroutine(ApplyTick(targetHP));
            return true;
        }

        return false;
    }


    // ---------- Coroutines ----------
    private IEnumerator ApplyTick(HealthController targetHP)
    {
        float remainingTime = duration;
        while (remainingTime > 0) {
            targetHP.TakeDamage(damagePerTick);
            yield return new WaitForSeconds(tickRate);
            remainingTime -= tickRate;
        }
    }
}
