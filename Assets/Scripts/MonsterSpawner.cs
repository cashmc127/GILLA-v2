using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private int monsterCount = 3;
    [SerializeField] private float spawnRadius = 18f;

    private readonly List<GameObject> spawnedMonsters = new List<GameObject>();

    private void OnEnable()
    {
        SpawnMonsters();
    }

    private void Update()
    {
        // The player rig may be created after this spawner. Keep looking until it exists.
        if (target != null) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) SetTarget(player.transform);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        foreach (GameObject monster in spawnedMonsters)
        {
            if (monster == null) continue;
            MonsterAI ai = monster.GetComponent<MonsterAI>();
            if (ai != null) ai.SetTarget(target);
        }
    }

    public void ClearMonsters()
    {
        foreach (GameObject monster in spawnedMonsters)
        {
            if (monster != null) Destroy(monster);
        }
        spawnedMonsters.Clear();
    }

    private void SpawnMonsters()
    {
        ClearMonsters();

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        for (int i = 0; i < monsterCount; i++)
        {
            Vector2 point = Random.insideUnitCircle * spawnRadius;
            GameObject monster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            monster.name = "Waterpark Stalker " + (i + 1);
            monster.transform.position = new Vector3(point.x, 1f, point.y + 12f);

            Rigidbody body = monster.AddComponent<Rigidbody>();
            body.constraints = RigidbodyConstraints.FreezeRotation;

            MonsterAI ai = monster.AddComponent<MonsterAI>();
            ai.SetTarget(target);

            Renderer renderer = monster.GetComponent<Renderer>();
            renderer.material.color = new Color(0.25f, 0.03f, 0.04f);

            spawnedMonsters.Add(monster);
        }
    }
}