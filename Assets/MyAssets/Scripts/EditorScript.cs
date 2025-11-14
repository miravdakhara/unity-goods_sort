#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;

public class EditorScript : MonoBehaviour
{
    public GameObject prefabToInstantiate;
    public Material material;
    public Mesh mesh;
    public Transform copyTransform;

    //private void OnEnable()
    //{
    //    //prefabToInstantiate = EditorGUILayout.ObjectField("Prefab", prefabToInstantiate, typeof(GameObject), false) as GameObject;
    //    //material = EditorGUILayout.ObjectField("Material", material, typeof(Material), false) as Material;
    //    //mesh = EditorGUILayout.ObjectField("Mesh", mesh, typeof(Mesh), false) as Mesh;
    //    //copyTransform = EditorGUILayout.ObjectField("Transform", copyTransform, typeof(Transform), false) as Transform;

       
    //        InstantiatePrefabsInScene(prefabToInstantiate);

    //        EditorSceneManager.SaveOpenScenes();
    //        Debug.Log("Prefabs instantiated.");
     

    //}

    public List<Transform> allShelfPrefabs = new List<Transform>();
    public List<Item> allItemsPrefabs = new List<Item>();
 

    public void InstantiatePrefabsInScene()
    {
        List<GameObject> gameobjectsForDelete = new List<GameObject>();

        foreach (Transform shelf in allShelfPrefabs)
        {
            shelf.GetChild(0).localPosition = Vector3.zero;
            foreach (Transform child in shelf.GetChild(0).transform)
            {
                Debug.Log(child.gameObject.name);

                if (child.gameObject.name[16] == 'c')
                {
                    Debug.Log(child.gameObject.name);
                    gameobjectsForDelete.Add(child.gameObject);
                }
                else
                {
                    if (child.GetComponent<MeshRenderer>())
                    {
                        DestroyImmediate(child.GetComponent<MeshRenderer>());
                        DestroyImmediate(child.GetComponent<MeshFilter>());
                    }

                    if (!child.GetChild(0).gameObject.GetComponent<MeshRenderer>())
                    {
                        child.GetChild(0).gameObject.AddComponent<MeshRenderer>().material = material;
                        child.GetChild(0).gameObject.AddComponent<MeshFilter>().mesh = mesh;
                    }

                    child.GetChild(0).position = copyTransform.position;

                    Vector3 vec = child.GetChild(0).position;
                    vec.y = 1.37f;
                    child.GetChild(0).localPosition = vec;

                    child.GetChild(0).localScale = copyTransform.localScale;
                    child.GetChild(0).eulerAngles = copyTransform.eulerAngles;

                    GameObject instantiatedPrefab = PrefabUtility.InstantiatePrefab(prefabToInstantiate) as GameObject;
                    instantiatedPrefab.transform.parent = child;
                    instantiatedPrefab.transform.localPosition = Vector3.zero;

                    //CheckBoxCount(instantiatedPrefab);

                    EditorUtility.SetDirty(instantiatedPrefab);
                }
            }

            foreach (GameObject obj in gameobjectsForDelete)
            {
                DestroyImmediate(obj);
            }

            MakePrefab(shelf.gameObject);
        }    
    }

    private void CheckBoxCount(GameObject prefab)
    {
        string name = prefab.transform.parent.gameObject.name;
        Debug.Log(name[16]);

        if (name[16] == 'c')
        {

                DestroyImmediate(prefab.transform.GetChild(0).gameObject);
                DestroyImmediate(prefab.transform.GetChild(0).gameObject);
        }
    }

    private void MakePrefab(GameObject selectedObject)
    {
        if (selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject))
        {
            // Get the prefab root
            GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(selectedObject);

            // Define the save path for the prefab
            string prefabPath = "Assets/LevelPrefabs/" + prefabRoot.name + ".prefab";

            // Save the prefab as a new prefab asset
            GameObject prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(prefabRoot, prefabPath, InteractionMode.AutomatedAction);
            Debug.Log("Prefab saved at: " + prefabPath);

            // Select the newly created prefab in the Project window
            Selection.activeObject = prefab;

            // Destroy the instance in the scene
            DestroyImmediate(prefabRoot);
        }
        else
        {
            Debug.LogWarning("Please select a valid prefab instance.");
        }
    }

    private int idVal = 1;

    public void ModifyIntVariableInPrefabs()
    {
        idVal = 1;

        foreach (Item item in allItemsPrefabs)
        {
            //Item prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            ModifyIntVariableInPrefab(item);
        }
    }

    void ModifyIntVariableInPrefab(Item prefab)
    {
        Item script = prefab.GetComponent<Item>(); // Replace YourScript with the name of your script
        if (script != null)
        {
            script.Id = idVal; // Modify the integer variable in the attached script
            EditorUtility.SetDirty(prefab);
            idVal++;

        }
    }

}

[CustomEditor(typeof(EditorScript))]
public class EditorScriptInspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Instantiate Prefabs"))
        {
            EditorScript editorScript = (EditorScript)target;
            editorScript.ModifyIntVariableInPrefabs();
        }
    }
}
#endif