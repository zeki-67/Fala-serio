
using UnityEngine;

public class PlayerLevelSystem : MonoBehaviour
{
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int killsToNextLevel = 5;

    private int currentKills = 0;

    public int CurrentLevel => currentLevel;

    public void RegisterKill()
    {
        currentKills++;

        Debug.Log("Eliminações: " + currentKills +
                  "/" + killsToNextLevel);

        if (currentKills >= killsToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        currentKills = 0;

        killsToNextLevel += 3;

        PlayerShooter shooter = GetComponent<PlayerShooter>();

        if (shooter != null)
        {
            shooter.LevelUp();
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            if (health != null)
            {
                health.LevelUp();
            }

            if (movement != null)
            {
                movement.LevelUp();
            }
        }

        Debug.Log("LEVEL UP! Novo nível: " + currentLevel);
    }
}
