using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShelfSpawner : MonoBehaviour
{
    public GameObject[] shelfsPrefab;


    public void Spawn(int lvlNo)
    {
        lvlNo--;
        GameObject newObject = Instantiate(shelfsPrefab[lvlNo]);
        newObject.transform.position = new Vector3(newObject.transform.position.x, newObject.transform.position.y - 3f, newObject.transform.position.z);
    }
}
