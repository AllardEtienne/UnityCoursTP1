using UnityEngine;

public  class ProjectileManager : MonoBehaviour
{
    [SerializeField]
    float projectileSpeed;

    float randSpawn;


    float xSpawn;
    float ySpawn = 5.0f;
    float zSpawn;

    float xDirection;
    float zDirection;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void  Start()
    {
        randSpawn = Random.Range(0.0f, 4.0f);
        gameObject.transform.position = randomspawn();
        direction();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = new Vector3(xDirection, 0.0f, zDirection);
        gameObject.transform.Translate(direction * projectileSpeed * Time.deltaTime);
    }

    public void respawn() { 
        randSpawn = Random.Range(0.0f, 4.0f);
        gameObject.transform.position = randomspawn();
        direction();
    }

    private Vector3 randomspawn()
    {
        if (randSpawn < 1.0f)
        {
            //up
            xSpawn = Random.Range(-10.0f, 10.0f);
            zSpawn = 6.0f;
        }
        else if (randSpawn >= 1.0f && randSpawn < 2.0f)
        {
            //down
            xSpawn = Random.Range(-10.0f, 10.0f);
            zSpawn = -6.0f;
        }
        else if (randSpawn >= 2.0f && randSpawn < 3.0f)
        {
            //left
            xSpawn = -10.0f;
            zSpawn = Random.Range(-6.0f, 6.0f);
        }
        else
        {
            //right
            xSpawn = 10.0f;
            zSpawn = Random.Range(-6.0f, 6.0f);
        }
        return new Vector3(xSpawn, ySpawn, zSpawn);
    }

    private void direction()
    {
        if (randSpawn < 1.0f)
        {
            //up
            xDirection = Random.Range(-1.0f, 1.0f);
            zDirection = -1.0f;
        }
        else if (randSpawn >= 1.0f && randSpawn < 2.0f)
        {
            //down
            xDirection = Random.Range(-1.0f, 1.0f);
            zDirection = 1.0f;
        }
        else if (randSpawn >= 2.0f && randSpawn < 3.0f)
        {
            //left
            xDirection = 1.0f;
            zDirection = Random.Range(-1.0f, 1.0f);
        }
        else
        {
            //right
            xDirection = -1.0f;
            zDirection = Random.Range(-1.0f, 1.0f);
        }
    }

}
