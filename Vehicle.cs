using UnityEngine;

public class Vehicle : MonoBehaviour
{
    public SpriteRenderer highLightAnimObjectVehicle;

    public bool isOccupied = false;
    string name;
    public static double fuel = 15;
    public static int metersPerGallon;
    public static bool hasFuel = true;
    public static int fuelCapacity = 25;
    private Movement vanMovement;   
    private EngineScript engine;
    public double fuelHere;
    public static int gear;
    public static int maxGears;
    public static int gearIncrement;

    public static int vehicleMaxSpeed;

    public static int hardVehicleMaxSpeed;

    public static bool inVehicle;


    void Start()
    {   
        fuel = 5;
        inVehicle = false;
        vanMovement = GetComponent<Movement>();
        engine = GetComponent<EngineScript>();
        transform.position = new Vector3(500f,-9f,0);
        metersPerGallon = 1300*60;
        maxGears = 6;
        gearIncrement = 20;
        vehicleMaxSpeed = 120;
        hardVehicleMaxSpeed = vehicleMaxSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        vehicleMaxSpeed = gearIncrement*maxGears;
        Movement.justEnteredVehicle = false;
        fuelHere = fuel;
        if(inVehicle) {
            if(Input.GetKeyDown(KeyCode.E) && gear < maxGears) {
                gear++;
            }

            if(Input.GetKeyDown(KeyCode.Q) && gear > -1) {
                gear--;
            }
        }        

        if(isOccupied && vanMovement.velocity.x == 0 && inVehicle) {
            if(Input.GetKeyDown(KeyCode.F)) {

                isOccupied = false;
                vanMovement.active = true;
                inVehicle = false;
            }
        }else if(Mathf.Abs(vanMovement.transform.position.x) < 7.5 && Input.GetKeyDown(KeyCode.F) && !isOccupied && !inVehicle && !Player.insideBuilding) {
            Movement.xOffset = vanMovement.transform.position.x;
            isOccupied = true;
            inVehicle = true;
            Movement.justEnteredVehicle = true;
            vanMovement.active = false;
            vanMovement.transform.position = new Vector3(0,transform.position.y,0);
        }

        //Highlight animation
        if(Mathf.Abs(vanMovement.transform.position.x) < 7.5 && !inVehicle)
        {
            highlightVehicleAnim();
        }else
        {
            hideHighlighVehicleAnim();
        }

        if(inVehicle && (Movement.movingLeft || Movement.movingRight) && !engine.overheated) {
            for(int i = -1; i < maxGears+1; i++) {
                if(gear == i) {
                    Movement.maxXSpeed = gearIncrement*i;
                    if(vanMovement.velocity.x < 39 || vanMovement.velocity.x > 61) {
                        fuel -= Mathf.Abs(vanMovement.velocity.x)/metersPerGallon;
                    } else  {
                        fuel -= Mathf.Abs(vanMovement.velocity.x*(float)0.75)/metersPerGallon;
                    }
                }
            }
        }

        if(fuel <=0 ) {
            fuel = 0;
            hasFuel = false;
        } else {
            hasFuel = true;
        }

    }

    private void highlightVehicleAnim()
    {
        highLightAnimObjectVehicle.enabled = true;
    }

    private void hideHighlighVehicleAnim()
    {
        highLightAnimObjectVehicle.enabled = false;
    }

    public Vehicle(string n) {
        name = n;
    }
}
