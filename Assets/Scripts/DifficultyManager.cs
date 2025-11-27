using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    [Header("Speed Settings")]
    [Tooltip("Starting pipe speed")]
    public float StartSpeed = 3f;

    [Tooltip("Maximum pipe speed")]
    public float MaxSpeed = 7f;

    [Tooltip("Speed increase per score point")]
    public float SpeedIncreasePerPoint = 0.05f;

    [Header("Alternative: Time-Based Difficulty")]
    [Tooltip("Enable time-based difficulty instead of score-based")]
    public bool UseTimeBased = false;

    [Tooltip("Speed increase per second (if time-based)")]
    public float SpeedIncreasePerSecond = 0.02f;

    private float currentSpeed;
    private float gameTime;
    private int currentScore;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        currentSpeed = StartSpeed;
        gameTime = 0f;
        currentScore = 0;
    }

    private void Update()
    {
        if (UseTimeBased)
        {
            gameTime += Time.deltaTime;
            CalculateSpeedByTime();
        }
    }

    public float GetCurrentPipeSpeed()
    {
        return currentSpeed;
    }

    // Call this from your scoring system
    public void OnScoreIncrease(int newScore)
    {
        if (!UseTimeBased)
        {
            currentScore = newScore;
            CalculateSpeedByScore();
        }
    }

    private void CalculateSpeedByScore()
    {
        currentSpeed = StartSpeed + (currentScore * SpeedIncreasePerPoint);
        currentSpeed = Mathf.Min(currentSpeed, MaxSpeed);
    }

    private void CalculateSpeedByTime()
    {
        currentSpeed = StartSpeed + (gameTime * SpeedIncreasePerSecond);
        currentSpeed = Mathf.Min(currentSpeed, MaxSpeed);
    }

    // Call this when game restarts
    public void ResetDifficulty()
    {
        currentSpeed = StartSpeed;
        gameTime = 0f;
        currentScore = 0;
    }

    // Optional: Get difficulty percentage for UI
    public float GetDifficultyPercent()
    {
        return ((currentSpeed - StartSpeed) / (MaxSpeed - StartSpeed)) * 100f;
    }
}