using System.Runtime.CompilerServices;
using UnityEngine;

public class InputMovement : MonoBehaviour
{
    [SerializeField]
    private float baseSpeed = 5.0f;

    private float speed;

    void Start()
    {
        speed = baseSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        transform.Translate(movement * Time.deltaTime * speed);
    }

    public void SetSpeed(float newSpeed)
    {
        speed = speed * newSpeed;
    }

    public void ResetSpeed()
    {
        speed = baseSpeed;
    }
}

