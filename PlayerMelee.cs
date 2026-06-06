using UnityEngine;

public class PlayerMelee : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 1f;
    public float damage = 25f;

    public LayerMask enemyLayer;

    public float attackCooldown = 0.5f;
    private float nextAttack;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)
            && Time.time >= nextAttack)
        {
            Attack();

            nextAttack =
                Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange,
                enemyLayer
            );

        foreach (Collider2D hit in hits)
        {
            Health hp =
                hit.GetComponent<Health>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}