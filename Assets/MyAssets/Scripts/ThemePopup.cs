using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class ThemePopup : Popup
{
    public GameObject itemPrefeb;
    public GameObject parentObject;
    private List<GameObject> allPrefeb = new List<GameObject>();

    public GameObject CloseButton;

    GameManager gameManager;
    ThemsList themeList;
    Background background;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        themeList = FindObjectOfType<ThemsList>();
        background = FindObjectOfType<Background>();
    }

    public override void OnShowing(object[] inData)
    {
        base.OnShowing(inData);
        DisableChildInteractions();
        GameManager.setRetryBool(true);
        foreach (GameObject item in allPrefeb)
        {
            Destroy(item);
        }

        allPrefeb = new List<GameObject>();

        for (int i = 0; i < themeList.GetBackgroyndList().Count; i++)
        {
            GameObject mObj = Instantiate(itemPrefeb);
            mObj.GetComponent<Image>().sprite = themeList.GetBackgroyndList()[i];
            mObj.transform.SetParent(parentObject.transform);
            mObj.transform.localScale = Vector3.one;
            int index = i;
            mObj.GetComponent<Button>().onClick.AddListener(() => { ClickOnItem(index); });
            allPrefeb.Add(mObj);
        }
        StartCoroutine(StartAnimation());
    }

     IEnumerator StartAnimation()
    {
        CloseButton.transform.localScale = Vector3.zero;
        yield return new WaitForSeconds(0.3f);
        SoundManager.Instance.Play("close_btn");
        CloseButton.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
    }

    public override void OnHiding()
    {
        base.OnHiding();
        EnableChildInteractions();
        GameManager.setRetryBool(false);
    }

    public void ClickOnItem(int index)
    {
        PlayerPrefs.SetInt("CURRUNT_THEME", index);
        setBackground();
        background.ResetBackground();
        Hide(true);
    }

    void setBackground()
    {
        gameManager.setBackground();
    }

    public void CLickOnClose()
    {
        gameObject.SetActive(false);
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
