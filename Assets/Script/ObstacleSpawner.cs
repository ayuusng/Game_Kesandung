using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Prefabs")]
    public GameObject ayamPrefab;
    public GameObject babiPrefab;

    [Header("Spawn Chance")]
    [Range(0, 100)]
    public int spawnChance = 80;

    private GameObject currentObstacle;

    void Start()
    {
        SpawnObstacle();
    }

    public void SpawnObstacle()
    {
        if (currentObstacle != null)
        {
            Destroy(currentObstacle);
        }

        if (Random.Range(0, 100) > spawnChance)
            return;

        GameObject prefab = (Random.value < 0.5f) ? ayamPrefab : babiPrefab;

        // Spawn menggunakan rotasi prefab
        currentObstacle = Instantiate(
            prefab,
            transform.position,
            prefab.transform.rotation
        );

        // Jadikan child Spawn
        currentObstacle.transform.SetParent(transform, true);

        // Kembalikan ke posisi Spawn
        currentObstacle.transform.localPosition = Vector3.zero;

        // Kembalikan rotasi lokal sesuai prefab
        currentObstacle.transform.localRotation = prefab.transform.localRotation;
    }
}