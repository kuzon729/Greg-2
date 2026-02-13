using UnityEngine;

public class WheelSpinScript : MonoBehaviour
{
    private Movement vanMovement;
    public float rotationSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vanMovement = GetComponentInParent<Movement>();
        transform.rotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {
        rotationSpeed = vanMovement.velocity.x*25;
        if(Vehicle.inVehicle) {
            transform.Rotate(Vector3.forward * rotationSpeed*Time.deltaTime);
        }
        
    }
}
