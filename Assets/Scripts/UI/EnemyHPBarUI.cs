using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class EnemyHPBarUI : UIBase
{
    // ---------- Members ---------- 
    [Header("--- HPBarUI Settings ---")]
    protected Slider m_hpBar;

    protected HealthController m_hpController;


    // ---------- Unity Methods ---------- 
    protected virtual void Awake()
    {
        m_hpBar = GetComponent<Slider>();
        Debug.Assert(m_hpBar != null, $"obj {name}: Missing required component Slider");

        if (target != null) {
            m_hpController = target.GetComponent<HealthController>();
            Debug.Assert(m_hpController != null, $"obj {name}: Target is missing HealthController component");
        }
        else {
            // If target is not specified look for a HealthController component
            // in the siblings of the grandparent. NOTE: This is the scenario with
            // Enemy Composites.
            if (transform.parent.parent != null) {
                m_hpController = transform.parent.parent.GetComponentInChildren<HealthController>();
                Debug.Assert(m_hpController != null, $"obj {name}: Target is missing and couldn't find a HealthController in the siblings of the grandparent");
            }
        }
    }

    protected virtual void OnEnable()
    {
        m_hpController.OnDamageTaken += DamageTakenHandler;

        if (target != null) {
            ActorController actor = target.GetComponent<ActorController>();
            if (actor != null) {
                actor.OnActorDeath += ActorDeathHandler;
            }
        }
    }

    protected virtual void OnDisable()
    {
        m_hpController.OnDamageTaken -= DamageTakenHandler;

        if (target != null) {
            ActorController actor = target.GetComponent<ActorController>();
            if (actor != null) {
                actor.OnActorDeath -= ActorDeathHandler;
            }
        }
    }

    protected virtual void Start()
    {
        m_hpBar.maxValue = m_hpController.maxHealth;
        m_hpBar.value = m_hpController.currentHealth;
    }


    // ---------- Class Methods ----------
    public override void UpdateUI()
    {
        m_hpBar.value = m_hpController.currentHealth;
    }


    // ---------- Event Handlers ---------- 
    protected virtual void DamageTakenHandler(int damage)
    {
        UpdateUI();
    }

    protected virtual void ActorDeathHandler()
    {
        // NOTE: Right now the HP bar won't show up ever again.
        // Actors don't respawn.
        Show(false);
    }
}
