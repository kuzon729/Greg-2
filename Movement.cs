using UnityEngine;


public class Movement : MonoBehaviour
{
    public Vector3 velocity;

    public bool isParallaxPiece;
    public int parallaxEffect;
    public static float xSpeed = 25f;
    public float localXSpeed;
    public static float maxXSpeed = 120f;
    public float ySpeed = 5;

    public bool active = true;
    public static bool justEnteredVehicle = false;
    public static bool movingLeft;
    public static bool movingRight;


    public float brakeMultiplier = 5;
    public static float xOffset = 0;

    public static bool WorldScrollEnabled = true; // for global movement stoppage


    private Tracker trackerScript;

    
    void Start()
    {
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();
        velocity.x = trackerScript.worldScrollVelocityX*-1;


    }

    public void moveObject(Vector3 pos) {
        transform.position = pos;
    }

    public void Update()
    {
        if(isParallaxPiece)
        {
            localXSpeed = xSpeed/parallaxEffect;
        }else
        {
            localXSpeed = xSpeed;
        }
        
        if(WorldScrollEnabled)
        {
            if (Vehicle.inVehicle)
            {

                bool braking = Input.GetKey(KeyCode.LeftShift);
                bool pressingDrive = Input.GetKey(KeyCode.D);
                bool hasFuel = Vehicle.hasFuel;

                // --- Brake Handling ---
                brakeMultiplier = braking ? 0.5f : 5f;

                if (Mathf.Abs(velocity.x) > 0.05f)
                {
                    float brakeForce = (xSpeed / brakeMultiplier) * Time.deltaTime;
                    velocity.x = Mathf.MoveTowards(velocity.x, 0, brakeForce);
                }
                else
                {
                    velocity.x = 0;
                }

                movingLeft = false;
                movingRight = false;

                if (hasFuel && pressingDrive)
                {
                    if (Vehicle.gear > 0)
                    {
                        movingRight = true;
                    }
                    else if (Vehicle.gear < 0)
                    {
                        movingLeft = true;
                    }
                }

                // --- Acceleration ---
                if (movingRight && velocity.x > -maxXSpeed)
                {
                    velocity.x -= localXSpeed * Time.deltaTime;
                }

                if (movingLeft && velocity.x < Mathf.Abs(maxXSpeed))
                {
                    velocity.x += localXSpeed * Time.deltaTime;
                }
            }else {
                
                if(Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.A)){
                    velocity.x = 0;
                } else if(Input.GetKey(KeyCode.D)){
                    velocity.x = -1 * localXSpeed;
                } else if(Input.GetKey(KeyCode.A)) {
                    velocity.x = localXSpeed; 
                } else {
                    velocity.x = 0;
                }
                
            }
            
            if(active) {
                transform.position += new Vector3(velocity.x*Time.deltaTime,velocity.y*Time.deltaTime,0); 
            }
            

        }
        
               
        if(justEnteredVehicle) {
            transform.position -= new Vector3(xOffset, 0,0);
        }  
       
    }




}
