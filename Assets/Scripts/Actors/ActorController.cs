using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D), typeof(Collider2D))]
public abstract class ActorController : MonoBehaviour
{
    // ---------- Members ----------
    [Header("--- ActorController Settings ---")]
    [SerializeField] protected GameObject m_popupPrefab;

    private Vector2 m_faceDir = Vector2.right;
    public Vector2 faceDir
    {
        get => m_faceDir;
        protected set {
            if (value.sqrMagnitude > 0.1f) {
                m_faceDir = value.normalized;
                CheckAndFlipDir();
            }
        }
    }

    // NOTE: Usually just one layer, but many layers could be enemies of an
    // ActorController. For instance, there may be many different factions,
    // each one being hostely to the others.
    [SerializeField] protected LayerMask m_enemyLayers;
    public LayerMask enemyLayers
    {
        get => m_enemyLayers;
        protected set => m_enemyLayers = value;
    }

    protected Rigidbody2D rb;
    protected Animator animator;
    protected HealthController health;
    protected MovementBase movement;
    protected AttackBase attack;

    private bool m_canMove = true;
    protected bool canMove
    {
        get => m_canMove;
        set {
            m_canMove = value;
        }
    }

    private bool m_attackEnabled = true;
    protected bool attackEnabled
    {
        get => m_attackEnabled;
        set {
            m_attackEnabled = value;
        }
    }

    protected float m_dmgPopupDuration = 0.3f;

    private string m_isMovingAnimParamName = "IsMoving";
    private bool m_isMoving = false;
    public bool isMoving
    {
        get => m_isMoving;
        protected set {
            // We are actually switching.
            if (value != m_isMoving) {
                m_isMoving = value;
                animator.SetBool(m_isMovingAnimParamName, m_isMoving);
            }

            if (!m_isMoving) {
                StopMoving();
            }
        }
    }

    private string m_attackAnimParamName = "Attack";
    private bool m_isAttacking = false;
    public bool isAttacking
    {
        get => m_isAttacking;
        protected set {
            // We are actually switching and start attacking
            if (m_isAttacking != value && value == true) {
                animator.SetTrigger(m_attackAnimParamName);
            }

            m_isAttacking = value;
        }
    }

    private string m_ShootAnimParamName = "Shoot";
    private bool m_isShooting = false;
    public bool isShooting
    {
        get => m_isShooting;
        protected set {
            // We are actually switching and start attacking.
            if (m_isShooting != value && value == true) {
                animator.SetTrigger(m_ShootAnimParamName);
            }

            // NOTE: Doesn't trigger SetBool() in m_isAttacking
            m_isShooting = m_isAttacking = value;
        }
    }

    private string m_DeathAnimParamName = "Death";
    private bool m_isDead = false;
    public bool isDead
    {
        get => m_isDead;
        protected set {
            // Check if switching from alive to dead.
            if (!m_isDead && value) {
                SetMovementEnable(false);
                StopMoving();
                SetAttackEnable(false);

                // Disable Collider so the dead body doesn't interact.
                GetComponent<Collider2D>().enabled = false;

                // Subtract one from the sorting order so other Actors are
                // rendered on top of the dead body.
                GetComponent<SpriteRenderer>().sortingOrder--;

                // Invoke the event. NOTE: called BEFORE the animation.
                OnActorDeath?.Invoke();

                animator.SetTrigger(m_DeathAnimParamName);
            }
            // Switching from dead to alive (respawning maybe)
            else if (m_isDead && !value) {
                SetMovementEnable(true);
                SetAttackEnable(true);
                GetComponent<Collider2D>().enabled = true;
                GetComponent<SpriteRenderer>().sortingOrder++;
                animator.ResetControllerState();
            }

            m_isDead = value;
        }
    }

    private string m_DamageAnimParamName = "Damage";
    private bool m_isTakingDamage = false;
    public bool isTakingDamage
    {
        get => m_isTakingDamage;
        protected set {
            // We are actually switching and start taking damage.
            if (m_isTakingDamage != value && value == true) {
                animator.SetTrigger(m_DamageAnimParamName);
            }

            m_isTakingDamage = value;
        }
    }


