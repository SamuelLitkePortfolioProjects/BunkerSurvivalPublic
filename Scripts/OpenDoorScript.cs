using UnityEngine;

public class OpenDoorScript : MonoBehaviour, IInteractable
{
    public string interactionName => "Locker Door";

    public bool DoorOpened = false;

    public float openAngle = 110f;
    public float speed = 2f;

    private Quaternion startRot;
    private Quaternion openRot;

    public string axisOfChoice = "z";

    void Start()
    {
        // Save the starting rotation
        startRot = transform.localRotation;

        // Create the target open rotation by adding 110 degrees to Z
        Vector3 startEuler = transform.localEulerAngles;
        if(axisOfChoice == "z")
        {
            openRot = Quaternion.Euler(startEuler.x, startEuler.y, startEuler.z + openAngle);
        }
        else if(axisOfChoice == "x")
        {
            openRot = Quaternion.Euler(startEuler.x + openAngle, startEuler.y, startEuler.z);
        }
        else if(axisOfChoice == "y")
        {
            openRot = Quaternion.Euler(startEuler.x, startEuler.y + openAngle, startEuler.z);
        }
        
    }

    public void Interact(PlayerInteractionScript player)
    {
        StopAllCoroutines();

        if (DoorOpened)
        {
            StartCoroutine(RotateDoor(startRot));
            DoorOpened = false;
        }
        else
        {
            StartCoroutine(RotateDoor(openRot));
            DoorOpened = true;
        }
    }

    private System.Collections.IEnumerator RotateDoor(Quaternion target)
    {
        while (Quaternion.Angle(transform.localRotation, target) > 0.1f)
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, target, Time.deltaTime * speed);
            yield return null;
        }

        transform.localRotation = target;
    }

    public void InteractOther(PlayerInteractionScript player)
    {

    }
}


//this script was made by AI