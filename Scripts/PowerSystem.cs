using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PowerSystem : MonoBehaviour
{
    public float powerLevel = 50f; //this is the total power like a battery

    public TextMeshProUGUI powerLevelDisplay;

    public TextMeshPro powerManagmentDisplay;

    public SaveAndLoadJson saveAndLoadJson;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    }

    void Start()
    {
        
        powerLevel = saveAndLoadJson.LoadValue("powerLevel", 50);

    }



    public bool Power(float level = 0) //call this function when you want to add or subtract power do it in update
    {
        powerLevel = Mathf.Clamp(powerLevel, 0 ,100);
        if(level > 0)
        {
            if(powerLevel < 100)
            {
                powerLevel += level;
                if(powerLevel > 100)
                {
                    powerLevel = 100;
                }
            }
           
        }
        else if(level < 0)
        {
            if(powerLevel > 0)
            {
                powerLevel += level;
                if(powerLevel < 0)
                {powerLevel = 0;}
            }
            
        }
        return powerLevel > 0; 
    }//to check the bool do somehting like if(PowerSystem.Power())this will check if it retunrs true or false
    //also the boolean here is for if like you have a light if false is returned then the light needs to turn off


    void Update()
    {
        if(Mathf.RoundToInt(powerLevel) != saveAndLoadJson.LoadValue("powerLevel", 50) )
        {
            saveAndLoadJson.SaveValue("powerLevel", Mathf.RoundToInt(powerLevel));
            Debug.Log("power level has been saved");
        }
        powerLevelDisplay.text = $"Power: {Mathf.RoundToInt(powerLevel)}%";
        powerManagmentDisplay.text = $"{Mathf.RoundToInt(powerLevel)}%";
    }
}
