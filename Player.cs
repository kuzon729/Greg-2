using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static bool insideBuilding;

    public Vector3 velocity;
    public Vector3 position;

    private SpriteRenderer objectRenderer;
    private Animator anim;

    public bool hidden;
    public bool previouslyFacingRight;
    public bool facingRight;

    public bool isHoldingObject;

    private Tracker trackerScript;
    private Movement trackerMovement;

    private gunScript gunInfo;


    public float walkSpeed = 15f;

    public float playerLeftLimit = -33.5f;   // how far left the player can walk on screen
    public float playerRightLimit = 50000f;   // how far player can walk right
    public float centerX = 0f;
    public float yPos = -10f;

    public static float yLevel;


    // Player Stats
    public int health;
    public int maxHealth;
    public int hunger;
    public int maxHunger;
    public int thirst;
    public int maxThirst;
    public bool dead;
    
    private float timeForNextChange;

    private float previousTime;

    public GameObject deathPopUp;
    GameObject[] buildings;

    void Start()
    {
        previousTime = 0f;
        deathPopUp.SetActive(false);
        dead = false;
        health = 100;
        maxHealth = health;
        hunger = 60;
        maxHunger = 100;
        thirst = 60;
        maxThirst = 100;
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();
        trackerMovement = tracker.GetComponent<Movement>();

        objectRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        GameObject gun = GameObject.FindWithTag("Gun");
        gunInfo = gun.GetComponent<gunScript>();

        anim.SetBool("isRunning", false);

        previouslyFacingRight = true;
        facingRight = true;

        transform.position = new Vector3(centerX, yPos, 0);
        velocity = Vector3.zero;
        isHoldingObject = false;
        timeForNextChange = 10;

        

        // tinting Greg
        changeGregColor(189, 213, 219, 255); 

    }

    public void changeGregColor(byte r, byte g, byte b, byte a)
    {
        objectRenderer.color = new Color32(r, g, b, a); 
    }

    public async void die()
    {
        anim.SetTrigger("Death");
        deathPopUp.SetActive(true);
        Movement.xSpeed = 0;
        await Task.Delay(2000);
        Time.timeScale = 0f;
        await Task.Delay(5000);
        Application.Quit();
    }


    void Update()
    {
        //testing objects
        if(Input.GetKeyDown(KeyCode.T) && Time.time > previousTime+1)
        {
            GameObject BuildingInterior = GameObject.FindGameObjectWithTag("BuildingInterior");
            BuildingInterior.GetComponent<BuildingInterior>().generateItem(position + new Vector3(25f, 0f, 0f));
            previousTime = Time.time;
        }


        yLevel = yPos;
        //Updating Status
        if(health <= 0)
        {
            if(!dead)
            {
                die();
                dead = true;
            }
            
        }
        int statusDropInterval = 5;
        if(Time.time >= timeForNextChange)
        {
            timeForNextChange += statusDropInterval;
            if(hunger > 0)
            {
                hunger -=1;
            }
            if(thirst > 0)
            {
                thirst -=1;
            }

            
        }


        
        position = transform.position;
        bool atLeftBoundary = trackerScript.AtLeftBoundary;
        bool atRightBoundary = trackerScript.AtRightBoundary;
        //entering left/right boundary
        if(transform.position.x == 0)
        {
            velocity.x = 0;
            if(Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && atLeftBoundary)
            {
                velocity.x = -walkSpeed;
                transform.position += new Vector3(velocity.x * Time.deltaTime, 0, 0);
            }else if (!Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D) && atRightBoundary)
            {
                velocity.x = walkSpeed;
                transform.position += new Vector3(velocity.x * Time.deltaTime, 0, 0);
            }else if (!Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D) && atLeftBoundary)
            {
                trackerScript.activelyChecking = false;
                trackerScript.AtLeftBoundary = false;
            }else if (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && atRightBoundary)
            {
                trackerScript.activelyChecking = false;
                trackerScript.AtRightBoundary = false;
            }
        }else if (transform.position.x != centerX)
        {
            // in left/right boundary
            Movement.WorldScrollEnabled = false;
            
            if(atLeftBoundary)
            {
                //in left boundary

                //moving toward center from left
                if (!Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
                {
                    velocity.x = walkSpeed;
                    transform.position += new Vector3(velocity.x * Time.deltaTime, 0, 0);
                    


                    if (transform.position.x >= centerX) {
                        velocity.x = 0;
                        Movement.WorldScrollEnabled = true;
                        transform.position = new Vector3(centerX, yPos, 0);
                    }
                        
                }else if(Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) // moving toward left edge from center
                {
                    velocity.x = -walkSpeed;
                    transform.position += new Vector3(velocity.x * Time.deltaTime, 0, 0);
                    

                    
                    if (transform.position.x <= playerLeftLimit) {
                        
                        transform.position = new Vector3(playerLeftLimit, yPos, 0);
                    }  
                }
            }else if(atRightBoundary)
            {
                // same as left, just inverted for right
                if (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
                {
                    velocity.x = -walkSpeed;
                    transform.position += new Vector3(velocity.x * Time.deltaTime, 0, 0);
                    

                    
                    if (transform.position.x <= centerX) {
                        velocity.x = 0;
                        Movement.WorldScrollEnabled = true;
                        transform.position = new Vector3(centerX, yPos, 0);
                    }
                        
                }else if(!Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
                {
                    velocity.x = walkSpeed;
                    transform.position += new Vector3(velocity.x * Time.deltaTime, 0, 0);
                    

                    
                    if (transform.position.x >= playerRightLimit) {

                        transform.position = new Vector3(playerRightLimit, yPos, 0);
                    } 
                }
            }
        }else
        {
            // just in case
            transform.position = new Vector3(centerX, yPos, 0);

            velocity.x = 0;
        }
        
        if(!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
        {
            velocity.x = 0;
        }
        
        //scanning for buildings
        buildings = GameObject.FindGameObjectsWithTag("Building");
        for(int i = 0; i < buildings.Length; i++)
        {
            if(Mathf.Abs(buildings[i].transform.position.x) < 15f) //10f represent the width of the door, change later
            {
                if(Input.GetKeyDown(KeyCode.F))
                {
                    if(!insideBuilding && !Vehicle.inVehicle) // entering building
                    {
                        insideBuilding = true;
                        
                        yPos = 190f;
                        trackerScript.leftBoundary = trackerScript.worldScrollX;
                        trackerScript.rightBoundary = trackerScript.worldScrollX + 165f;
                        buildings[i].GetComponentInChildren<BuildingInterior>().offSet(buildings[i].transform.position.x+4f);
                        transform.position = new Vector3(centerX, yPos, 0);
                        buildings[i].GetComponentInChildren<BuildingInterior>().insideThisBuilding = true;
                    }else
                    {
                        if(transform.position.x < -20f) //exiting building
                        {
                            
                            yPos = -10f;
                            transform.position = new Vector3(centerX, yPos, 0f);
                            trackerScript.activelyChecking = false;
                            trackerScript.AtLeftBoundary = false;
                            insideBuilding = false;
                            buildings[i].GetComponentInChildren<BuildingInterior>().insideThisBuilding = true;
                        }
                    }
                    
                }

                

            }
            if(transform.position.x < -20f && insideBuilding)
                {
                    buildings[i].GetComponentInChildren<BuildingInterior>().highlightExitAnim();
                }else if(insideBuilding && transform.position.x > -20f)
                {
                    buildings[i].GetComponentInChildren<BuildingInterior>().hideHighlightExitAnim();
                }else if(!insideBuilding && Mathf.Abs(buildings[i].transform.position.x) < 15f)
                {
                    buildings[i].GetComponentInChildren<BuildingExterior>().highlightEntranceAnim();
                }else if(!insideBuilding && Mathf.Abs(buildings[i].transform.position.x) > 15f)
                {
                    buildings[i].GetComponentInChildren<BuildingExterior>().hideHighlightEntranceAnim();
                }
        }

        // animation stuff
        float effectiveMoveX;
        if(insideBuilding)
        {
            changeGregColor(189, 213, 219, 255); 
        }else
        {
            changeGregColor(255, 255, 255, 255); 
        }
        if (Mathf.Abs(transform.position.x - centerX) < 0.01f)
        {
            effectiveMoveX = trackerScript.worldScrollVelocityX;
        }else
        {
            effectiveMoveX = velocity.x;
        }
            
        if (effectiveMoveX > 0.01f)
        {
            facingRight = true;
            anim.SetBool("isRunning", true);
            gunInfo.isPlayerMoving = true;
            gunInfo.dir = 1;
        }
        else if (effectiveMoveX < -0.01f)
        {
            facingRight = false;
            anim.SetBool("isRunning", true);
            gunInfo.isPlayerMoving = true;
            gunInfo.dir = -1;
        }
        else
        {
            anim.SetBool("isRunning", false);
            gunInfo.isPlayerMoving = false;
        }

        if (facingRight != previouslyFacingRight)
        {
            previouslyFacingRight = facingRight;
            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
            
        }
           

        //Idle Animation For Gun

        if(gunInfo.equipped)
        {
            anim.SetBool("GunEquipped", true);
        }else
        {
            anim.SetBool("GunEquipped", false);
        }

        

        // vehicle visibility
        if(Vehicle.inVehicle) {
            hidePlayer(); 
            hidden = true;
        } 
        if(!Vehicle.inVehicle) {
            showPlayer(); 
            hidden = false;

        }
    }

    public void takeDamage(int dmg)
    {
        health -= dmg;
    }
    void hidePlayer(){
        objectRenderer.enabled = false;
    }
    void showPlayer() {
        objectRenderer.enabled = true;
    }

}
