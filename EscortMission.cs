
using UnityEngine;

public class EscortMission : MonoBehaviour
{
    public static Transform CurrentNPC { get; private set; }
    public static bool IsMissionActive { get; private set; }

    [SerializeField] private float protectionTime = 20f;
    [SerializeField] private GameObject chestPrefab;

    private bool missionActive = false;
    private float timer;
    private Transform player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (missionActive || !other.CompareTag("Player"))
            return;

        StartMission(other.transform);
    }

    private void StartMission(Transform playerTransform)
    {
        missionActive = true;
        IsMissionActive = true;
        CurrentNPC = transform;
        player = playerTransform;
        timer = 0f;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            if (movement != null)
                movement.SetTarget(transform);
        }

        Debug.Log("MISSÃO DE ESCOLTA INICIADA!");
    }

    private void Update()
    {
        if (!missionActive)
            return;

        timer += Time.deltaTime;

        if (timer >= protectionTime)
        {
            CompleteMission();
        }
    }

    private void CompleteMission()
    {
        missionActive = false;
        IsMissionActive = false;
        CurrentNPC = null;

        Debug.Log("MISSÃO CONCLUÍDA!");

        if (player != null && chestPrefab != null)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;

            if (direction == Vector2.zero)
                direction = Vector2.up;

            Vector2 chestPosition =
                (Vector2)player.position + direction * 3f;

            Instantiate(chestPrefab, chestPosition, Quaternion.identity);
        }

        ReturnEnemiesToPlayer();

        Destroy(gameObject);
    }

    public void FailMission()
    {
        if (!missionActive)
            return;

        missionActive = false;
        IsMissionActive = false;
        CurrentNPC = null;

        Debug.Log("MISSÃO FALHOU! O NPC foi derrotado!");

        ReturnEnemiesToPlayer();
    }

    private void ReturnEnemiesToPlayer()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject == null)
            return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            if (movement != null)
                movement.SetTarget(playerObject.transform);
        }
    }
}
