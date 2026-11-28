using UnityEngine;

public class PowerUsingScript : MonoBehaviour
{
    public PowerSystem powerSystem;
    public float powerUsage = -0.001f; 

    public bool usePower = true; //turn this off if the item is turned off

    void Update()
    {
        if(usePower)
        {
            if(powerSystem.Power(powerUsage))
            {
                Debug.Log("running");
            }
        }
    }
}
