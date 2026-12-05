
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("References")]
    public Slider healthBar;
    public Transform RespawnPoint;
    private PlayerMovement PlayerMovement;

    void Start()
    {
        PlayerMovement = GetComponent<PlayerMovement>();
        currentHealth = maxHealth;

        healthBar.maxValue = maxHealth;
        healthBar.minValue = 0;
        healthBar.value = currentHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        healthBar.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        currentHealth = maxHealth;
        healthBar.value = currentHealth;

        PlayerMovement.ResetStamina();

        CharacterController controller = GetComponent<CharacterController>();

        controller.enabled = false;
        transform.position = RespawnPoint.position;
        transform.rotation = RespawnPoint.rotation;
        controller.enabled = true;
    }
}
