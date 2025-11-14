using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using static UnityEngine.GraphicsBuffer;

public class HomeUIManager : MonoBehaviour
{
    public GameObject gameLogo;
    public GameObject logoStartPos;
    public GameObject levelButton;

    public Text levelText;
    public SpriteRenderer background;

    [Header("<---- Audio ---->")]
    public AudioSource audioSource;
    public AudioClip btnClickAudio;

    ThemsList themsList;

    private void Awake()
    {
        levelText.text = "LEVEL " + PlayerPrefs.GetInt("Level", 1);
    }

    private void OnEnable()
    {
        StartAnimation();
    }

    private void Start()
    {
        setBackground();
    }

    public void ClickOnPlay()
    {
        PlayBtnClickSound();
        SceneManager.LoadScene("GameScene");
    }

    public void setBackground()
    {
        themsList = FindObjectOfType<ThemsList>();
        if (PlayerPrefs.HasKey("CURRUNT_THEME"))
        {
            if (background != null)
                background.sprite = themsList.GetBackgroyndList()[PlayerPrefs.GetInt("CURRUNT_THEME")];
        }
    }

    public void PlayBtnClickSound()
    {
        audioSource.PlayOneShot(btnClickAudio);
    }

    Vector3 zoomInScale = new Vector3(1f, 1f, 1f); // Scale when zooming in
    Vector3 zoomOutScale = new Vector3(0.8f, 0.8f, 0.8f); // Original scal
    float zoomDuration = 1.1f;

    public void StartAnimation()
    {
        Vector3 endPos = gameLogo.transform.position;
        Vector3 startPos = logoStartPos.transform.position;
        gameLogo.transform.position = startPos;
        gameLogo.transform.DOMove(endPos, 0.5f).SetEase(Ease.Linear);

        StartZoomAnimation();
    }

    void StartZoomAnimation()
    {
        // First zoom in, then zoom out, and repeat this animation
        levelButton.transform.DOScale(zoomInScale, zoomDuration)
            .OnComplete(() => {
                levelButton.transform.DOScale(zoomOutScale, zoomDuration)
                    .OnComplete(StartZoomAnimation); // Recursively calls the animation to repeat
            });
    }
}
