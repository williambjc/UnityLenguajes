using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int score = 0;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Puntos: " + score);
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log("Vida actual: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Daño recibido. Vida actual: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Jugador derrotado");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}