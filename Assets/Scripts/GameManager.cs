using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float timeLeft = 90f;
    public TextMeshProUGUI timerText;
    public bool gameOver = false;
    public bool win = false;
    public GameObject timesUpPanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    private AudioSource audioSource;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioSource cameraAudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(gameOver || win ) return;
        timeLeft -= Time.deltaTime;
        int minutes = Mathf.CeilToInt(timeLeft) / 60;
        int seconds = Mathf.CeilToInt(timeLeft) % 60;
        if(seconds >= 10)timerText.text = minutes + ":" + seconds;
        else timerText.text = minutes + ":0" + seconds;
        if(timeLeft <= 0) TimesUp();
    }
    public void GameOver()
    {
        if(win) return;
        gameOverPanel.SetActive(true);
        if (audioSource != null && loseSound != null) audioSource.PlayOneShot(loseSound);
        if (cameraAudio != null) cameraAudio.Pause();
        gameOver = true;
    }
    public void TimesUp()
    {
        if(win) return;
        timeLeft = 0;
        timerText.text = "0:00";
        if (audioSource != null && loseSound != null) audioSource.PlayOneShot(loseSound);
        if (cameraAudio != null) cameraAudio.Pause();
        timesUpPanel.SetActive(true);
        gameOver = true;
    }
    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Win()
    {
        if(gameOver) return;
        win = true;
        if (audioSource != null && winSound != null) audioSource.PlayOneShot(winSound);
        if (cameraAudio != null) cameraAudio.Pause();
        winPanel.SetActive(true);
    }

    public void EnemySleep(GameObject enemy)
    {
        StartCoroutine(EnemySleepCourotine(enemy));
    }

    IEnumerator EnemySleepCourotine(GameObject enemy)
    {
        enemy.SetActive(false);
        yield return new WaitForSeconds(5);
        enemy.SetActive(true);
    }
}
