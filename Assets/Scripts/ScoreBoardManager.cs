using UnityEngine;
using TMPro;

public class ScoreBoardManager : MonoBehaviour
{
    public GameObject scoreText;
    public GameObject timeText;
    public GameObject speedText;
    public GameObject invicibilityText;

    
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = "Score: 0";
        timeText.GetComponent<TextMeshProUGUI>().text = "Time: 0s";
        speedText.GetComponent<TextMeshProUGUI>().text = "";
        invicibilityText.GetComponent<TextMeshProUGUI>().text = "";
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        updateScore();
        updateTime();
        updateSpeedBonus();
        updateInvincibilityBonus();
    }

    void updateScore()
    {
        int score = player.GetComponent<PlayerManager>().score;
        scoreText.GetComponent<TextMeshProUGUI>().text = "Score: " + score;
    }

    void updateTime()
    {
        float time = Time.timeSinceLevelLoad;
        timeText.GetComponent<TextMeshProUGUI>().text = "Time: " + Mathf.FloorToInt(time) + "s";
    }

    void updateSpeedBonus()
    {
        if (player.GetComponent<PlayerManager>().speedBonusActive)
        {
            speedText.GetComponent<TextMeshProUGUI>().text = "Speed Bonus : " + FramesToSeconds(player.GetComponent<PlayerManager>().speedBonusDuration + 60);
        }
        else
        {
            speedText.GetComponent<TextMeshProUGUI>().text = "";
        }
    }

    void updateInvincibilityBonus()
    {
        if (player.GetComponent<PlayerManager>().invincibilityBonusActive)
        {
            invicibilityText.GetComponent<TextMeshProUGUI>().text = "Invincibility Bonus : " + FramesToSeconds(player.GetComponent<PlayerManager>().invincibilityBonusDuration + 60);
        }
        else
        {
            invicibilityText.GetComponent<TextMeshProUGUI>().text = "";
        }
    }

    public static string FramesToSeconds(int frames)
    {
        int seconds = frames / 60;
        return seconds + " s";
    }


}
