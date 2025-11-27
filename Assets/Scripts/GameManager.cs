using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    private int Score = 0;

    public Player_movement PLayer;
    public TextMeshProUGUI ScoreText;
    public GameObject GameOverScreen;
    public GameObject PlayButton;

    private void Awake()
    {
        Application.targetFrameRate = 60;

        pause();
    }
    public void Play()
    {
        Score = 0;
        ScoreText.text =Score.ToString();
        Time.timeScale = 1;
        PLayer.enabled = true;
        PLayer.transform.position=new Vector3(0,0,0);
        GameOverScreen.SetActive(false);
        PlayButton.SetActive(false);
        MovingPipesScript[] pipes = FindObjectsOfType<MovingPipesScript>();

        for(int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }
    }
    public void pause()
    {
        Time.timeScale = 0;
        PLayer.enabled = false;
        
    }
    public void GameOver()
    {
        GameOverScreen.SetActive(true);
        pause();
        //Time.timeScale = 0;
        //PLayer.enabled = false;
        PlayButton.SetActive(true);
        DifficultyManager.Instance.ResetDifficulty();
    }
    public void IncreaseScore()
    {
        Score++;
      ScoreText.text=Score.ToString();
        DifficultyManager.Instance.OnScoreIncrease(Score);
    }
    public void Quit()
    {
        Application.Quit();
    }
}
