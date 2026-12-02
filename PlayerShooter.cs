
using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float attackRange = 10f;

    private float currentFireRate;
    private int currentDamage = 1;
    private float timer;

    private void Awake()
    {
        currentFireRate = fireRate;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= currentFireRate)
        {
            Transform target = FindNearestEnemy();

            if (target != null)
            {
                Shoot(target);
                timer = 0f;
            }
        }
    }

    private Transform FindNearestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        Transform nearest = null;
        float nearestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy.transform;
            }
        }

        return nearest;
    }

    private void Shoot(Transform target)
    {
        GameObject projectile = Instantiate(
            projectilePrefab,
            transform.position,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.SetTarget(target);
            projectileScript.SetDamage(currentDamage);
        }
    }

    public void LevelUp()
    {
        currentDamage += 1;
        currentFireRate *= 0.85f;

        Debug.Log("Dano atual: " + currentDamage);
        Debug.Log("Intervalo de ataque: " + currentFireRate);
    }

    public void IncreaseAttackSpeed(float multiplier)
    {
        currentFireRate /= multiplier;
        Debug.Log("Velocidade de ataque aumentada!");
    }
}
