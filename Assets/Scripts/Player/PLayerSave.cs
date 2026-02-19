using UnityEngine;

public class PLayerSave : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            PlayerPrefs.SetInt("Score", 100);
            Debug.Log("Game Saved");
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            int score = PlayerPrefs.GetInt("Score");
            Debug.Log("Loaded Score: " + score);
        }
    }
}
