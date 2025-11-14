using DG.Tweening;
using System;
using UnityEngine;
using RDG;

public class ShelfBoxManager : MonoBehaviour
{
    public ShelfBoxPoint[] points;
    public float scaleAnimduration;

    public void CheckMatch()
    {
        print("CheckMatch");

        foreach (var point in points)
        {
            if (point.filledItem == null)
                return;
        }

        if (points[0].filledItem.Id == points[1].filledItem.Id)
        {
            if (points[1].filledItem.Id == points[2].filledItem.Id)
            {
                print("Merge");

                Merge();
            }
        }
    }

    private void Merge()
    {
        Vibration.Vibrate(50);
        GetComponent<AudioSource>().Play();

        foreach (var point in points)
        {
            point.filledItem.transform.DOScale(Vector3.zero, scaleAnimduration);
            Destroy(point.filledItem.gameObject, scaleAnimduration);
        }

        FindObjectOfType<GameManager>().IncreaseSlider();
    }
}
