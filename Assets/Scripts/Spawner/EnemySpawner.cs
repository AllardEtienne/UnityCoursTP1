using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    public GameObject projectile;

    [SerializeField]
    int spawnIntervalInSeconds = 3;
    [SerializeField]
    int numberOfProjectileToSpawn = 5;

    int spawnedProjectileCount = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (spawnedProjectileCount < numberOfProjectileToSpawn)
        {
            StartCoroutine(SpawnObjectEachSecond());
            spawnedProjectileCount++;
        }
    }

    void Update()
    {
        if (spawnedProjectileCount < numberOfProjectileToSpawn)
        {
            StartCoroutine(SpawnObjectEachSecond());
            spawnedProjectileCount++;
        }
    }


    IEnumerator SpawnObjectEachSecond()
    {
            SpawnObject();
            yield return new WaitForSeconds(spawnIntervalInSeconds);
    }

    void SpawnObject()
    {
        GameObject myObject = Instantiate(projectile);
        myObject.name = "Projectile" + spawnedProjectileCount;
        myObject.transform.position = new Vector3(Random.Range(-8, 8), 6, 0);
    }
}
