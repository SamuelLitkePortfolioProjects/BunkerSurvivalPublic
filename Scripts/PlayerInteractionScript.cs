
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractionScript : MonoBehaviour
{
    public GameObject currentObject; 
    public bool isCurrentObject = false;

    public float interactDistance = 6f;
    public LayerMask interactLayer;

    public IInteractable currentInteractable;

    void Update()
    {
        // If holding an object, do NOT detect interactables
        if (isCurrentObject)
        {
            currentInteractable = null;
            return;
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * interactDistance, Color.red);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactLayer))
        {
            currentInteractable = hit.collider.GetComponent<IInteractable>();

            if (currentInteractable != null)
            {
                Debug.Log("Looking at: " + currentInteractable.interactionName);
                currentObject = hit.collider.gameObject;
            }
        }
        else
        {
            currentInteractable = null;
        }
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        //If holding an object → DROP IT
        if (isCurrentObject)
        {
            Rigidbody rb = currentObject.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.useGravity = true;
            
           
            currentObject.transform.SetParent(null);

            isCurrentObject = false;
            currentInteractable = null;

            FoodModelScript FMS = currentObject.GetComponent<FoodModelScript>();
            StartCoroutine(FMS.SavePosition());

            return;
        }

        // If NOT holding an object → INTERACT if possible
        if (currentInteractable != null)
        {
            currentInteractable.Interact(this);
            return;
        }

        
        Debug.Log("No interactable found — running regular logic.");
        // Put your fallback logic here later (torch, UI, etc.)
    }

    public void OnInteractOther(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (isCurrentObject)
        {
            IInteractable interactable = currentObject.GetComponent<IInteractable>();

            if (interactable != null)
            {
                interactable.InteractOther(this);
            }

            currentObject = null;
            isCurrentObject = false;
        }


    }
}
//parts of script revised with AI
