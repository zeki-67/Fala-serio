
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            GameObject player = GameObject.Find("Player");

            if (player != null)
            {
                PlayerLevelSystem levelSystem =
                    player.GetComponent<PlayerLevelSystem>();

                if (levelSystem != null)
                {
                    levelSystem.RegisterKill();
                }
            }

            Destroy(gameObject);
        }
    }

    public void LevelUp()
    {
        maxHealth += 1;
        currentHealth += 1;

        Debug.Log("Vida do inimigo aumentou para: " + maxHealth);
    }
}
