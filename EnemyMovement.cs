
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;

    private Transform target;
    private Transform player;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            // Só define o jogador como alvo
            // se nenhum outro alvo tiver sido definido.
            if (target == null)
            {
                target = player;
            }
        }
        else
        {
            Debug.LogError("Player não encontrado! Confira o nome na Hierarchy.");
        }
    }

    private void FixedUpdate()
    {
        if (target == null)
            return;

        Vector2 direction =
            ((Vector2)target.position - rb.position).normalized;

        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void LevelUp()
    {
        speed *= 1.1f;

        Debug.Log("Velocidade do inimigo aumentou para: " + speed);
    }
}
