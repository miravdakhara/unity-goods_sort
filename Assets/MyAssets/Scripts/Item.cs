using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private Vector3 mOffset;
    private float mZCoord;
    public Transform targetPos;
    private Vector3 initialPos;
    private bool isMouseDown;
    public Transform newBoxPos;
    public ShelfBoxPoint shelfBoxPoint;
    public int Id;

    private void Start()
    {
        initialPos = transform.position;
    }

    void OnMouseDown()
    {
        isMouseDown = true;
        mZCoord = Camera.main.WorldToScreenPoint(
        gameObject.transform.position).z;

        // Store offset = gameobject world pos - mouse world pos
        mOffset = gameObject.transform.position - GetMouseAsWorldPoint();
    }

    private Vector3 GetMouseAsWorldPoint()
    {
        // Pixel coordinates of mouse (x,y)
        Vector3 mousePoint = Input.mousePosition;

        // z coordinate of game object on screen
        mousePoint.z = mZCoord;

        // Convert it to world points
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag()
    {
        if (!isMouseDown)
            return;

        transform.position = new Vector3(GetMouseAsWorldPoint().x + mOffset.x, GetMouseAsWorldPoint().y + mOffset.y, -3);
    }

    private void OnMouseUp()
    {
        isMouseDown = false;
        Debug.Log(newBoxPos);
        if (newBoxPos)
        {
            // Clean Old Shelf
            if(shelfBoxPoint)
                shelfBoxPoint.filledItem = null;

            // Assagin New Shelf
            Vector3 vec = newBoxPos.transform.GetChild(0).GetComponentInChildren<Transform>().position;
            transform.position = vec;

            // Set Initial Pos for use later
            initialPos = transform.position;

            // Assagin yourself into Shelf
            newBoxPos.GetComponent<ShelfBoxPoint>().filledItem = this;
            shelfBoxPoint = newBoxPos.GetComponent<ShelfBoxPoint>();

            shelfBoxPoint.transform.parent.GetComponent<ShelfBoxManager>().CheckMatch();

            SoundManager.Instance.Play("btn-click");
        }
        else
        {
            transform.position = initialPos;
        }
    }

    private void OnTriggerStay (Collider other) 
    {
        if (other.CompareTag("ShelfBoxPoint"))
        {
            if (!other.GetComponent<ShelfBoxPoint>().filledItem)
            {            
                newBoxPos = other.transform;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ShelfBoxPoint"))
        {
            newBoxPos = null;
        }
    }
}
