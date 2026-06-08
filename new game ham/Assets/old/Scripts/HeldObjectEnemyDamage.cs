using UnityEngine;

public class HeldObjectEnemyDamage : MonoBehaviour
{
    [SerializeField] private float minimumDamageSpeed = 3f;
    [SerializeField] private float damagePerSpeed = 5f;
    [SerializeField] private int maxDamage = 40;
    [SerializeField] private int durabilityCostPerHit = 5;
    [SerializeField] private float damageCooldown = 0.2f;

    private ObjectHealth objectHealth;
    private float nextDamageTime;

    private void Awake()
    {
        objectHealth = GetComponent<ObjectHealth>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamageEnemy(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamageEnemy(collision);
    }

    private void TryDamageEnemy(Collision2D collision)
    {
        if (Time.time < nextDamageTime)
        {
            return;
        }

        EnemyHealth enemyHealth = collision.collider.GetComponentInParent<EnemyHealth>();
        if (enemyHealth == null)
        {
            return;
        }

        float hitSpeed = collision.relativeVelocity.magnitude;
        if (hitSpeed < minimumDamageSpeed)
        {
            return;
        }

        int damage = Mathf.Clamp(Mathf.RoundToInt(hitSpeed * damagePerSpeed), 1, maxDamage);
        enemyHealth.TakeDamage(damage);
        DamageObjectDurability();
        nextDamageTime = Time.time + damageCooldown;
    }

    private void DamageObjectDurability()
    {
        if (objectHealth == null)
        {
            objectHealth = GetComponent<ObjectHealth>();
        }

        if (objectHealth != null)
        {
            objectHealth.TakeDamage(durabilityCostPerHit);
        }
    }
}
