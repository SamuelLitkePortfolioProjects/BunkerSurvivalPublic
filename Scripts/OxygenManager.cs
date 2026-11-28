using TMPro;
using UnityEngine;

public class OxygenManager : MonoBehaviour
{
    public float oxygenLevel = 50;

    public float co2Level = 5;


    public float oxygenLostPerSecond = -0.08f;

    public float co2AddedPerSecond = 0.12f;

    public GameObject greenDisplay;

    public GameObject yellowDisplay;

    public GameObject redDisplay;

    public SaveAndLoadJson saveAndLoadJson;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    }
    void Start()
    {
        oxygenLevel = saveAndLoadJson.LoadValue("oxygenLevel", 50);
        co2Level = saveAndLoadJson.LoadValue("co2Level", 5);
    }


    void Update()
    {
        OxygenAndco2();
        SupplyOxygen(0.09f);
        if(Mathf.RoundToInt(oxygenLevel) != saveAndLoadJson.LoadValue("oxygenLevel", 50) )
        {
            saveAndLoadJson.SaveValue("oxygenLevel", Mathf.RoundToInt(oxygenLevel));
            Debug.Log("Oxygen level has been saved");
        }
        if(Mathf.RoundToInt(co2Level) != saveAndLoadJson.LoadValue("co2Level", 5))
        {
            saveAndLoadJson.SaveValue("co2Level", Mathf.RoundToInt(co2Level));
        }
    }

    public void OxygenAndco2()
    {
        if(oxygenLevel > 0)
        {
            oxygenLevel +=  oxygenLostPerSecond*Time.deltaTime;
        }

        if(co2Level < 100)
        {
            co2Level += co2AddedPerSecond*Time.deltaTime;
        }

    
        if(oxygenLevel < 35 || co2Level > 60)
        {
            yellowDisplay.SetActive(true);
            redDisplay.SetActive(false);
            greenDisplay.SetActive(false);
        }

        if(oxygenLevel < 15 || co2Level > 85)
        {
            redDisplay.SetActive(true);
            yellowDisplay.SetActive(false);
            greenDisplay.SetActive(false);
        }

        if(oxygenLevel > 35 && co2Level < 60)
        {
            greenDisplay.SetActive(true);
            yellowDisplay.SetActive(false);
            redDisplay.SetActive(false);
        }

        if(oxygenLevel <= 0 || co2Level >= 100)
        {
            Debug.Log("player has died");
        }

        

    }

    public void SupplyOxygen(float Level)//use this to add oxygen right now it is automatically called
    {
        if(oxygenLevel < 100)
        oxygenLevel += Level*Time.deltaTime;
    }

    public void Decreaseco2(float Level)//call this when co2 canisters are replaced this will be done in the co2 canister script
    {
        co2Level += Level*Time.deltaTime;
    }



}
