using UnityEngine;

public class TrapManager : MonoBehaviour
{
    bool isTrapActive = false;

    int counter = 0;

    [SerializeField]
    GameObject[] spike;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deactivateSpike();
    }

    // Update is called once per frame
    void Update()
    {
        if (isTrapActive)
        {
            counter++;
            if (counter >= 60)
            {
                activateSpike();
                
            }
            if (counter >= 700)
            {
                deactivateSpike();
                isTrapActive = false;
                counter = 0;
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isTrapActive)
        {
            isTrapActive = true;
            other.GetComponent<PlayerManager>().updateScore(+10);
        }
    }

    private void activateSpike()
    {
        for (int i = 0; i < spike.Length; i++)
        {
            spike[i].SetActive(true);
            spike[i].GetComponent<SpikeManager>().spikeActive();
        }
    }

    private void deactivateSpike()
    {
        for (int i = 0; i < spike.Length; i++)
        {
            spike[i].GetComponent<SpikeManager>().resetPosition();
            spike[i].SetActive(false);
        }
    }
}
