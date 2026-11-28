using UnityEngine;
using UnityEngine.SceneManagement;


public class ResetButton : MonoBehaviour
{
    public SaveAndLoadJson saveAndLoadJson;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    }
    public void Reset()
    {
        saveAndLoadJson.SaveValue("powerLevel", 50);
        saveAndLoadJson.SaveValue("oxygenLevel", 50);
        saveAndLoadJson.SaveValue("co2Level", 5);
        saveAndLoadJson.SaveValue("currentPurifyLevel", -.5);


        saveAndLoadJson.ClearAllData();
        saveAndLoadJson.DeleteSaveAndLoadJson();
        
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        SceneManager.LoadScene(0);
    }
    
}
