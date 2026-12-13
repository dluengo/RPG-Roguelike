using System;
using UnityEditor.Build;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ProjectileController : MonoBehaviour
{
    // ---------- Members ----------
    [Header("--- ProjectileController Settings ---")]
    [SerializeField] protected int damage;
    [SerializeField] protected float speed;
    [SerializeField] protected float lifeSpawn = 2f;
    [SerializeField] protected float rotationOffset;

    private Vector2 direction;
    private GameObject throwerGO;
    private LayerMask enemyLayers;


    // ---------- Events ----------
    public event Action<GameObject> OnProjectileHit;


    // ---------- Unity Methods ----------
    private void Start()
    {
        
        Destroy(gameObject, lifeSpawn);
    }


    // ---------- Collision Methods ----------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        HealthController health = collision.GetComponent<HealthController>();

        ActorController throwerActor = throwerGO.GetComponent<ActorController>();
        TrapController throwerTrap = throwerGO.GetComponent<TrapController>();

        ActorController triggerActor = collision.GetComponent<ActorController>();

        if (health != null) {
            if (throwerActor != null && triggerActor != null && throwerActor.IsEnemy(triggerActor) ||
                throwerTrap != null && throwerTrap.IsEnemy(triggerActor)) {

                health.TakeDamage(damage);
                OnProjectileHit?.Invoke(collision.gameObject);
                Destroy(gameObject);
            }
        }
    }

    // ---------- Class Methods ---------- 
    public static ProjectileController CreateProjectile(
        GameObject projectilePrefab,
        Vector2 spawnCoords,
        Vector2 direction,
        float rotationOffset,
        GameObject thrower,
        int damage = 1,
        float speed = 10)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle += rotationOffset;

        ProjectileController newProjectile = Instantiate(
            projectilePrefab,
            spawnCoords,
            Quaternion.Euler(0, 0, angle)
            ).GetComponent<ProjectileController>();
        newProjectile.direction = direction.normalized;
        newProjectile.speed = speed;
        newProjectile.throwerGO = thrower;
        newProjectile.damage = damage;

        ActorController throwerActor = thrower.GetComponent<ActorController>();
        TrapController throwerTrap = thrower.GetComponent<TrapController>();
        if (throwerActor != null) {
            newProjectile.enemyLayers = throwerActor.enemyLayers;
        }
        else if (throwerTrap != null) {
            newProjectile.enemyLayers = throwerTrap.enemyLayers;
        }
        else {
            Debug.LogWarning("ProjectileController.CreateProjectile: thrower GameObject does not have an ActorController or TrapController component.");
        }

        Rigidbody2D rb = newProjectile.GetComponent<Rigidbody2D>();
        rb.linearVelocity = newProjectile.direction * speed;

        return newProjectile;
    }
}
