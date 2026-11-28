using UnityEngine;

public class PlantGrowth : MonoBehaviour // this script should be placed on the base of the plant while the visible plants are the 
//plant GameObjects defined below these will appear and dissappear as needed
{
    public float GrowthLevel; // base growth per second this will be altered by other scripts allowing the growth rate to be altered
    public float plantLevel = 0; // current growth

    public GameObject plant;
    public GameObject Seeds;
    public GameObject stageOne;
    public GameObject stageTwo;
    public GameObject stageThree;

    public bool Grow = true;

    private bool stageOneSpawned = false;
    private bool stageTwoSpawned = false;
    private bool stageThreeSpawned = false;

    public LightSwitchScript UVLightSwitch;

    public SaveAndLoadJson saveAndLoadJson;//assigned in start, also this will be fixed later

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    }

    void Start()
    {
        
        UVLightSwitch = GameObject.Find("PlantLightSwitch").GetComponent<LightSwitchScript>();


    }

    void Update()
    {
        if(UVLightSwitch.lightsOn)
        {
            PlantGrow();
        }
        else if(!UVLightSwitch.lightsOn)
        {
            KillPlant();
        }
        
    }

    public void PlantGrow()
    {
        if (!Grow) return;

        // Add growth over time
        plantLevel += GrowthLevel * Time.deltaTime;

        // Stage checks
    
        if (plantLevel >= 25 && !stageOneSpawned)
        {
            CreatePlantObject(25);
            stageOneSpawned = true;
        }

        if (plantLevel >= 50 && !stageTwoSpawned)
        {
            CreatePlantObject(50);
            stageTwoSpawned = true;
        }

        if (plantLevel >= 100 && !stageThreeSpawned)
        {
            CreatePlantObject(100);
            stageThreeSpawned = true;
            Grow = false;
        }
        else if(plantLevel >= 100 && stageThreeSpawned) Grow = false;//this may be needed as Grow gets affected by outside sources
    }

    public void CreatePlantObject(int level)
    {
        
        if (level == 25)
        {
            SetttingActive("stageOne");
        }

        else if (level == 50)
        {
            SetttingActive("stageTwo");
        }

        else if (level == 100)
        {
            SetttingActive("stageThree");
        }
    }

    public void SetttingActive(string setActive)
    {
        Seeds.SetActive(false);
        stageOne.SetActive(false);
        stageTwo.SetActive(false);
        stageThree.SetActive(false);
        if(setActive == "Seeds"){Seeds.SetActive(true);}
        else if(setActive == "stageOne"){stageOne.SetActive(true);}
        else if(setActive == "stageTwo"){stageTwo.SetActive(true);}
        else if(setActive == "stageThree"){stageThree.SetActive(true);}
    }

    public void CreatePlant()//use this for initiating the creation of the plant
    {  
        Debug.Log("create plant is running");
        SetttingActive("Seeds");
    }

    public void KillPlant()//empty rightnow but later will be used to kill the plant if the UVLights are off for to long
    {
        
    }
}
