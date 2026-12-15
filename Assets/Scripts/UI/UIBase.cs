using UnityEngine;

public abstract class UIBase : MonoBehaviour
{
    // ---------- Members ---------- 
    [Header("--- UIBase Settings ---")]

    // NOTE: If set, this UIBase will move along with its target.
    [SerializeField] protected GameObject m_target;
    public GameObject target
    {
        get => m_target;
        protected set => m_target = value;
    }

    [SerializeField] protected Vector3 m_offset = Vector3.zero;


    // ---------- Unity Methods ---------- 
    protected virtual void LateUpdate()
    {
        if (m_target != null) {
            transform.position = target.transform.position + m_offset;
        }
    }


    // ---------- Abstract Methods ----------
    public abstract void UpdateUI();


    // ---------- Public Methods ----------
    protected virtual void Show(bool show)
    {
        gameObject.SetActive(show);
    }
}
