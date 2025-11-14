using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;

#if UNITY_IOS
using Unity.Notifications.iOS;
using Unity.Advertisement.IosSupport;
#endif
#if UNITY_ANDROID
using Unity.Notifications.Android;
using UnityEngine.Android;
#endif

public class SplashHandler : MonoBehaviour
{
    public Image background;
    public GameObject logo;
    public Image slider;
    public Text textPercentage;
    public float fillTime = 3f;
    private float percentage;

    [Header("<---- Internet Panel ---->")]
    public GameObject internetPanel;

    ThemsList themsList;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        themsList = FindObjectOfType<ThemsList>();
        setBackground();
    }

    // Start is called before the first frame update
    void Start()
    {
        slider.fillAmount = 0;

        if (!IsConnectedToInternet())
        {
            internetPanel.SetActive(true);
            Time.timeScale = 0f;
        }

#if UNITY_IOS
        StartCoroutine(RequestIOSAuthorization());
#elif UNITY_ANDROID
        RequestAndroidNotificationPermission();
#endif

        //  ShowConsentDialog();
        AfterAllProcess();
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

/*
    void ShowConsentDialog()
    {
        // Create a UMP Request Parameters object.
        ConsentRequestParameters request = new ConsentRequestParameters();

        // Check if the consent form is required.
        ConsentInformation.Update(request, (FormError error) =>
        {
            if (error != null)
            {
                AfterAllProcess();
                Debug.LogError("Error updating consent information: " + error.Message);
                return;
            }

            // Check if consent form is required
            if (ConsentInformation.ConsentStatus == ConsentStatus.NotRequired)
            {
                // Consent form is not required for this country
                Debug.Log("Consent form is not required in this region.");
                AfterAllProcess();
            }
            else if (ConsentInformation.ConsentStatus == ConsentStatus.Required)
            {
                // Consent is required, show the consent form
                LoadForm();
            }
            else
            {
                // Handle other consent statuses (e.g., Obtained)
                Debug.Log("Consent has already been obtained.");
                AfterAllProcess();
            }
        });
    }

    void LoadForm()
    {
        Time.timeScale = 0;
        // Load and show the consent form.
        ConsentForm.LoadAndShowConsentFormIfRequired((FormError error) =>
        {
            Time.timeScale = 1;
            if (error != null)
            {
                AfterAllProcess();
                Debug.LogError("Error loading or showing consent form: " + error.Message);
                return;
            }

            if (ConsentInformation.CanRequestAds())
            {
                AfterAllProcess();
            }
            else
            {
                AfterAllProcess();
                Debug.Log("User did not consent to personalized ads.");
            }
        });
    }*/

    void AfterAllProcess()
    {

#if UNITY_IOS
        // check with iOS to see if the user has accepted or declined tracking
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            ATTrackingStatusBinding.RequestAuthorizationTracking();
        }
#endif

        Animate();
        StartCoroutine(FillSlider());
    }

    void Animate()
    {
        // Animate the scale from (0, 0) to (1, 1)
        logo.GetComponent<RectTransform>().localScale = Vector3.zero; // Set initial scale to 0
        logo.GetComponent<RectTransform>().DOScale(Vector3.one, 1f)
            .SetEase(Ease.InOutSine);

        // Animate the alpha from 0 to 1
        Color initialColor = logo.GetComponent<Image>().color;
        logo.GetComponent<Image>().color = new Color(initialColor.r, initialColor.g, initialColor.b, 0); // Set initial alpha to 0
        logo.GetComponent<Image>().DOColor(new Color(initialColor.r, initialColor.g, initialColor.b, 1), 1f)
            .SetEase(Ease.InOutSine);
    }

    IEnumerator FillSlider()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fillTime)
        {
            elapsedTime += Time.deltaTime;
            slider.fillAmount = Mathf.Clamp01(elapsedTime / fillTime);
            percentage = slider.fillAmount * 100;
            textPercentage.text = $"{percentage:0}%";
            if (percentage > 20)
            {
                SceneManager.LoadScene("HomeScene");
            }
            yield return null;
        }
        slider.fillAmount = 1;
    }

    private void OnDisable()
    {
        DOTween.KillAll();
    }

#if UNITY_IOS
    // IOS Notification Permission
    private IEnumerator RequestIOSAuthorization()
    {
        var authorizationOption = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound, true);
        while (!authorizationOption.IsFinished)
        {
            yield return null;
        }
    }
#endif

#if UNITY_ANDROID
    // Android Notification Permission
    private void RequestAndroidNotificationPermission()
    {
        // Check for Android 13+ (API level 33) and request POST_NOTIFICATIONS permission if needed
        if (Application.platform == RuntimePlatform.Android && AndroidVersionCheck())
        {
            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
            {
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
            }
        }
    }

    private bool AndroidVersionCheck()
    {
        // Check if the device's Android version is 13 or higher (API level 33)
        return (new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT") >= 33);
    }

#endif

    public bool IsConnectedToInternet()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            return false;
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
        {
            return true;
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
        {
            return true;
        }

        return false;
    }

    public void ClickOnCheckInternet()
    {
        if (IsConnectedToInternet())
        {
            Time.timeScale = 1.0f;
            internetPanel.SetActive(false);
        }
    }
}
