using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damage = 10f;
    public float damageInterval = 1f;

    private float nextDamageTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (Time.time < nextDamageTime)
            return;

        Health hp = collision.gameObject.GetComponent<Health>();

        if (hp != null)
        {
            hp.TakeDamage(damage);
            nextDamageTime = Time.time + damageInterval;
        }
    }
}