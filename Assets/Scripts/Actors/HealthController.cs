using System;
using UnityEngine;

[RequireComponent(typeof(ActorController))]
public class HealthController : MonoBehaviour
{
    // ---------- Members ----------
    [SerializeField] protected int m_currentHealth;
    public int currentHealth
    {
        get => m_currentHealth;
        protected set {
            int newHealth = Mathf.Clamp(value, 0, maxHealth);
            if (newHealth != m_currentHealth) {
                int damage = m_currentHealth - newHealth;

                m_currentHealth = newHealth;

                // Trigger event only when taking positive damage.
                if (damage > 0) {
                    OnDamageTaken?.Invoke(damage);
                }

                OnCurrentHPChanged?.Invoke();
            }

            if (m_currentHealth <= 0) {
                //Destroy(gameObject);

                OnZeroHP?.Invoke();
            }
        }
    }

    [SerializeField] private int m_maxHealth = 3;
    public int maxHealth {
        get => m_maxHealth;
        private set {
            m_maxHealth = value;
            currentHealth = Mathf.Min(currentHealth, m_maxHealth);
        }
    }


    // ---------- Events ----------
    public event Action<int> OnDamageTaken;
    public event Action OnZeroHP;
    public event Action OnCurrentHPChanged;


    // ---------- Unity Methods ----------


    // ---------- Public Methods ----------
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
    }
}
