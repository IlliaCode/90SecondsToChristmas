using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMagic : MonoBehaviour
{
    public LayerMask wallsMask;
    private bool canShoot = true;
    public GameManager gameManager;
    public MagicCursor cursor;
    private AudioSource audioSource;
    public AudioClip shootSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if(!canShoot || gameManager.gameOver || gameManager.win) return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D collider = Physics2D.OverlapPoint(pos);

        if (collider == null || !collider.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(Cooldown());
            if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);
            return;
        }

        Vector2 dir = pos - new Vector2(transform.position.x, transform.position.y);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir.normalized, dir.magnitude, wallsMask);

        if(hit.collider)
        {
            StartCoroutine(Cooldown());
            if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);
            return;
        }

        EnemyScript enemy = collider.GetComponent<EnemyScript>();
        enemy.Sleep();
        StartCoroutine(Cooldown());
        if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);
    }

    IEnumerator Cooldown()
    {
        canShoot = false;
        float elapsedTime = 0;
        Image image = cursor.transform.Find("CooldownFill").GetComponent<Image>();
        image.fillAmount = 0;
        while(elapsedTime < 10f)
        {
            elapsedTime += Time.deltaTime;
            image.fillAmount = elapsedTime / 10f;
            yield return null;
        }
        canShoot = true;
    }
}
