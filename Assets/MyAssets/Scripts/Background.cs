using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Background : MonoBehaviour
{
    public GameObject background;

    public AudioSource audioSource;

    void Start()
    {
        AdjustBackgroundSize();
        soundSetUp();
    }

    void AdjustBackgroundSize()
    {
        // Get the camera's orthographic size and aspect ratio
        Camera cam = Camera.main;
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float cameraHeight = cam.orthographicSize * 10;

        // Get the size of the background sprite
        SpriteRenderer bgSprite = background.GetComponent<SpriteRenderer>();
        float bgWidth = bgSprite.sprite.bounds.size.x;
        float bgHeight = bgSprite.sprite.bounds.size.y;

        // Calculate the target scale based on the camera's orthographic size
        float targetWidth = cameraHeight * screenAspect;
        float targetHeight = cameraHeight;

        // Calculate the scale factor to maintain aspect ratio
        float scaleFactor = Mathf.Max(targetWidth / bgWidth, targetHeight / bgHeight);

        // Set the background scale
        background.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);
    }

    public void ResetBackground()
    {
        // Get the camera's orthographic size and aspect ratio
        Camera cam = Camera.main;
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float cameraHeight = cam.orthographicSize * 10;

        // Get the size of the background sprite
        SpriteRenderer bgSprite = background.GetComponent<SpriteRenderer>();
        float bgWidth = bgSprite.sprite.bounds.size.x;
        float bgHeight = bgSprite.sprite.bounds.size.y;

        // Calculate the target scale based on the camera's orthographic size
        float targetWidth = cameraHeight * screenAspect;
        float targetHeight = cameraHeight;

        // Calculate the scale factor to maintain aspect ratio
        float scaleFactor = Mathf.Max(targetWidth / bgWidth, targetHeight / bgHeight);

        // Set the background scale
        background.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);
    }

    public void soundSetUp()
    {
        if (!PlayerPrefs.HasKey("Sound"))
        {
            audioSource.mute = false;
        }
        else
        {
            audioSource.mute = true;
        }
    }
}
