using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private int monsterCount = 3;
    [SerializeField] private float spawnRadius = 18f;

    private void Start()
    {
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        for (int i = 0; i < monsterCount; i++)
        {
            Vector2 point = Random.insideUnitCircle * spawnRadius;
            var monster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            monster.name = "Waterpark Stalker " + (i + 1);
            monster.transform.position = new Vector3(point.x, 1, point.y + 12);
            monster.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            monster.AddComponent<MonsterAI>().SetTarget(target);
            monster.GetComponent<Renderer>().material.color = new Color(0.25f, 0.03f, 0.04f);
        }
    }

    public void SetTarget(Transform newTarget) { target = newTarget; }
}
