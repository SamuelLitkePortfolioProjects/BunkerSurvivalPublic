using UnityEngine;

public class PowerChargingScript : MonoBehaviour
{
    public PowerSystem powerSystem;

    public float powerCharge = 0.001f;//this can be altered like say if power supplier gets damaged

    public bool supplyPower = true; //this is for determining if the system should be charging the PowerLevel

    void Update()
    {
        if(supplyPower)
        {
            powerSystem.Power(powerCharge);
            Debug.Log("power charging is running");
        }
        else Debug.Log("Power supply is not running"); //delete this later
    }
}
