using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip gameOverSound;
    private void PlayEffect(AudioClip clip)
    {
        if (effectsSource != null && clip != null)
        {
            effectsSource.PlayOneShot(clip);
        }
    }
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip raceMusic;

    private void PlayMusic(AudioClip track)
    {
        if (musicSource == null || track == null)
        {
            return;
        }

        musicSource.clip = track;
        musicSource.Play();
    }
    private Vector2 targetPos;
    private static bool skipMenuOnReload;

    public float Yincrement;
    public float speed;
    public float maxHeight;
    public float minHeight;

    public int health = 5;

    [Header("UI")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private TMP_Text coinCounter;
    [SerializeField] private TMP_Text raceResult;
    [SerializeField] private float horizontalSpeed = 5f;
    [SerializeField] private float leftBoundary = -5f;
    [SerializeField] private float rightBoundary = 5f;
    private int coins;
    private float raceStartedAt;

    private void Start()
    {
        targetPos = transform.position;
        UpdateHealthUI();
        UpdateCoinCounter();
        gameOverPanel.SetActive(false);

        bool startImmediately = skipMenuOnReload;
        skipMenuOnReload = false;

        if (startImmediately)
        {
            StartRace();
        }
        else
        {
            mainMenuPanel.SetActive(true);
            Time.timeScale = 0f;
            PlayMusic(menuMusic);
        }
    }

    private void Update()
    {
        if (health <= 0 || Time.timeScale == 0f)
        {
            return;
        }

        Vector3 position = transform.position;

        float horizontalDirection = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            horizontalDirection -= 1f;
        }

        if (Input.GetKey(KeyCode.D))
        {
            horizontalDirection += 1f;
        }

        position.x = Mathf.Clamp(
            position.x + horizontalDirection * horizontalSpeed * Time.deltaTime,
            leftBoundary,
            rightBoundary);

        position.y = Mathf.MoveTowards(
            position.y, targetPos.y, speed * Time.deltaTime);
        position.y = Mathf.Clamp(position.y, minHeight, maxHeight);

        transform.position = position;

        if (Input.GetKeyDown(KeyCode.W) && targetPos.y < maxHeight)
        {
            targetPos.y += Yincrement;
        }
        else if (Input.GetKeyDown(KeyCode.S) && targetPos.y > minHeight)
        {
            targetPos.y -= Yincrement;
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || health <= 0 || Time.timeScale == 0f)
        {
            return;
        }

        health = Mathf.Max(0, health - damage);
        PlayEffect(hitSound);
        UpdateHealthUI();

        if (health == 0)
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }

            ShowRaceResult();
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
            PlayEffect(gameOverSound);
        }
    }

    public void SetHorizontalSpeed(float value)
    {
        horizontalSpeed = value;
    }

    public bool TryCollectCoin()
    {
        if (health <= 0 || Time.timeScale == 0f)
        {
            return false;
        }

        coins++;
        PlayEffect(coinSound);
        UpdateCoinCounter();
        return true;
    }

    public void StartRace()
    {
        raceStartedAt = Time.time;
        mainMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        PlayMusic(raceMusic);
    }

    public void RestartRace()
    {
        skipMenuOnReload = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateCoinCounter()
    {
        if (coinCounter != null)
        {
            coinCounter.text = $"money: {coins}";
        }
    }

    private void ShowRaceResult()
    {
        if (raceResult == null)
        {
            return;
        }

        int totalSeconds = Mathf.FloorToInt(Time.time - raceStartedAt);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        raceResult.text = $"MONEY: {coins}\nTIME: {minutes:00}:{seconds:00}";
    }

    private void UpdateHealthUI()
    {
        if (hearts == null || hearts.Length == 0)
        {
            Debug.LogWarning("В компоненте Player не заполнен список Hearts.", this);
            return;
        }

        for (int i = 0; i < hearts.Length; i++)
        {
            Image heart = hearts[i];

            if (heart == null)
            {
                Debug.LogWarning($"В списке Hearts не назначен Element {i}.", this);
                continue;
            }

            heart.sprite = i < health ? fullHeart : emptyHeart;
        }
    }
}