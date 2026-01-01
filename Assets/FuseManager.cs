using UnityEngine;

public class FuseManager : MonoBehaviour
{
    public static FuseManager Instance;

    public GameObject fusePrefab;
    public Transform[] spawnPoints;

    private bool hasSpawned = false;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        SpawnFuse();
    }

    void SpawnFuse()
    {
        if (hasSpawned) return;

        if (spawnPoints.Length == 0 || fusePrefab == null)
        {
            Debug.LogError("FuseManager: Missing prefab or spawn points");
            return;
        }

        int index = Random.Range(0, spawnPoints.Length);
        Instantiate(fusePrefab, spawnPoints[index].position, spawnPoints[index].rotation);

        hasSpawned = true;
    }
}
