using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinHandler : Popup
{
    public Text nextLevelText;
    public List<GameObject> gameOverStars = null;
    public GameObject gameOverEffect;
    private GameObject gameOverEffectObject;

    public void ClickOnNext(GameObject AdsLoadingPanel)
    {

        GameManager.Instance.Next();

    }

    private void OnDisable()
    {
        DestroyGameOverEffect();
    }

    public override void OnShowing(object[] inData)
    {
        base.OnShowing(inData);
        StartCoroutine(AnimatePopups());
        nextLevelText.text = "Play Level " + (GameManager.levelNo + 1);
        gameOverEffectObject = Instantiate(gameOverEffect);
    }

    private IEnumerator AnimatePopups()
    {   
        foreach (GameObject go in gameOverStars)
        {
            go.transform.localScale = Vector3.zero;
        }
        yield return new WaitForSeconds(0.3f);
        foreach (GameObject go in gameOverStars)
        {
            go.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
            SoundManager.Instance.Play("star");
            yield return new WaitForSeconds(0.25f);
        }
        SoundManager.Instance.Play("level_complete");
    }

    public void DestroyGameOverEffect()
    {
        if (gameOverEffectObject != null)
        {
            Destroy(gameOverEffectObject);
        }
    }

}
