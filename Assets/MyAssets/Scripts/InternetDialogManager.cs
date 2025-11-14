using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternetDialogManager : Popup
{ 
    public void CheckInternetAgain()
    {
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            Time.timeScale = 1.0f;
            Hide(true);
        }
    }
}
