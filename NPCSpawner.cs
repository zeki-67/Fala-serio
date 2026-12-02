
using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private float spawnInterval = 600f;
    [SerializeField] private float spawnDistance = 5f;

    private Transform player;
    private float timer;

    private void Start()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("NPCSpawner: Player não encontrado!");
        }
    }

    private void Update()
    {
        if (player == null || npcPrefab == null)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnNPC();
            timer = 0f;
        }
    }

    private void SpawnNPC()
    {
        Vector2 direction = Random.insideUnitCircle.normalized;

        if (direction == Vector2.zero)
            direction = Vector2.up;

        Vector2 spawnPosition =
            (Vector2)player.position + direction * spawnDistance;

        Instantiate(npcPrefab, spawnPosition, Quaternion.identity);

        Debug.Log("Um NPC apareceu!");
    }
}
