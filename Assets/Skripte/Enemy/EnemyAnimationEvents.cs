using UnityEngine;

public class EnemyAnimationEvents : MonoBehaviour
{
    private EnemyHitbox hitbox;
    private EnemyAI enemyAI;

    void Start()
    {
        enemyAI = GetComponentInParent<EnemyAI>();
        hitbox = GetComponentInChildren<EnemyHitbox>();
    }

    public void SetSlowWalkSpeed()
    {
        enemyAI.SetSlowWalkSpeed();
    }

    public void SetNormalWalkSpeed()
    {
        enemyAI.SetNormalWalkSpeed();
    }

    public void EnableHitbox()
    {
        hitbox.EnableHitbox();
    }

    public void DisableHitbox()
    {
        hitbox.DisableHitbox();
    }
}