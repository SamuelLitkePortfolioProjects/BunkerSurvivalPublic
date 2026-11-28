using System.Collections.Generic;
using UnityEngine;

public class LightSwitchScript : MonoBehaviour, IInteractable
{
    public string interactionName => "Light Switch";
    public List<GameObject> lights = new List<GameObject>();

    public bool lightsOn = true;

    public PowerSystem powerSystem;
    public float powerUsage = -0.001f; 

    public bool usePower = true; //turn this off if the item is turned off

    public void Interact(PlayerInteractionScript player)
    {
        if(lightsOn) TurnOffLight();
        
        else if(!lightsOn) TurnOnLight();
    }

    public void TurnOffLight()
    {
        foreach (GameObject light in lights)
        {
            light.SetActive(false);
        }
        lightsOn = false;
        usePower = false;
    }

    public void TurnOnLight()
    {
        foreach(GameObject light in lights)
        {
            light.SetActive(true);
        }
        lightsOn = true;
        usePower = true;
    }

    
    void Update()
    {
        if(usePower)
        {
            if(!powerSystem.Power(powerUsage))
            {
                TurnOffLight();
            }
        }
    }

    public void InteractOther(PlayerInteractionScript player)
    {
        
    }
}
