using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] private Vector3 rotation;
    [SerializeField] private float rotationSpeed = 50f;

    int coinValue = 1;

    // Update is called once per frame
    void Update()
    {
        doRotation();
    }

    public int getCoinValue()
    {
        return coinValue;
    }

    private void doRotation()
    {
        transform.Rotate(rotation * Time.deltaTime * rotationSpeed);
    }
}
