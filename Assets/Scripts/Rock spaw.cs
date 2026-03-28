using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    public GameObject rockPrefab;
    public Transform spawnPoint;
    public float spawnRate = 2f;

    void Start()
    {
        InvokeRepeating("SpawnRock", 1f, spawnRate);
    }

    void SpawnRock()
    {
        Vector3 randomPos = spawnPoint.position + new Vector3(Random.Range(-2f,2f),0,0);
GameObject rock = Instantiate(rockPrefab, spawnPoint.position, Quaternion.identity);
    Destroy(rock, 7f);
    }
}