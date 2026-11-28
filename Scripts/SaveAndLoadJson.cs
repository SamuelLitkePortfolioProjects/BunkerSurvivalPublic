using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class SaveAndLoadJson//MADE FULLY BY AI
{
    private string filePath;

    [System.Serializable]
    
    private class SaveData
    {
        public List<string> keys = new List<string>();
        public List<string> values = new List<string>();
    }

    public SaveAndLoadJson(string filename = "save.json")
    {
        filePath = Path.Combine(Application.persistentDataPath, filename);
    }
    public void ClearAllData()
    {
        SaveData emptyData = new SaveData();

        string json = JsonUtility.ToJson(emptyData, true);
        File.WriteAllText(filePath, json);
    }

    public void DeleteSaveAndLoadJson()
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        
    }
    // Save a single value (int, float, string, bool)
    public void SaveValue<T>(string key, T value)
    {
        var data = LoadAll();
        string jsonValue = JsonUtility.ToJson(new ValueWrapper<T>(value));
        data[key] = jsonValue;
        SaveAll(data);
    }

    // Load a single value
    public T LoadValue<T>(string key, T defaultValue = default)
    {
        var data = LoadAll();
        if (!data.ContainsKey(key))
            return defaultValue;

        string jsonValue = data[key];
        var wrapper = JsonUtility.FromJson<ValueWrapper<T>>(jsonValue);
        return wrapper.value;
    }

    // -------- internal helpers --------

    private void SaveAll(Dictionary<string, string> dict)
    {
        SaveData saveData = new SaveData();
        foreach (var kvp in dict)
        {
            saveData.keys.Add(kvp.Key);
            saveData.values.Add(kvp.Value);
        }

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(filePath, json);
    }

    private Dictionary<string, string> LoadAll()
    {
        var dict = new Dictionary<string, string>();

        if (!File.Exists(filePath))
            return dict;

        string json = File.ReadAllText(filePath);
        SaveData saveData = JsonUtility.FromJson<SaveData>(json);

        for (int i = 0; i < saveData.keys.Count; i++)
        {
            dict[saveData.keys[i]] = saveData.values[i];
        }

        return dict;
    }

    [System.Serializable]
    private class ValueWrapper<T>
    {
        public T value;
        public ValueWrapper(T v) { value = v; }
    }
}//MADE FULLY BY AI
