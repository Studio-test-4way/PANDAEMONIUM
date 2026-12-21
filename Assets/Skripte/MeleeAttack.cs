
using UnityEngine;
using System.Collections;

public class MeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackDamage = 50f;
    public float attackRange = 4f;
    public float attackCooldown = 2f;
    public float attackDelay = 0.7f;
    public bool canAttack = true;

    [Header("References")]
    public Animator swordAnimator;
    public Camera playerCamera;

    private float nextAttackTime;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime && canAttack == true)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (swordAnimator != null)
        {
            swordAnimator.SetTrigger("Attack");
        }

        StartCoroutine(DealDamage());
    }

    IEnumerator DealDamage()
    {
        RaycastHit hit;

        if (Physics.Raycast(playerCamera.transform.position,
            playerCamera.transform.forward, out hit, attackRange))
        {
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();


            if (enemy)
            {
                yield return new WaitForSeconds(attackDelay);

                enemy.TakeDamage(attackDamage);
            }
            
        }
    }
}
