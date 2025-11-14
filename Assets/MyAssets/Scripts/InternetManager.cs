using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternetManager : MonoBehaviour
{
    private void Update()
    {
        CheckInternetConnection();
    }

    private void CheckInternetConnection()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Time.timeScale = 0.0f;
            PopupManager.Instance.Show("internet");
        }
    }

    public void Close()
    {
        Application.Quit();
    }
}
