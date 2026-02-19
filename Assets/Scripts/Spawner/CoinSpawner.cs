using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField]
    public GameObject coin;

    [SerializeField]
    int spawnIntervalInSeconds = 30;

    [SerializeField]
    string coinName;

    int spawnedcoinCount = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         StartCoroutine(SpawnObjectEachSecond());
    }


    IEnumerator SpawnObjectEachSecond()
    {
        while (true) {
            SpawnObject();
            spawnedcoinCount++;
            yield return new WaitForSeconds(spawnIntervalInSeconds);
        }
    }

    void SpawnObject()
    {
        GameObject myObject = Instantiate(coin);
        myObject.name = coinName + spawnedcoinCount;
        myObject.transform.position = new Vector3(Random.Range(-8, 8), 6, Random.Range(-4,4));
    }
}
