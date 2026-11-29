using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class HPBarUI : UIBase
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

        m_hpController = target.GetComponent<HealthController>();
        Debug.Assert(m_hpController != null, $"obj {name}: Target is missing HealthController component");
    }

    protected virtual void OnEnable()
    {
        m_hpController.OnDamageTaken += DamageTakenHandler;
    }

    protected virtual void OnDisable()
    {
        m_hpController.OnDamageTaken -= DamageTakenHandler;
    }

    protected virtual void Start()
    {
        m_hpBar.maxValue = m_hpController.maxHealth;
        m_hpBar.value = m_hpController.currentHealth;
    }


    // ---------- Event Handlers ---------- 
    protected virtual void DamageTakenHandler(int damage)
    {
        m_hpBar.value = m_hpController.currentHealth;
    }
}
