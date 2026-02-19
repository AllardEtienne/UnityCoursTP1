using UnityEngine;

public class BonusesCollision : MonoBehaviour
{
    GameObject player;

    private void Start()
    {
        player = GameObject.Find("Player");
    }
    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger detected with " + other.gameObject.name);
        if (other.gameObject.tag == "Player")
        {
            if (gameObject.tag == "SpeedBonuses")
            {
                player.GetComponent<PlayerManager>().ActivateSpeedBonus();
            }
            else if (gameObject.tag == "InvincibilityBonuses")
            {
                player.GetComponent<PlayerManager>().ActivateInvincibilityBonus();
            }
            Destroy(gameObject);
        }
    }
}
