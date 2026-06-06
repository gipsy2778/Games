using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthSlider;

    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            if (CompareTag("Player"))
            {
                GameManager.instance.GameOver();
            }
            else
            {
                GameManager.instance.AddScore(10);
                Destroy(gameObject);
            }
        }
    }
}