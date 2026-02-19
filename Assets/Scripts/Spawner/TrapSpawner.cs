using UnityEngine;
using System.Collections;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField]
    public GameObject projectile;


    int spawnedProjectileCount = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnObject(9, 5);
        spawnedProjectileCount++;
        SpawnObject(-9, 5);
        spawnedProjectileCount++;
        SpawnObject(9, -5);
        spawnedProjectileCount++;
        SpawnObject(-9, -5);
        spawnedProjectileCount++;
    }

    void SpawnObject(int x, int z)
    {
        GameObject myObject = Instantiate(projectile);
        myObject.name = "Trap" + spawnedProjectileCount;
        myObject.transform.position = new Vector3(x, 5, z);
    }
}
