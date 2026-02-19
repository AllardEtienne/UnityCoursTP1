using UnityEngine;

public class ScoreCollision : MonoBehaviour
{
    PlayerManager PlayerManager;

    private void Start()
    {
        PlayerManager = GameObject.Find("Player").GetComponent<PlayerManager>();
    }
    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger detected with " + other.gameObject.name);
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerManager>().updateScore(gameObject.GetComponent<CoinManager>().getCoinValue());
            Destroy(gameObject);
        }
    }
}
