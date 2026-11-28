using UnityEngine;

public class BoundaryScript : MonoBehaviour
{


    public GameObject startingPoint;
    void OnTriggerEnter(Collider other)
    {
        other.transform.position = startingPoint.transform.position;

        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        

    }
}
