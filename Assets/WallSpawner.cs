using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject wallPrefab;
    public float spawnCooldown;

    float time = 0f;

    private void Start()
    {
        Spawn();
    }
    void FixedUpdate()
    {
        time += Time.fixedDeltaTime;
        if (time > spawnCooldown)
        {
            Spawn();
            time = 0f;
        }
    }

    void Spawn()
    {
        float randomSpawnY = Random.Range(-2.6f, 0.65f);
        Instantiate(wallPrefab, new Vector3(spawnPoint.position.x, randomSpawnY, spawnPoint.position.z), Quaternion.identity);
    }
}
