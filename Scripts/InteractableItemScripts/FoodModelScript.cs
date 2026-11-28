
using UnityEngine;
using System.Collections;
public class FoodModelScript : MonoBehaviour, IInteractable
{

    public string interactionName => "Food Model";
    public float foodHungerAmount; //the amount of hunger that the food diminishes

    public string interactableSaveName = "name";

    public GameObject PlayerHand;

    public HungerSystemScript hungerSystem;

    public GameObject System;
    public InteractableSaveSystem saveSystem;

    public Rigidbody rb;

    
    void Start()
    {
        System = GameObject.Find("InteractableSaveSystem");
        saveSystem = System.GetComponent<InteractableSaveSystem>();

        hungerSystem = GameObject.Find("HungerSystem").GetComponent<HungerSystemScript>();
        PlayerHand = GameObject.FindGameObjectWithTag("PlayerHand");

        
    }

    public void Interact(PlayerInteractionScript player)
    {
        Vector3 position = PlayerHand.transform.position;
        transform.position = position;
        transform.SetParent(player.transform);
        player.isCurrentObject = true;
        player.currentObject = gameObject;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;



    }

    public void InteractOther(PlayerInteractionScript player)
    {
        hungerSystem.Eat(foodHungerAmount);
       
        SavedIndex idx = gameObject.GetComponent<SavedIndex>();
        saveSystem.RemoveFromSave(idx.index);
        Destroy(gameObject);

        Debug.Log("FoodModelScript InteractOther is running");
    }

    public IEnumerator SavePosition()
    {
        while (!rb.IsSleeping())
        {
            yield return null; // wait for next frame
        }
       
        SavedIndex idx = gameObject.GetComponent<SavedIndex>();
        saveSystem.RemoveFromSave(idx.index);
        
        // Save new entry
        saveSystem.SaveObject(gameObject, interactableSaveName);

        // Update index on object
        idx.index = saveSystem.saveAndLoadJson.LoadValue("RInteractablesAmount", 0);

    }
}
