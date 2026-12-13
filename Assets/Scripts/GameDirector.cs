using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
     public TMP_Text moneyText;
     public TMP_Text timerText;

     public float gameTime = 60f;

     private int money = 0;
     private float remainingTime;

     private bool gameOver = false;

     void Start()
     {
          Time.timeScale = 1f;

          remainingTime = gameTime;

          UpdateMoneyUI();
          UpdateTimerUI();
     }

     void Update()
     {
          if (gameOver)
               return;

          remainingTime -= Time.deltaTime;

          if (remainingTime <= 0)
          {
               remainingTime = 0;
               EndGame();
          }

          UpdateTimerUI();
     }

     public void AddMoney(int value)
     {
          if (gameOver)
               return;

          money += value;

          UpdateMoneyUI();
     }

     void UpdateMoneyUI()
     {
          moneyText.text = "Money: " + money;
     }

     void UpdateTimerUI()
     {
          timerText.text =
              "Time: " + Mathf.CeilToInt(remainingTime);
     }

     void EndGame()
     {
          gameOver = true;

          Time.timeScale = 0f;

          Debug.Log("Game Over! Money: " + money);
     }
}