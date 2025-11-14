using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class GameManager : SingletonComponent<GameManager>
{
    public Text levelText;
    public Slider slider;
    private bool isWin = false;
    public static bool isRetry = false;
    private static bool isSettingOpen = false;
    public float increaseSpeed = 1.0f; // Adjust this to control the speed of increase

    private float targetValue = 0;
    private float elapsedTime = 0.0f;
    private bool startUpdateSlider;

    public Text timerText;
    public static float countdownTime = 60; // Countdown time in seconds
    private static float currentTime;

    public static int levelNo;
    private static bool timeFinished = false;

    ThemsList themsList;
    public SpriteRenderer background;

    void Awake()
    {
        isRetry = false;
        isSettingOpen = false;
        isWin = false;
        timeFinished = false;

        themsList = FindObjectOfType<ThemsList>();

        levelNo = PlayerPrefs.GetInt("Level", 1);

        levelText.text = "Level " + levelNo.ToString();

        SetCountdownTime(levelNo);

        // Initialize the current time
        currentTime = countdownTime;

        FindObjectOfType<ShelfSpawner>().Spawn(levelNo);
        slider.maxValue = FindObjectsOfType<ShelfBoxManager>().Length - 1;
    }

    private void OnEnable()
    {
        setBackground();
    }

    public void setBackground()
    {
        if (PlayerPrefs.HasKey("CURRUNT_THEME"))
        {
            if (background != null)
                background.sprite = themsList.GetBackgroyndList()[PlayerPrefs.GetInt("CURRUNT_THEME")];
        }
    }


    private void SetCountdownTime(int lvlNo)
    {
        countdownTime = 60;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Time.timeScale = 1;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            PlayerPrefs.DeleteAll();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerPrefs.SetInt("Level", levelNo + 1);

            print("Reload");
            SceneManager.LoadScene("GameScene");
        }

        if (!isWin && !isRetry && !isSettingOpen)
            CountdownTimer();
    }

    private void CountdownTimer()
    {
        if (startUpdateSlider)
            UpdateSlider();

        // Update the current time
        currentTime -= Time.deltaTime;

        // Ensure the timer doesn't go below 0
        if (!timeFinished && currentTime < 0)
        {
            timeFinished = true;
            currentTime = 0;
            // Optionally, trigger some event when the timer reaches 0
            TimerEnded();
        }

        // Update the timer display
        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {

        if (timeFinished)
        {
            timerText.text = string.Format("{0:00}:{1:00}", 0, 0);
            return;
        }

        // Format the time into minutes and seconds
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        // Update the timer text
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void TimerEnded()
    {
        Debug.Log("Timer Ended!");

        if (slider.value != slider.maxValue)
        {
            Retry();
        }
    }

    public void Retry()
    {
        if (isWin)
            return;

        StopAllItems();

        isRetry = true;
        Invoke("InvokeRetryGame", 1);
    }

    private void StopAllItems()
    {
        foreach(Item item in FindObjectsOfType<Item>())
        {
            Destroy(item);
        }
    }

    private void InvokeRetryGame()
    {     
        print("Failed");
        PopupManager.Instance.Show("retry");
    }

    public void Reload(GameObject AdsLoadingPanel)
    {
        SceneManager.LoadScene("GameScene");

    }

    public void StartGame()
    {
        SoundManager.Instance.Play("btn-click");
    }

    public void Win()
    {
        if (isRetry)
            return;

        StopAllItems();

        isWin = true;
        Invoke("InvokeWinGame", .7f);
    }

    private void InvokeWinGame()
    {
        SoundManager.Instance.Play("win");

        if (levelNo < 500)
        {
            PopupManager.Instance.Show("win");
        }
        else
        {
            PopupManager.Instance.Show("comming_soon");
        }
    
    }

    public void Next()
    {
        SoundManager.Instance.Play("btn-click");

        PlayerPrefs.SetInt("Level", levelNo + 1);
        SceneManager.LoadScene("GameScene");
    }

    public static void Home()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("HomeScene");
    }

    public void IncreaseSlider()
    {
        targetValue++;
        startUpdateSlider = true;
    }

    private void UpdateSlider()
    {
        // Increment elapsed time
        elapsedTime += Time.deltaTime;

        // Calculate the new value of the slider using Mathf.Lerp
        float newValue = Mathf.Lerp(slider.value, targetValue, elapsedTime * increaseSpeed);

        // Update the slider's value
        slider.value = newValue;

        // If the target value is reached, reset the elapsed time
        if (newValue >= targetValue)
        {
            elapsedTime = 0.0f;
            startUpdateSlider = false;

            if (slider.value == slider.maxValue)
            {
                Win();
            }
        }
    }

    public static void setRetryBool(bool value)
    {
        isSettingOpen = value;
    }

    public static void AddSec()
    {
        isRetry = false;
        currentTime = 20;
        timeFinished = false;
    }
}
