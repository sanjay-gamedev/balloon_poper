using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class BalloonControl : MonoBehaviour
{
    public float UpSpeed;
    int score = 0;
    AudioSource audioSource;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalText;
    public GameObject gameOverPanel;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y > 6.5f)
        {
            finalText.text = "Your Score : " + score.ToString();
            scoreText.gameObject.SetActive(false);
            gameOverPanel.SetActive(true);

        }

    }

    void FixedUpdate()
    {
        transform.Translate(0, UpSpeed * Time.fixedDeltaTime, 0);
    }

    void OnMouseDown()
    {
        score++;
        scoreText.text = score.ToString();
        audioSource.Play();
        ResetPosition();
    }

    void ResetPosition()
    {
        float RandomX = Random.Range(-2.5f, 2.5f);
        transform.position = new Vector2(RandomX, -6.5f);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
