using UnityEngine;

public class EngineScript : MonoBehaviour
{
    public float engineTemp = 20f;     
    public float ambientTemp = 20f;  
    public float maxTemp = 130f;
    public float overheatTemp = 120f;

    public float coolant = 2.5f;
    public static float maxCoolant = 10f;

    public float heatRate = 45f;   
    public float coolingEfficiency = 0.5f;
    private Movement vanMovement;
    private Vehicle vehicleScript;

    public bool overheated;

    private float lastTempChange;

    void Start()
    {
        vanMovement = GetComponent<Movement>();
        vehicleScript = GetComponent<Vehicle>();
        heatRate = 20f;
        coolingEfficiency = 0.2f;
        engineTemp = 20f;
        coolant = 2.5f;
        ambientTemp = 20f;
        maxTemp = 160f;
        overheatTemp = 120f;
    }

    // Update is called once per frame
    void Update()
    {
       if(Time.time > lastTempChange + 1.5f)
        {
            if(ambientTemp > ambientTemp-5f && ambientTemp < ambientTemp +5f)
            {
                ambientTemp += Random.Range(-51, 51)/100f;
            }else
            {
                if(ambientTemp <= ambientTemp-5f)
                {
                    ambientTemp = ambientTemp-5f;
                }else if(ambientTemp >= ambientTemp +5f){
                    ambientTemp = ambientTemp +5f;
                }
            }
            lastTempChange = Time.time;
            
        }
        float k = 1f;

        if(coolant > 0)
        {
            k = coolingEfficiency;
        }else if(coolant <= 0)
        {
            k = 0.075f;
        }

        if(Vehicle.inVehicle)
        {
            GameObject tracker = GameObject.FindWithTag("Tracker");
            if(Mathf.Abs(tracker.GetComponent<Tracker>().worldScrollVelocityX) > 0)
            {
                engineTemp += heatRate * Time.deltaTime * (overheatTemp-20)/engineTemp - (k*(engineTemp - ambientTemp)*Time.deltaTime);
            }else
            {
                engineTemp -= 0.025f*(engineTemp - ambientTemp)*Time.deltaTime;
            }
            
            if (coolant > 0 && engineTemp > ambientTemp)
            {
                coolant -= Time.deltaTime *(engineTemp / maxTemp)*0.07f*(1-k);
            }

        }else
        {   
            engineTemp -= 0.01f * Time.deltaTime * (engineTemp - ambientTemp);
        }

        if (engineTemp >= overheatTemp)
        {
            Overheat();
        }else
        {
            CoolDownRecovery();
        }

        
    }

    void CoolDownRecovery()
    {
        if (engineTemp < overheatTemp)
        {
            overheated = false;
            
        }
    }
    void Overheat()
    {
        overheated = true;
        
        Movement.maxXSpeed = 0;
    }
}