    private Vector2 m_attackDir = Vector2.right;
    public Vector2 attackDir
    {
        get => m_attackDir;
        protected set => m_attackDir = value;
    }

    public float speed
    {
        get => movement.speed;
        set => movement.speed = value;
    }

    protected EffectBase[] m_effects;


    // Check where it is used for a further explanation. Basically we look for
    // this string in the name of the parent and if it contains "Composite" we
    // will Destroy it instead of ourselves.
    private string m_magicWord = "Composite";


    // ---------- Events ----------
    public event Action OnAttackAnimationEnd;
    public event Action OnActorDeath;
    public event Action<GameObject> OnAttackHit;


    // ---------- Unity Methods ----------

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Assert(rb != null, $"object {name} doesn't have a RigidBody2D component");

        animator = GetComponent<Animator>();
        Debug.Assert(animator != null, $"object {name} doesn't have an Animator component");

        // NOTE: Actors are allowed to not have a HealthController.
        health = GetComponent<HealthController>();

        // NOTE: Actors are allowed to not have a MovementBase component, they won't move.
        movement = GetComponent<MovementBase>();

        // NOTE: Actors are allowed to not have a AttackBase component, they won't attack.
        attack = GetComponent<AttackBase>();

        // NOTE: Actors may not have any EffectBase component, they won't apply any effects.
        m_effects = GetComponents<EffectBase>();
    }

    protected virtual void OnEnable()
    {
        if (health != null) {
            health.OnDamageTaken += DamageTakenHandler;
            health.OnZeroHP += ZeroHPHandler;
        }

        StateMachineBehaviour[] behavList = animator.GetBehaviours<StateMachineBehaviour>();
        foreach (StateMachineBehaviour behav in behavList) {

            if (behav is AttackAnimBehaviour) {
                AttackAnimBehaviour attackBehav = behav as AttackAnimBehaviour;
                attackBehav.OnAttackAnimEnd += AttackAnimEndHandler;
            }
            else if (behav is TakeDamageAnimBehaviour) {
                TakeDamageAnimBehaviour takeDamageBehav = behav as TakeDamageAnimBehaviour;
                takeDamageBehav.OnTakeDamageAnimEnd += TakeDamageAnimEndHandler;
            }

            // Other behaviours are ignored.
        }

        if (attack != null) {
            attack.OnAttackHit += AttackHitHandler;
        }
    }

    protected virtual void OnDisable()
    {
        if (health != null) {
            health.OnDamageTaken -= DamageTakenHandler;
            health.OnZeroHP -= ZeroHPHandler;
        }

        StateMachineBehaviour[] behavList = animator.GetBehaviours<StateMachineBehaviour>();
        foreach (StateMachineBehaviour behav in behavList) {

            if (behav is AttackAnimBehaviour) {
                AttackAnimBehaviour attackBehav = behav as AttackAnimBehaviour;
                attackBehav.OnAttackAnimEnd -= AttackAnimEndHandler;
            }
            else if (behav is TakeDamageAnimBehaviour) {
                TakeDamageAnimBehaviour takeDamageBehav = behav as TakeDamageAnimBehaviour;
                takeDamageBehav.OnTakeDamageAnimEnd -= TakeDamageAnimEndHandler;
            }

            // Other behaviours are ignored.
        }

        if (attack != null) {
            attack.OnAttackHit -= AttackHitHandler;
        }
    }

    protected virtual void OnValidate()
    {
        enemyLayers = m_enemyLayers;
    }


    // ---------- MOVEMENT ----------
    protected virtual void FixedUpdate()
    {
        if (!isDead) {
            if (canMove) {
                if (movement != null) {
                    if (movement.speed > 0) {
                        if (movement.direction.sqrMagnitude > movement.moveThreshold) {
                            isMoving = true;
                            rb.linearVelocity = movement.direction * movement.speed;
                            UpdateDirection();
                            return;
                        }
                        else {
                            // No movement input.
                            isMoving = false;
                            rb.linearVelocity = Vector2.zero;
                        }
                    }
                }

                isMoving = false;
            }
        }
    }


    // ---------- Public Methods ----------
    public void SetMovementEnable(bool value)
    {
        canMove = value;
    }

    public void SetAttackEnable(bool value)
    {
        attackEnabled = value;
    }

    public void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public bool Attack()
    {
        return Attack(faceDir);
    }

    public virtual bool Attack(Vector2 direction)
    {
        if (attackEnabled) {
            attackDir = direction.normalized;
            faceDir = attackDir;

            if (attack is RangeAttack) {
                isShooting = true;
            }
            else {
                isAttacking = true;
            }

            return true;
        }

        return false;
    }

    public void TakeDamage(int damage)
    {
        if (health != null) {
            health.TakeDamage(damage);
        }
    }

    public bool Knockback(Vector2 direction, float force, float duration)
    {
        // NOTE: A knockback is an external force applied to the actor. It may
        // have canMove set to false, but a knockback can still move it.
        if (force > 0 && duration > 0) {
            rb.linearVelocity = direction.normalized * force;
            //Stun(duration);
            StartCoroutine(KnockbackCR(duration));
            return true;
        }

        return false;
    }

    public bool IsEnemy(ActorController actor)
    {
        return ((1 << actor.gameObject.layer) & enemyLayers) != 0;
    }


    // ---------- Helper Methods ----------
    private void UpdateDirection()
    {
        if (movement.direction.sqrMagnitude > movement.moveThreshold) {
            faceDir = movement.direction.normalized;
        }
    }

    private void CheckAndFlipDir()
    {
        Vector3 newScale = transform.localScale;
        if (faceDir.x < -0.1f && newScale.x > 0 ||
            faceDir.x > 0.1f && newScale.x < 0) {
            newScale.x *= -1;
            transform.localScale = newScale;
        }
    }

    private void Stun(float duration)
    {
        StartCoroutine(StunCR(duration));
    }


    // ---------- Coroutines ----------
    private IEnumerator StunCR(float duration)
    {
        canMove = false;
        attackEnabled = false;

        yield return new WaitForSeconds(duration);

        attackEnabled = true;
        canMove = true;
    }

    private IEnumerator KnockbackCR(float duration)
    {
        yield return StunCR(duration);

        StopMoving();
    }


    // ---------- Event Handlers ---------- 
    private void AttackAnimEndHandler()
    {
        if (isShooting) {
            isShooting = false;
        }
        else {
            isAttacking = false;
        }

        OnAttackAnimationEnd?.Invoke();
    }

    private void TakeDamageAnimEndHandler()
    {
        isTakingDamage = false;
    }

    private void DamageTakenHandler(int damage)
    {
        isTakingDamage = true;

        if (m_popupPrefab != null) {
            GameObject popupGO = Instantiate(m_popupPrefab, transform.position, Quaternion.identity);
            if (popupGO != null) {

                PopupController popup = popupGO.GetComponent<PopupController>();
                if (popup != null) {
                    popup.Setup(m_dmgPopupDuration, damage.ToString());
                }
            }
        }
    }

    protected virtual void ZeroHPHandler()
    {
        isDead = true;

        // Note: An actor may be in a Composite Hierarchy, where its parent acts
        // as a container of possibly many other parts (hp bar, buff/debuff
        // indicators, etc). If that's the case we check the name of the parent,
        // if it contains the magic word then we assume we are in such scenario
        // and we Destroy the parent. Otherwise just Destroy itself.
        Transform parent = transform.parent;
        float delay = 2;
        if (parent != null && parent.name.Contains(m_magicWord)) {
            Destroy(parent.gameObject, delay);
        }
        else {
            Destroy(gameObject, delay);
        }
    }

    protected virtual void AttackHitHandler(GameObject target)
    {
        foreach (OnHitEffect effect in m_effects) {
            if (effect.isActiveAndEnabled) {
                effect.Apply(target);
            }
        }

        OnAttackHit?.Invoke(target);
    }
}
