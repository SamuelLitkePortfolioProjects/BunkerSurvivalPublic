using UnityEngine;

public class co2CanisterScript : MonoBehaviour, IInteractable
{

    public string interactionName => "CO2 Filter";
    public OxygenManager oxygenManager;
    


    public bool canisterWorks = true;

    public float purifyLevel = -0.5f;

    public float purifyDecrease = 0.0017f;

    [SerializeField]
    float currentPurifyLevel;
    
    public SaveAndLoadJson saveAndLoadJson;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    }
    void Start()
    {
        currentPurifyLevel = saveAndLoadJson.LoadValue("currentPurifyLevel", purifyLevel);
        canisterWorks = saveAndLoadJson.LoadValue("canisterWorks", true);
        
    }
    

    void Update()
    {
        if(canisterWorks)
        {
            Purifyco2();
        }
        if(!canisterWorks)
        {
            saveAndLoadJson.SaveValue("canisterWorks", false);
        }
        if(Mathf.Round(currentPurifyLevel* 10f)/10f != saveAndLoadJson.LoadValue("currentPurifyLevel", purifyLevel))
        {
            saveAndLoadJson.SaveValue("currentPurifyLevel", currentPurifyLevel);
        }
    }

    public void Purifyco2()
    {
        if(oxygenManager.co2Level > 0)
        {
            currentPurifyLevel += purifyDecrease*Time.deltaTime;//this makes the filter worse and worse as time goes on

            oxygenManager.Decreaseco2(currentPurifyLevel);

            if(currentPurifyLevel >= 0)
            {
                Debug.Log("Replace the filter");
                canisterWorks = false;
            }
        }

    }

    public void Interact(PlayerInteractionScript player)
    {
        canisterWorks = true;
        currentPurifyLevel = purifyLevel;
        
    }

    public void InteractOther(PlayerInteractionScript player)
    {
        
    }


}
