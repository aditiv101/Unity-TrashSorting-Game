using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public List<GameObject> trashPrefabs; // Drag all trash prefabs here in Inspector
    public float spawnInterval = 2f;      // Time between spawns
    public Vector2 spawnAreaMin;          // Bottom-left corner of spawn area
    public Vector2 spawnAreaMax;          // Top-right corner of spawn area
    public float minY = -1.8f;            // Y-axis limit
    public int maxSpawns = -1;            // -1 for infinite
    private bool isSpawning = true;
    private int spawnedCount = 0;

    void Start()
    {
        StartCoroutine(SpawnTrashRoutine());
    }

    IEnumerator SpawnTrashRoutine()
    {
        while (isSpawning)
        {
            SpawnTrash();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnTrash()
    {
        if (trashPrefabs.Count == 0) return;
        if (maxSpawns >= 0 && spawnedCount >= maxSpawns)
        {
            StopSpawning();
            return;
        }

        // Pick a random prefab
        GameObject trashPrefab = trashPrefabs[Random.Range(0, trashPrefabs.Count)];

        // Random spawn position
        float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float y = Random.Range(Mathf.Max(spawnAreaMin.y, minY), spawnAreaMax.y);

        Instantiate(trashPrefab, new Vector3(x, y, 0), Quaternion.identity);
        spawnedCount++;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public bool IsSpawning()
    {
        return isSpawning;
    }
}
