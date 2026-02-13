using UnityEngine;

public class WaveController : MonoBehaviour
{
    public Transform[] spawnPoints;

    public Wave wave;
    private int spawnedEnemies = 0;
    private float nextSpawnTime = 0f;

    public void ChangeWave(Wave wave)
    {
        this.wave = wave;
        spawnedEnemies = 0;
        nextSpawnTime = Time.time;
    }

    public bool IsCompleted()
    {
        return spawnedEnemies >= wave.enemyCount;
    }


    void Update()
    {
        // 10,11 ,12,13,14
        float time = Time.time;
        if (spawnedEnemies < wave.enemyCount && time > nextSpawnTime)
        { 
           Spawn();
           spawnedEnemies++;
           nextSpawnTime = time + wave.spawnInterval;
        }
    }
    void Spawn()
    {
        int enemyIndex = Random.Range(0, wave.enemyPrefab.Length);
        int pointIndex = Random.Range(0, spawnPoints.Length);

        var prefab = wave.enemyPrefab[enemyIndex];
        var point = spawnPoints[pointIndex];

        Instantiate(
            prefab, 
            point.position, 
            Quaternion.Euler(0, 180, 0)
            );
    }
}
