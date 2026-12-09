using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Spawner spawner;
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject gameOver;

    [Header("Mode")]
    public bool trainingMode = true;

    public int score { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) {
            Time.timeScale = (Time.timeScale > 1f) ? 1f : 20f;
        }
    }
    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        if (trainingMode) {
            Play();
        } else {
            Pause();
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;
    }

    public void Play()
    {
        score = 0;
        if (scoreText != null) {
            scoreText.text = score.ToString();
        }

        if (playButton != null) {
            playButton.SetActive(false);
        }
        if (gameOver != null) {
            gameOver.SetActive(false);
        }

        if (Time.timeScale == 0f) {
            Time.timeScale = 1f;
        }
        player.enabled = true;
        player.ResetPlayer();

        Pipes[] pipes = FindObjectsByType<Pipes>(FindObjectsSortMode.None);

        for (int i = 0; i < pipes.Length; i++) {
            pipes[i].gameObject.SetActive(false);
            Destroy(pipes[i].gameObject);
        }

        if (spawner != null) {
            spawner.enabled = false;
            spawner.enabled = true;
        }
    }

    public void GameOver()
    {
        if (playButton != null) {
            playButton.SetActive(true);
        }
        if (gameOver != null) {
            gameOver.SetActive(true);
        }

        Pause();
    }

    public void IncreaseScore()
    {
        score++;
        if (scoreText != null) {
            scoreText.text = score.ToString();
        }
    }

}
