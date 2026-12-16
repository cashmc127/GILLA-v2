
using UnityEngine;

public class MonsterAI : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 3f;
    public float detectionRange = 15f;
    public float attackRange = 2f;
    public float attackDamage = 15f;
    public float attackCooldown = 2f;

    private float nextAttack;

    void Update()
    {
        if (target == null) return;

        float distance = Vector3.Distance(
            transform.position, target.position
        );

        if (distance > detectionRange) return;

        Vector3 direction =
            target.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        if (distance > attackRange)
        {
            transform.position += direction.normalized *
                moveSpeed * Time.deltaTime;
        }
        else if (Time.time >= nextAttack)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();

            if (health != null)
                health.TakeDamage(attackDamage);

            nextAttack = Time.time + attackCooldown;
        }
    }
}
