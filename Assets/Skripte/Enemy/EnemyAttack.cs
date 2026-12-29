
using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    public float damage = 10f;

    private bool canDamage = false;

    public void EnableHitbox()
    {
        canDamage = true;
    }

    public void DisableHitbox()
    {
        canDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDamage)
            return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
                canDamage = false;
            }
        }
    }
}
