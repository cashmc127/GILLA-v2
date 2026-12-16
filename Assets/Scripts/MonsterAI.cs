using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MonsterAI : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackCooldown = 2f;

    private Rigidbody body;
    private float nextAttackTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;

        if (distance > detectionRange || distance < 0.001f) return;

        Vector3 direction = offset.normalized;
        body.MoveRotation(Quaternion.LookRotation(direction));

        if (distance > attackRange)
        {
            body.MovePosition(body.position + direction * moveSpeed * Time.fixedDeltaTime);
        }
        else if (Time.time >= nextAttackTime)
        {
            PlayerHealth health = target.GetComponentInParent<PlayerHealth>();
            if (health != null) health.TakeDamage(attackDamage);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
