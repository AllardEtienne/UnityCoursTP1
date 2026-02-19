using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    private void Start()
    {
        Application.targetFrameRate = 60;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            
            other.gameObject.GetComponent<ProjectileManager>().respawn();
        }
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.transform.position = new Vector3(0.0f, 5.0f, 0.0f);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Meteor"))
        {
            other.gameObject.GetComponent<MeteorManager>().groundHit();
        }
    }
}
