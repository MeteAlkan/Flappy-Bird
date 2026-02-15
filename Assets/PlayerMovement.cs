using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public Text scoreText;
    [SerializeField] float jumpForce = 1f; 
    Rigidbody2D rb;
    int point = 0;
    public bool gameEnded = false;
    void Start()
    {
        GameObject playerObj = gameObject;
        rb = playerObj.GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
       
        if (gameEnded && Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }

        rb.velocity = new Vector2(0f, rb.velocity.y);
        if (Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0))
        {
            // Reset vertical velocity before applying jump
            rb.velocity = new Vector2(rb.velocity.x, 0f);

            // Apply upward force
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        if ((transform.position.y > 6f || transform.position.y < -6f) && !gameEnded)
            EndGame();
    }

    void EndGame()
    {
        gameEnded = true;
        Time.timeScale = 0f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            EndGame();
        }
        if (collision.CompareTag("PointPlace"))
        {
            point++;
            scoreText.text = point + "";
            Destroy(collision.gameObject);
        }
    }
}
