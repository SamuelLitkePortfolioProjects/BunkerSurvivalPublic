using UnityEngine;

public class PlanterBedInteract : MonoBehaviour, IInteractable
{
    public string planterBed = "Planter Bed";
    public string interactionName => planterBed;

    private bool plantCreated = false;//this determines if the plant already exists before spawning

    

    public GameObject plant; //later this will need to be able to handle many differnet plants

    

    public GameObject food;//this is the food for when the plant is harvested later will need to handle many foods

    public int spawnPoint = 1;

    public GameObject plantInstance;

    public GameObject PlayerHand;//this is the invisible placement near where if the hand existed it would be where stuff will be held
    
    public PlayerInteractionScript playerInteraction;

    public SaveAndLoadJson saveAndLoadJson;

    

    private int savedPlantLevel;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    
    }


    void Start()
    {
        
        bool plantcreation = saveAndLoadJson.LoadValue($"{spawnPoint}_plantCreated", false);
        saveAndLoadJson.LoadValue($"{spawnPoint}_plantType", "lettuce");
        savedPlantLevel = saveAndLoadJson.LoadValue($"{spawnPoint}_plantLevel", 0);
        if(plantcreation)
        {
            SpawnPlant();
            plantInstance.GetComponent<PlantGrowth>().plantLevel = savedPlantLevel;
        }
            
        
        
    }
    void Update()
    {
        if(plantInstance != null)
        {
            float x = Mathf.RoundToInt(plantInstance.GetComponent<PlantGrowth>().plantLevel);
            if(savedPlantLevel != x)
            {
                saveAndLoadJson.SaveValue($"{spawnPoint}_plantLevel", x);
                savedPlantLevel = Mathf.RoundToInt(x);
            }
        }
    }


    public void Interact(PlayerInteractionScript player)
    {
        if(!plantCreated)
        {
            SpawnPlant();
        }

        else if(plantCreated)
        {
            if(plantInstance.GetComponent<PlantGrowth>().Grow == false)
            {
                HarvestPlant(player);
            }
            else 
            {
                Destroy(plantInstance);
                plantCreated = false;
            }
        }

    }

    public void InteractOther(PlayerInteractionScript  player)
    {
        //this will do nothing as I do not need it to do anything right now maybe even ever
    }

    public GameObject SpawnPlant()
    {
        plantInstance = Instantiate(plant, transform.position, Quaternion.identity);
        plantInstance.GetComponent<PlantGrowth>().CreatePlant();
        plantCreated = true;

        
        saveAndLoadJson.SaveValue($"{spawnPoint}_plantCreated", plantCreated);
        
        return plantInstance;
    }

    public GameObject HarvestPlant(PlayerInteractionScript player)
    {
        
        Destroy(plantInstance);
        Vector3 position = PlayerHand.transform.position;
        GameObject foodInstance = Instantiate(food, position, Quaternion.identity);
        foodInstance.transform.SetParent(player.transform);
        player.isCurrentObject = true;
        player.currentObject = foodInstance;
        plantCreated =false;

        saveAndLoadJson.SaveValue($"{spawnPoint}_plantCreated", false);
        saveAndLoadJson.SaveValue($"{spawnPoint}_plantType", "Lettuce");
        saveAndLoadJson.SaveValue($"{spawnPoint}_plantLevel", 0);

        
        
        InteractableSaveSystem saveSystem = GameObject.Find("InteractableSaveSystem").GetComponent<InteractableSaveSystem>();
        saveSystem.SaveObject(foodInstance, "Lettuce");



        return foodInstance;
        
    }
}
