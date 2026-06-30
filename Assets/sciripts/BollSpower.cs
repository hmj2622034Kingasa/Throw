using UnityEngine;
using System.Collections.Generic;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;

    [Header("スポーン設定")]
    public float spawnInterval = 1.5f;
    public float spawnRangeX = 10f;
    public float spawnY = 5f;

    [Header("制限")]
    public int maxBalls = 10;

    [Header("プレイヤー回避")]
    public Transform player;
    public float safeDistance = 2.5f;

    private List<GameObject> spawnedBalls = new List<GameObject>();

    void Start()
    {
        InvokeRepeating(nameof(SpawnBall), 1f, spawnInterval);
    }

    void SpawnBall()
    {
        spawnedBalls.RemoveAll(b => b == null);

        if (spawnedBalls.Count >= maxBalls)
            return;

        Vector3 spawnPos;
        int tryCount = 0;

        do
        {
            float x = Random.Range(-spawnRangeX, spawnRangeX);
            spawnPos = new Vector3(x, spawnY, 0);
            tryCount++;

        } while (Vector3.Distance(spawnPos, player.position) < safeDistance && tryCount < 20);

        GameObject ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
        spawnedBalls.Add(ball);
    }
}