using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Player_movement : MonoBehaviour
{
   [SerializeField]private GameManager gameManager;
    private Vector3 dirciction;
    [SerializeField]private float Jump_strength = 5f;
    private float Gravity = -9.8f;
   
    private void Update()
    {
        BirdFlying();
    }
    public void BirdFlying()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            dirciction = Vector3.up * Jump_strength;
        }
        dirciction.y += Gravity * Time.deltaTime;
        transform.position += dirciction * Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("obsticals"))
        {
            gameManager.GameOver();
        }
        else if (collision.gameObject.CompareTag("score"))
        {
            gameManager.IncreaseScore();
           
        }
    }
}
