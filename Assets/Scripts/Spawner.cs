using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject packagePrefab;
    [SerializeField] GameObject customerPrefab;
    [SerializeField] Transform[] spawnPoints;

    int lastIndex = -1;
    public GameObject Target { get; private set; }

    public string ConfigurationError()
    {
        if (!packagePrefab) return "Spawner.packagePrefab";
        if (!customerPrefab) return "Spawner.customerPrefab";
        if (spawnPoints == null || spawnPoints.Length == 0) return "Spawner.spawnPoints";
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (!spawnPoints[i]) return $"Spawner.spawnPoints[{i}]";
        }
        return null;
    }

    public void Clear()
    {
        if (Target)
        {
            Target.SetActive(false);
            Destroy(Target);
        }
        Target = null;
        lastIndex = -1;
    }

    public void SpawnPackage()
    {
        Spawn(packagePrefab);
    }

    public void SpawnCustomer()
    {
        Spawn(customerPrefab);
    }

    void Spawn(GameObject prefab)
    {
        int index;

        if (lastIndex < 0 || spawnPoints.Length < 2)
        {
            index = Random.Range(0, spawnPoints.Length);
        }
        else
        {
            index = Random.Range(0, spawnPoints.Length - 1);
            if (index >= lastIndex) index++;
        }

        lastIndex = index;
        Target = Instantiate(prefab, spawnPoints[index].position, Quaternion.identity);
    }
}
