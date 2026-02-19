using UnityEngine;
using UnityEngine.SceneManagement;

public class ColisionScript : MonoBehaviour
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
            PlayerManager.Lose();
        }
    }
}
