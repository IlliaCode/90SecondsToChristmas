using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    public float viewRadius = 6.0f;
    public LayerMask wallsLayer;
    public TextMeshProUGUI text;
    public GameObject wall;

    private Rigidbody2D rb;
    private Vector2 movement;
    private int a = 0;
    public GameManager gameManager;
    public Sprite[] sprites;
    private SpriteRenderer sr;
    private AudioSource audioSource;
    public AudioClip collectSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(gameManager.gameOver || gameManager.win) return;
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            sr.sprite = sprites[0];
        } 
        else if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            sr.sprite = sprites[1];
        } 
        else if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            sr.sprite = sprites[2];
        } 
        else if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            sr.sprite = sprites[3];
        }
    }

    void FixedUpdate()
    {
        if(gameManager.gameOver || gameManager.win)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = movement.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "Circle")
        {
            Destroy(collision.gameObject);
            a++;
            text.text = a + "/10";
            if (audioSource != null && collectSound != null) audioSource.PlayOneShot(collectSound);

            if(a >= 10)
            {
                Destroy(wall);
                text.text = "Find the exit!";
            }
        }

        if(collision.gameObject.name == "Winning Area")
        {
            gameManager.Win();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            gameManager.GameOver();
        }
    }
}
