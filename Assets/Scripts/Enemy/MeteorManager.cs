using UnityEngine;

public  class MeteorManager : MonoBehaviour
{
    [SerializeField]
    float meteorSpeed;

    [SerializeField]
    GameObject meteorPit;

    bool onGround = false;
    int counter = 0;

    float xSpawn;
    float ySpawn = 20.0f;
    float zSpawn;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void  Start()
    {
        gameObject.transform.position = randomspawn();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        if (!onGround)
        {
            gameObject.transform.Translate(Vector3.down * meteorSpeed * Time.deltaTime);
        }
        if (onGround)
        {
            counter++;
            if (counter >= 300)
            {
                respawn();
                onGround = false;
                counter = 0;
            }
        }

    }

    public void groundHit()
    {
        meteorPit.SetActive(true);
        onGround = true;
    }
    public void respawn() {
        meteorPit.SetActive(false);
        gameObject.transform.position = randomspawn();
    }

    private Vector3 randomspawn()
    {
        xSpawn = Random.Range(-9.0f, 9.0f);
        zSpawn = Random.Range(-5.0f, 5.0f);
        
        return new Vector3(xSpawn, ySpawn, zSpawn);
    }

}
