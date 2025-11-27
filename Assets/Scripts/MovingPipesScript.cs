using UnityEngine;

public class MovingPipesScript : MonoBehaviour
{
    public float BaseMovingSpeed = 3f;
    private float leftEdge;
    private float currentSpeed;

    private void Start()
    {
        leftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
        // Get speed from DifficultyManager
        currentSpeed = DifficultyManager.Instance != null ?
            DifficultyManager.Instance.GetCurrentPipeSpeed() : BaseMovingSpeed;
    }

    void Update()
    {
        transform.position += Vector3.left * currentSpeed * Time.deltaTime;

        if (transform.position.x < leftEdge)
        {
            Destroy(gameObject);
        }
    }
}