using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public int score = 0;

    public bool speedBonusActive = false;
    public int speedBonusDuration;

    [SerializeField]
    float speedBonusesValue = 2.0f;

    public bool invincibilityBonusActive = false;
    public int invincibilityBonusDuration;

    const int bonusesDuration = 180;



    public void updateScore(int points)
    {
        score += points;
    }

    void Start()
    {
        gameObject.transform.position = new Vector3(0.0f, 5.0f, 0.0f);
        speedBonusDuration = bonusesDuration;
        invincibilityBonusDuration = bonusesDuration;
    }

    private void Update()
    {
        if (speedBonusActive)
        {
            playSpeedBonuses();
        }
        if (invincibilityBonusActive)
        {
            playInvincibleBonuses();
        }
    }

    void playSpeedBonuses() {
         speedBonusDuration--;
        if(!speedBonusActive)
            {
                speedBonusActive = true;
                gameObject.GetComponent<InputMovement>().SetSpeed(speedBonusesValue);
            }
        if (speedBonusDuration <= 0)
         {
             speedBonusActive = false;
             gameObject.GetComponent<InputMovement>().ResetSpeed();
            speedBonusDuration = bonusesDuration;
        }
    }

    void playInvincibleBonuses()
    {
        invincibilityBonusDuration--;
        if(!invincibilityBonusActive)
        {
            invincibilityBonusActive = true;
        }
        if (invincibilityBonusDuration <= 0)
        {
            invincibilityBonusActive = false;
            invincibilityBonusDuration = bonusesDuration;
        }
    }

    public void Lose()
    {
        if (invincibilityBonusActive)
        {
            return;
        }
        updateScore(-10);
        SceneManager.LoadScene("GameOverScene");
    }

    public void ActivateSpeedBonus()
    {
        speedBonusDuration = bonusesDuration;
        playSpeedBonuses();
    }
    public void ActivateInvincibilityBonus()
    {
        invincibilityBonusDuration = bonusesDuration;
        playInvincibleBonuses();
    }
}
