using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SettingPopup : Popup
{
    bool soundToggle = true;
    public Sprite audioOn, audioOff;
    public Image audioBtnImage;
    public List<GameObject> animationList;
    public GameObject CloseButton;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
    }

    public override void OnShowing(object[] inData)
    {
        base.OnShowing(inData);
        DisableChildInteractions();
        GameManager.setRetryBool(true);

        StartAnimation();
    }

    public void StartAnimation()
    {
        StartCoroutine(AnimatePopups());
    }

    private IEnumerator AnimatePopups()
    {
        foreach (GameObject go in animationList)
        {
            go.transform.localScale = Vector3.zero;
        }
        CloseButton.transform.localScale = Vector3.zero;
        yield return new WaitForSeconds(0.2f);
        foreach (GameObject go in animationList)
        {
            go.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
            SoundManager.Instance.Play("shuffle");
            yield return new WaitForSeconds(0.25f);
        }
        SoundManager.Instance.Play("close_btn");
        CloseButton.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
    }

    public override void OnHiding()
    {
        base.OnHiding();
        EnableChildInteractions();
        GameManager.setRetryBool(false);
    }

    public void ClickOnQuitGame()
    {
        Hide(true);
        SceneManager.LoadScene("HomeScene");
    }

    public void SoundToggle()
    {
        soundToggle = !soundToggle;
        if (soundToggle)
        {
            audioBtnImage.sprite = audioOn;
            audioManager.bgAudioSource.mute = false;
            PlayerPrefs.DeleteKey("Sound");
        }
        else
        {
            audioBtnImage.sprite = audioOff;
            audioManager.bgAudioSource.mute = true;

            PlayerPrefs.SetString("Sound", "");
        }
        if (FindObjectOfType<Background>() != null)
        {
            FindObjectOfType<Background>().soundSetUp();
        }
    }

    public void ClickOnPrivacyPolicy()
    {
       // AdsConstant.OpenPrivacyPolicy();
    }

    public void DisableChildInteractions()
    {
        Collider2D[] all2DColliders = FindObjectsOfType<Collider2D>();
        foreach (Collider2D collider in all2DColliders)
        {
            collider.enabled = false;
        }

        Collider[] all3DColliders = FindObjectsOfType<Collider>();
        foreach (Collider collider in all3DColliders)
        {
            collider.enabled = false;
        }
    }

    // Enable interactions (colliders) of all child objects recursively
    public void EnableChildInteractions()
    {
        Collider2D[] all2DColliders = FindObjectsOfType<Collider2D>();
        foreach (Collider2D collider in all2DColliders)
        {
            collider.enabled = true;
        }

        Collider[] all3DColliders = FindObjectsOfType<Collider>();
        foreach (Collider collider in all3DColliders)
        {
            collider.enabled = true;
        }
    }


}
