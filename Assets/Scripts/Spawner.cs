using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject packagePrefab;
    [SerializeField] GameObject customerPrefab;
    [SerializeField] Transform[] spawnPoints;

    int lastIndex = -1;

    void Start()
    {
        SpawnPackage();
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
        Instantiate(prefab, spawnPoints[index].position, Quaternion.identity);
    }
}