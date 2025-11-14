using System.Collections;
using System.Collections.Generic;
using UnityEngine;

	public class SaveManager : SingletonComponent<SaveManager>
	{
		#region Member Variables

		private List<ISaveable>	saveables;
		private JSONNode		loadedSave;

		#endregion

		#region Properties

		/// <summary>
		/// Path to the save file on the device
		/// </summary>
		public string SaveFilePath { get { return Application.persistentDataPath + "/save.json"; } }

		/// <summary>
		/// List of registered saveables
		/// </summary>
		private List<ISaveable> Saveables
		{
			get
			{
				if (saveables == null)
				{
					saveables = new List<ISaveable>();
				}

				return saveables;
			}
		}

		#endregion

		#if UNITY_EDITOR

		[UnityEditor.MenuItem("Tools/My Games/Delete Save Data")]
		public static void DeleteSaveData()
		{
			if (!System.IO.File.Exists(SaveManager.Instance.SaveFilePath))
			{
				UnityEditor.EditorUtility.DisplayDialog("Delete Save File", "There is no save file.", "Ok");

				return;
			}

			bool delete = UnityEditor.EditorUtility.DisplayDialog("Delete Save File", "Delete the save file located at " + SaveManager.Instance.SaveFilePath, "Yes", "No");

			if (delete)
			{
				System.IO.File.Delete(SaveManager.Instance.SaveFilePath);

				UnityEditor.EditorUtility.DisplayDialog("Delete Save File", "Save file has been deleted.", "Ok");
			}
		}

		#endif

		#region Unity Methods

		private void Start()
		{
			Debug.Log("Save file path: " + SaveFilePath);
		}

		private void OnDestroy()
		{
			Save();
		}

		private void OnApplicationPause(bool pause)
		{
			if (pause)
			{
				Save();
			}
		}

		#endregion

		#region Public Methods

		/// <summary>
		/// Registers a saveable to be saved
		/// </summary>
		public void Register(ISaveable saveable)
		{
			Saveables.Add(saveable);
		}

		/// <summary>
		/// Loads the save data for the given saveable
		/// </summary>
		public JSONNode LoadSave(ISaveable saveable)
		{
			return LoadSave(saveable.SaveId);
		}

		/// <summary>
		/// Loads the save data for the given save id
		/// </summary>
		public JSONNode LoadSave(string saveId)
		{
			// Check if the save file has been loaded and if not try and load it
			if (loadedSave == null && !LoadSave(out loadedSave))
			{
				return null;
			}

			// Check if the loaded save file has the given save id
			if (!loadedSave.AsObject.HasKey(saveId))
			{
				return null;
			}

			// Return the JSONNode for the save id
			return loadedSave[saveId];
		}

		#endregion

		#region Private Methods

		/// <summary>
		/// Saves all registered saveables to the save file
		/// </summary>
		private void Save()
		{
			Dictionary<string, object> saveJson = new Dictionary<string, object>();

			for (int i = 0; i < saveables.Count; i++)
			{
				saveJson.Add(saveables[i].SaveId, saveables[i].Save());
			}

			System.IO.File.WriteAllText(SaveFilePath, ConvertToJsonString(saveJson));
		}

    public static string ConvertToJsonString(object data, bool addQuoteEscapes = false)
    {
        string jsonString = "";

        if (data is IDictionary)
        {
            Dictionary<string, object> dic = data as Dictionary<string, object>;

            jsonString += "{";

            List<string> keys = new List<string>(dic.Keys);

            for (int i = 0; i < keys.Count; i++)
            {
                if (i != 0)
                {
                    jsonString += ",";
                }

                if (addQuoteEscapes)
                {
                    jsonString += string.Format("\\\"{0}\\\":{1}", keys[i], ConvertToJsonString(dic[keys[i]], addQuoteEscapes));
                }
                else
                {
                    jsonString += string.Format("\"{0}\":{1}", keys[i], ConvertToJsonString(dic[keys[i]], addQuoteEscapes));
                }
            }

            jsonString += "}";
        }
        else if (data is IList)
        {
            IList list = data as IList;

            jsonString += "[";

            for (int i = 0; i < list.Count; i++)
            {
                if (i != 0)
                {
                    jsonString += ",";
                }

                jsonString += ConvertToJsonString(list[i], addQuoteEscapes);
            }

            jsonString += "]";
        }
        else if (data is string)
        {
            // If the data is a string then we need to inclose it in quotation marks
            if (addQuoteEscapes)
            {
                jsonString += "\\\"" + data + "\\\"";
            }
            else
            {
                jsonString += "\"" + data + "\"";
            }
        }
        else if (data is bool)
        {
            jsonString += (bool)data ? "true" : "false";
        }
        else
        {
            // Else just return what ever data is as a string
            jsonString += data.ToString();
        }

        return jsonString;
    }


    /// <summary>
    /// Tries to load the save file
    /// </summary>
    private bool LoadSave(out JSONNode json)
		{
			json = null;

			if (!System.IO.File.Exists(SaveFilePath))
			{
				return false;
			}

			json = JSON.Parse(System.IO.File.ReadAllText(SaveFilePath));

			return json != null;
		}

		#endregion
	}
