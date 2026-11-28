using UnityEngine;
using TMPro;

public class HungerSystemScript : MonoBehaviour
{
    public float hungerLevel = 0f; 

    public float hungerLoss = 0.001f;//this should be a positive number

    public TextMeshProUGUI hungerLevelDisplay;

    public SaveAndLoadJson saveAndLoadJson;

    int savedHungerLevel;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
        
    }


    void Start()
    {
       
        savedHungerLevel = saveAndLoadJson.LoadValue("hungerLevel", 0);
        hungerLevel = savedHungerLevel;
    }



    public void Eat(float level = 0) //call this function when you want to feed the player also make sure to do a negetive number to feed ex: -3
    {
        
            if(hungerLevel > 0)
            {
                hungerLevel += level;
                if(hungerLevel < 0)
                {
                    hungerLevel = 0;
                }
            }
        
        
    }


    void Update()
    {
        if(hungerLevel > 100) {Debug.Log("player has died"); hungerLevel = 100;}

        hungerLevelDisplay.text = $"Hunger: {Mathf.RoundToInt(hungerLevel)}%";
        int rounded = Mathf.RoundToInt(hungerLevel);
        if(rounded!= savedHungerLevel)
        {
            saveAndLoadJson.SaveValue("hungerLevel", Mathf.RoundToInt(hungerLevel));
            savedHungerLevel = rounded;
            Debug.Log("hunger Level has been saved");
        }

        
        if(hungerLevel < 100 )hungerLevel += hungerLoss*Time.deltaTime;
    }
}
