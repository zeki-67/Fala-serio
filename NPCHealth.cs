
using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 10;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!EscortMission.IsMissionActive)
            return;

        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("Vida do NPC: " + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("O NPC foi derrotado! Missão falhou!");

        EscortMission mission = GetComponent<EscortMission>();

        if (mission != null)
        {
            mission.FailMission();
        }

        Destroy(gameObject);
    }
}
