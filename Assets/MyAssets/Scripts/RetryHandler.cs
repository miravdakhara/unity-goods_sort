using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryHandler : Popup
{
    private int currentBounceSec = 0;
    public GameObject ButtonSec;

    public override void OnShowing(object[] inData)
    {
        base.OnShowing(inData);
        SoundManager.Instance.Play("retry");

        if (currentBounceSec > 1)
        {
            ButtonSec.SetActive(false);
        }
        else
        {
            ButtonSec.SetActive(true);
        }
    }

    public void ClickOnRetry(GameObject AdsLoadingPanel)
    {
        if (!ButtonSec.activeSelf)
        {
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    public void ClickOnAddSec(GameObject AdsLoadingPanel)
    {
        currentBounceSec++;
        GameManager.AddSec();
        Hide(true);
    }
}
