using System.Collections.Generic;
using UnityEngine;

public class InteractableSaveSystem : MonoBehaviour
{
    public Dictionary<string, GameObject> RandomItems = new Dictionary<string, GameObject>();
    [System.Serializable]
    public class ItemEntry
    {
        public string key;
        public GameObject prefab;
    }

    public List<ItemEntry> itemList = new List<ItemEntry>();


    public SaveAndLoadJson saveAndLoadJson;

    void Awake()
    {
        foreach (var entry in itemList)
    {
        RandomItems[entry.key] = entry.prefab;
    }
        saveAndLoadJson = new SaveAndLoadJson();
    }

    void Start()
    {
        LoadObjects();
    }

    // SAVE OBJECT
    public void SaveObject(GameObject item, string type)
    {
        int amount = saveAndLoadJson.LoadValue("RInteractablesAmount", 0);

        amount = amount + 1;
        saveAndLoadJson.SaveValue("RInteractablesAmount", amount);

        // Save object data
        saveAndLoadJson.SaveValue($"Object_{amount}", type);
        saveAndLoadJson.SaveValue($"ObjectX_{amount}", item.transform.position.x);
        saveAndLoadJson.SaveValue($"ObjectY_{amount}", item.transform.position.y);
        saveAndLoadJson.SaveValue($"ObjectZ_{amount}", item.transform.position.z);

        Vector3 euler = item.transform.eulerAngles;

        saveAndLoadJson.SaveValue($"ObjectRotX_{amount}", euler.x);
        saveAndLoadJson.SaveValue($"ObjectRotY_{amount}", euler.y);
        saveAndLoadJson.SaveValue($"ObjectRotZ_{amount}", euler.z);


        // Assign index to object
        SavedIndex idx = item.AddComponent<SavedIndex>();
        idx.index = amount;
    }

    // LOAD OBJECTS
    public void LoadObjects()
    {
        int amount = saveAndLoadJson.LoadValue("RInteractablesAmount", 0);

        for (int i = 1; i <= amount; i++)
        {
            string type = saveAndLoadJson.LoadValue($"Object_{i}", "Lettuce");
            float x = saveAndLoadJson.LoadValue<float>($"ObjectX_{i}", 0);
            float y = saveAndLoadJson.LoadValue<float>($"ObjectY_{i}", 0);
            float z = saveAndLoadJson.LoadValue<float>($"ObjectZ_{i}", 0);

            float Rx = saveAndLoadJson.LoadValue<float>($"ObjectRotX_{i}", 0);
            float Ry = saveAndLoadJson.LoadValue<float>($"ObjectRotY_{i}", 0);
            float Rz = saveAndLoadJson.LoadValue<float>($"ObjectRotZ_{i}", 0);

            Vector3 pos = new Vector3(x, y, z);
            Vector3 rot = new Vector3(Rx, Ry, Rz);

            GameObject prefab = RandomItems[type];
            GameObject obj = Instantiate(prefab,pos, Quaternion.Euler(rot));

            // Assign index to loaded object
            SavedIndex idx = obj.AddComponent<SavedIndex>();
            idx.index = i;
        }
    }

    // REMOVE OBJECT FROM SAVE
    public void RemoveFromSave(int index)//this part was made fully by AI
    {
        int amount = saveAndLoadJson.LoadValue("RInteractablesAmount", 0);

        if (index < 1 || index > amount)
            return;

        // Shift objects down
        for (int i = index; i < amount; i++)
        {
            string nextType = saveAndLoadJson.LoadValue($"Object_{i + 1}", "");
            float nextX = saveAndLoadJson.LoadValue($"ObjectX_{i + 1}", 0);
            float nextY = saveAndLoadJson.LoadValue($"ObjectY_{i + 1}", 0);
            float nextZ = saveAndLoadJson.LoadValue($"ObjectZ_{i + 1}", 0);

            saveAndLoadJson.SaveValue($"Object_{i}", nextType);
            saveAndLoadJson.SaveValue($"ObjectX_{i}", nextX);
            saveAndLoadJson.SaveValue($"ObjectY_{i}", nextY);
            saveAndLoadJson.SaveValue($"ObjectZ_{i}", nextZ);

            float nextRx = saveAndLoadJson.LoadValue<float>($"ObjectRotX_{i + 1}", 0f);
            float nextRy = saveAndLoadJson.LoadValue<float>($"ObjectRotY_{i + 1}", 0f);
            float nextRz = saveAndLoadJson.LoadValue<float>($"ObjectRotZ_{i + 1}", 0f);

            saveAndLoadJson.SaveValue($"ObjectRotX_{i}", nextRx);
            saveAndLoadJson.SaveValue($"ObjectRotY_{i}", nextRy);
            saveAndLoadJson.SaveValue($"ObjectRotZ_{i}", nextRz);

        }

        // Clear last object
        saveAndLoadJson.SaveValue($"Object_{amount}", "");
        saveAndLoadJson.SaveValue($"ObjectX_{amount}", 0f);
        saveAndLoadJson.SaveValue($"ObjectY_{amount}", 0f);
        saveAndLoadJson.SaveValue($"ObjectZ_{amount}", 0f);

        saveAndLoadJson.SaveValue($"ObjectRotX_{amount}", 0f);
        saveAndLoadJson.SaveValue($"ObjectRotY_{amount}", 0f);
        saveAndLoadJson.SaveValue($"ObjectRotZ_{amount}", 0f);


        // Update count
        saveAndLoadJson.SaveValue("RInteractablesAmount", amount - 1);
    }
}
