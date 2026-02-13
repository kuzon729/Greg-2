using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    public TextMeshProUGUI DistanceTraveled; 
    public TextMeshProUGUI Gear;
    public TextMeshProUGUI Ammo;
    public TextMeshProUGUI EngineTemperature;
    public TextMeshProUGUI AmbientTemperature;
    public UnityEngine.UI.Slider Health; 

    public UnityEngine.UI.Image overheatIcon;


    public UnityEngine.UI.Slider Thirst;

    public UnityEngine.UI.Slider Hunger;
    public UnityEngine.UI.Slider Fuel;
    public UnityEngine.UI.Slider Coolant;

    public GameObject endingScreenMessage;
    
    public static float currentDistance = 0;
    public static float maxDistance = 0;
    public static int currentGear;
    private Tracker trackerScript;
    private gunScript gunInfo;

    private EngineScript engineScript;
    private Vehicle vehicleScript;
    private Player playerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();
        GameObject gun = GameObject.FindWithTag("Gun");
        gunInfo = gun.GetComponent<gunScript>();
        GameObject player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();
        GameObject vehicle = GameObject.FindWithTag("Vehicle");
        vehicleScript = vehicle.GetComponent<Vehicle>();
        engineScript = vehicle.GetComponentInChildren<EngineScript>();

        
        overheatIcon.enabled = false;
        endingScreenMessage.SetActive(false);
        
    }

    public async void endMessage()
    {
        endingScreenMessage.SetActive(true);
        Time.timeScale = 0f;

    }
    // Update is called once per frame
    void Update()
    {   
        if(trackerScript.worldScrollX > 0) {
            currentDistance = trackerScript.worldScrollX;
            if(currentDistance > maxDistance) {
                maxDistance = currentDistance;
            }
        }   
        
        Coolant.maxValue = EngineScript.maxCoolant;
        Fuel.maxValue = Vehicle.fuelCapacity;

        Fuel.value = (float)Vehicle.fuel;
        Coolant.value = engineScript.coolant;

        Health.maxValue = playerScript.maxHealth;
        Hunger.maxValue = playerScript.maxHunger;
        Thirst.maxValue = playerScript.maxThirst;

        Health.value = playerScript.health;
        Hunger.value = playerScript.hunger;
        Thirst.value = playerScript.thirst;

        if(!gunInfo.equipped)
        {
            Ammo.text = null;      
        }else
        {
            Ammo.text = gunInfo.ammo + "/" + gunInfo.magazineSize + " | " + gunInfo.maxAmmo;      
        }

        if(Vehicle.inVehicle)
        {
            currentGear = Vehicle.gear;
            EngineTemperature.text = "Engine Temp: " + Mathf.FloorToInt(engineScript.engineTemp * 100f) / 100f + "C";
            if(currentGear < 0)
            {
                Gear.text = "Gear: Reverse";
            }else
            {
                Gear.text = "Gear: " + currentGear;
            }
            
            
        }else
        {
            EngineTemperature.text = null;
            Gear.text = null;
        }

        if(engineScript.overheated)
        {
            overheatIcon.enabled = true;
        }else
        {
            overheatIcon.enabled = false;
        }


        AmbientTemperature.text = "Ambient Temp: " +  Mathf.FloorToInt(engineScript.ambientTemp * 100f) / 100f + "C";


        DistanceTraveled.text = "Distance Traveled: " + Mathf.Floor((maxDistance/1000) * 100f) / 100f + " KM";
        
    }
}
