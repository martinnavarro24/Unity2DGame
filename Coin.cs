using UnityEngine;

public class Coin : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If player touches coin, increase score
        if (collision.CompareTag("Player"))
        {
            gameManager.AddScore();
            Destroy(gameObject);
        }
    }
}