using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Player loses a life when touching enemy
        if (collision.CompareTag("Player"))
        {
            gameManager.LoseLife();

            // Move player back to start
            collision.transform.position = new Vector3(-5, -2, 0);
        }
    }
}