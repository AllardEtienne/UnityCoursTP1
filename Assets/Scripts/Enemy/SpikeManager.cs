using System;
using UnityEngine;

public class SpikeManager : MonoBehaviour
{
    bool isActive = false;

    float xSpawn;
    float zSpawn;

    [SerializeField]
    float spikeSpeed;

    [SerializeField]
    float heightLimit = 1.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        resetPosition();
    }

    void Update()
    {
        if (isActive)
        {
            MoveUpClamped();
        }
    }

    private void MoveUpClamped()
    {
        Vector3 pos = transform.position;
        float nextY = pos.y + spikeSpeed * Time.deltaTime;

        if (nextY >= heightLimit)
        {
            pos.y = heightLimit;
            transform.position = pos;
            isActive = false;
        }
        else
        {
            pos.y = nextY;
            transform.position = pos;
        }
    }

    public void resetPosition()
    {
        gameObject.transform.position = new Vector3(gameObject.transform.position.x, 4.0f, gameObject.transform.position.z);
    }

    public void spikeActive()
    {
        isActive = true;
    }
}
