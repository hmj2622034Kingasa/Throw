using UnityEngine;

public class MeatSpawner : MonoBehaviour
{
    public GameObject meatPrefab;

    public float spawnInterval = 2f;

    public float range = 20f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnMeat), 1f, spawnInterval);
    }

    void SpawnMeat()
    {
        Vector3 pos = new Vector3(
            Random.Range(-range, range),
            0.5f,
            Random.Range(-range, range));

        Instantiate(meatPrefab, pos, Quaternion.identity);
    }
}