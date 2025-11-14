using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThemsList : MonoBehaviour
{
    public List<Sprite> backgroundList;
    public static List<Sprite> backgroundListCopy;

    ThemsList Instance;

    void Awake()
    {
        if (FindObjectsOfType<ThemsList>().Length > 1) {
            return;
        }
        if (Instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        backgroundListCopy = backgroundList;
    }

    public List<Sprite> GetBackgroyndList()
    {
        return backgroundListCopy;
    }
}
