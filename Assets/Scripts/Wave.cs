using System;
using UnityEngine;
[System.Serializable]

public class Wave
{
    public GameObject[] enemyPrefab;
    public int enemyCount;
    public float spawnInterval = 1f;
    public float waveInterval = 5f;
}