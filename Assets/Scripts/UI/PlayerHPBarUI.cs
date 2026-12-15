using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBarUI : UIBase
{
    // ---------- Members ----------
    [Header("--- PlayerHPBarUI Settings ---")]
    [SerializeField] protected HealthController m_health;
    [SerializeField] protected LayoutGroup m_heartContainer;
    [SerializeField] protected Sprite m_emptyHeart;
    [SerializeField] protected Sprite m_halfHeart;
    [SerializeField] protected Sprite m_fullHeart;

    private int currentHeartIdx;


    // ---------- Unity Methods ----------
    protected void Awake()
    {
        Debug.Assert(m_heartContainer != null, $"obj {name}: missing heart container reference");
        Debug.Assert(m_health != null, $"obj {name}: missing health controller reference");
        Debug.Assert(m_emptyHeart != null, $"obj {name}: missing empty heart reference");
        Debug.Assert(m_halfHeart != null, $"obj {name}: missing half heart reference");
        Debug.Assert(m_fullHeart != null, $"obj {name}: missing full heart reference");
    }

    protected void OnEnable()
    {
        if (m_health != null) {
            //m_health.OnCurrentHPChanged += CurrentHPChangedHandler;
            m_health.OnCurrentHPChanged += UpdateUI;
        }
    }

    protected void OnDisable()
    {
        if (m_health != null) {
            //m_health.OnCurrentHPChanged -= CurrentHPChangedHandler;
            m_health.OnCurrentHPChanged -= UpdateUI;
        }
    }

    protected void Start()
    {
        Debug.Assert((m_health.maxHealth % 2) == 0, $"obj {name}: max health must be even");

        // Initialize the heart images based on the player's health
        int maxHealth = m_health.maxHealth;

        bool maxHpIsOdd = (maxHealth % 2) == 1;
        int totalHearts = maxHealth / 2 + (maxHpIsOdd ? 1 : 0);

        int currentHealth = m_health.currentHealth;
        bool currHPIsOdd = (currentHealth % 2) == 1;

        // NOTE: Working with integers (no remainder).
        int fullHearts = currentHealth / 2;
        int emptyHearts = totalHearts - fullHearts - (currHPIsOdd ? 1 : 0);

        // Create heart images based on max health
        for (int i = 0; i < fullHearts; i++) {
            CreateNewHeartImage(m_fullHeart);
        }
        currentHeartIdx = fullHearts;

        if (currHPIsOdd) {
            CreateNewHeartImage(m_halfHeart);
            currentHeartIdx++;
        }

        for (int i = 0; i < emptyHearts; i++) {
            CreateNewHeartImage(m_emptyHeart);
        }
    }


    // ---------- Class Methods ----------
    public override void UpdateUI()
    {
        int currentHealth = m_health.currentHealth;
        bool currHPIsOdd = (currentHealth % 2) == 1;

        int maxHealth = m_health.maxHealth;
        bool maxHpIsOdd = (maxHealth % 2) == 1;

        int totalHearts = maxHealth / 2 + (maxHpIsOdd ? 1 : 0);
        int fullHearts = currentHealth / 2;

        for (int i = 0; i < totalHearts; i++) {
            if (i < fullHearts) {
                UpdateHeartImage(i, m_fullHeart);
            }
            else if (i == fullHearts && currHPIsOdd) {
                UpdateHeartImage(i, m_halfHeart);
            }
            else {
                UpdateHeartImage(i, m_emptyHeart);
            }
        }
    }

    // ---------- Event Handlers ----------
    //protected void CurrentHPChangedHandler()
    //{
    //    int currentHealth = m_health.currentHealth;
    //    bool currHPIsOdd = (currentHealth % 2) == 1;

    //    if (currHPIsOdd) {
    //        // Update the last heart to show a half heart
    //        UpdateHeartImage(currentHeartIdx, m_halfHeart);
    //    } else {
    //        // Update the last heart to show a full heart
    //        UpdateHeartImage(currentHeartIdx, m_fullHeart);
    //    }
    //}


    // ---------- Private Methods ----------
    private void CreateNewHeartImage(Sprite heartSprite)
    {
        GameObject heart = new GameObject($"Heart_{m_heartContainer.transform.childCount + 1}");
        heart.transform.SetParent(m_heartContainer.transform);
        Image heartImage = heart.AddComponent<Image>();
        heartImage.sprite = heartSprite;
    }

    private void UpdateHeartImage(int heartIdx, Sprite heartSprite)
    {
        if (heartIdx < 0 || heartIdx >= m_heartContainer.transform.childCount) {
            Debug.LogWarning($"obj {name}: Invalid heart index {heartIdx}");
            return;
        }

        Transform heartTransform = m_heartContainer.transform.GetChild(heartIdx);
        Image heartImage = heartTransform.GetComponent<Image>();
        if (heartImage != null) {
            heartImage.sprite = heartSprite;
        }
        else {
            Debug.LogWarning($"obj {name}: No Image component found on heart at index {heartIdx}");
        }
    }
}
