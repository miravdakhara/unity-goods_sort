using System.Collections.Generic;
using UnityEngine;

public class ItemsManager : MonoBehaviour
{
    public List<Item> items;
    private int nextItemCount = 0;
    private int i = 0;
    private List<ShelfBoxPoint> shelfPoints = new List<ShelfBoxPoint>();

    private void Start()
    {
        ShuffleList(items);

        List<ShelfBoxManager> shelfBoxManagers = new List<ShelfBoxManager>();
        shelfBoxManagers.AddRange(FindObjectsOfType<ShelfBoxManager>());

        ShelfBoxManager emptyShelfBoxManager = shelfBoxManagers[0];

        shelfBoxManagers.RemoveAt(0);


        foreach (var shelfBoxManager in shelfBoxManagers)
        {
            shelfPoints.AddRange(shelfBoxManager.GetComponentsInChildren<ShelfBoxPoint>());
        }

        ShuffleList(shelfPoints);
        CheckParents();

        foreach (ShelfBoxPoint point in shelfPoints)
        {
            if (nextItemCount < 3)
            {
                Vector3 pos = point.transform.GetChild(0).GetComponentInChildren<Transform>().position;     
                GameObject spawnedItem = Instantiate(items[i].gameObject, pos, Quaternion.Euler(0, 180, 0));
                point.filledItem = spawnedItem.GetComponent<Item>();
                spawnedItem.GetComponent<Item>().shelfBoxPoint = point;

                nextItemCount++;

                if (nextItemCount == 3)
                {
                    nextItemCount = 0;
                    i++;
                }
            }
        }
      
       
        List<Item> itemsInScene = new List<Item>();
        itemsInScene.AddRange(FindObjectsOfType<Item>());

        Item item1 = itemsInScene[Random.Range(0, itemsInScene.Count)];
        Item item2;

        do
        {
            item2 = itemsInScene[Random.Range(0, itemsInScene.Count)];
        } while (item1 == item2); // Ensure the two items are different


        // null parents child
        item1.shelfBoxPoint.filledItem = null;
        item2.shelfBoxPoint.filledItem = null;

        // change parent
        item1.shelfBoxPoint = emptyShelfBoxManager.points[0];
        item2.shelfBoxPoint = emptyShelfBoxManager.points[1];

        // set parents child
        emptyShelfBoxManager.points[0].filledItem = item1;
        emptyShelfBoxManager.points[1].filledItem = item2;

        //Set New Position
        item1.transform.position = emptyShelfBoxManager.points[0].transform.GetChild(0).GetComponentInChildren<Transform>().position;
        item2.transform.position = emptyShelfBoxManager.points[1].transform.GetChild(0).GetComponentInChildren<Transform>().position;
    }

    //void ShuffleList()
    //{
    //    // Fisher-Yates shuffle algorithm
    //    for (int i = 0; i < shelfPoints.Count; i++)
    //    {
    //        int randomIndex = Random.Range(i, shelfPoints.Count);
    //        ShelfBoxPoint temp = shelfPoints[randomIndex];
    //        shelfPoints[randomIndex] = shelfPoints[i];
    //        shelfPoints[i] = temp;
    //    }
    //}


    // Function to shuffle a generic list
    void ShuffleList<T>(List<T> list)
    {
        // Fisher-Yates shuffle algorithm
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            T temp = list[randomIndex];
            list[randomIndex] = list[i];
            list[i] = temp;
        }
    }

    void CheckParents()
    {
        // Loop through each group of three game objects
        for (int i = 0; i < shelfPoints.Count; i += 3)
        {
            Transform parent1 = shelfPoints[i].transform.parent;
            Transform parent2 = (i + 1 < shelfPoints.Count) ? shelfPoints[i + 1].transform.parent : null;
            Transform parent3 = (i + 2 < shelfPoints.Count) ? shelfPoints[i + 2].transform.parent : null;

            // Check if any of the parents are the same within the group
            if (parent1 == parent2 || parent1 == parent3 || parent2 == parent3)
            {
                Debug.Log("Same parents detected. Reshuffling...");
                ShuffleList(shelfPoints);
                CheckParents();
                return; // Exit the function to prevent further execution
            }
        }

        Debug.Log("No same parents detected.");
    }
}