
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnDistance = 7f;

    private Transform player;
    private PlayerLevelSystem levelSystem;
    private float timer;

    private void Start()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            levelSystem = playerObject.GetComponent<PlayerLevelSystem>();
        }
        else
        {
            Debug.LogError("EnemySpawner: Player não encontrado!");
        }
    }

    private void Update()
    {
        if (player == null || enemyPrefab == null)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        Vector2 direction = Random.insideUnitCircle.normalized;

        if (direction == Vector2.zero)
            direction = Vector2.up;

        Vector2 spawnPosition =
            (Vector2)player.position + direction * spawnDistance;

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        if (levelSystem != null)
        {
            int levelUps = levelSystem.CurrentLevel - 1;

            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            for (int i = 0; i < levelUps; i++)
            {
                if (health != null)
                    health.LevelUp();

                if (movement != null)
                    movement.LevelUp();
            }
        }

        if (EscortMission.CurrentNPC != null)
        {
            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            if (movement != null)
            {
                movement.SetTarget(EscortMission.CurrentNPC);
            }
        }
    }
}
