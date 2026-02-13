using UnityEngine;

public class Object : MonoBehaviour
{

    public bool isHeld = false;
    
    public SpriteRenderer highLightAnimObject;
    public bool inInventory;
    Movement objectMovement;

    
    public bool helperCheck;

    public int healthRestore;
    public int hungerRestore;
    public int thirstRestore;


    // Loot Drop Rate Variables
    public string type;

    public string name;

    private Transform handPosition;
    private Player playerScript;

    private Tracker trackerScript;

    public float floorHeight = -14f;

    private SpriteRenderer objRenderer;

    private Sprite objectSprite;
    
    

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isHeld = false;
        objectMovement = GetComponent<Movement>();
        objRenderer = GetComponent<SpriteRenderer>();
        GameObject player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();
        handPosition = player.transform.GetChild(0);
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();
        objRenderer.sprite = objectSprite;
        hideHighlightAnim();
        if(type == "food" || type == "drink" || type == "healing")
        {
            transform.localScale = new Vector3(0.75f, 0.75f, 1f);
            transform.GetChild(0).transform.localScale =  new Vector3(1.33f, 1.33f, 1f);
        }
        else if(type == "fuel"||type == "coolant"|| type == "HealthUpgrade")
        {
            transform.localScale = new Vector3(1.25f, 1.25f, 1f); 
            transform.GetChild(0).transform.localScale =  new Vector3(0.8f, 0.8f, 1f);
        }
        
 
    }
    public void startObject(string n, string t, int healthR, int hungerR, int tR, Vector3 position, Sprite img, float fH) 
    {
        name = n;
        type = t;
        healthRestore = healthR;
        hungerRestore = hungerR;
        thirstRestore = tR;
        transform.position = position;
        objectSprite = img;
        floorHeight = fH;
    }
    // Update is called once per frame
    void Update()
    {

        // Pick up and Drop off

        if(Input.GetKeyDown(KeyCode.G))
        {
            if((Mathf.Abs(transform.position.x) <= 3f) && transform.position.y == floorHeight && !isHeld && !playerScript.isHoldingObject && !inInventory && !trackerScript.AtLeftBoundary && !trackerScript.AtRightBoundary)
            {
                isHeld = true;
                inInventory = true;
                playerScript.isHoldingObject = true;
                itemPickedUp();
            }else if(transform.position.y > floorHeight && playerScript.isHoldingObject && isHeld && inInventory)
            {
                isHeld = false;
                inInventory = false;
                playerScript.isHoldingObject = false;
                itemDropped();
            }else if((trackerScript.AtLeftBoundary || trackerScript.AtRightBoundary) && transform.position.y == floorHeight && playerScript.position.x<= (transform.position.x + 3f) && playerScript.position.x >= (transform.position.x -3f))
            {
                
                isHeld = true;
                inInventory = true;
                playerScript.isHoldingObject = true;
                itemPickedUp();
            }
            
            
        }

        // Behavior when being held/in inventory/ not held
        if(!isHeld && !inInventory)
        {
            
            
            if(transform.position.y > floorHeight)
            {
                transform.position += new Vector3(0, -20f*(float)Time.deltaTime, 0);
            }else
            {
                transform.position = new Vector3(transform.position.x, floorHeight, 0);
            }


            if(Mathf.Abs(transform.position.x) <= 3f)
            {
                highlightAnim();
            }else
            {
                if((trackerScript.AtLeftBoundary || trackerScript.AtRightBoundary) && transform.position.y == floorHeight && playerScript.position.x<= ( transform.position.x + 3f) && playerScript.position.x >= (transform.position.x -3f))
                {
                    highlightAnim();
                }
                else
                {
                    hideHighlightAnim();
                }
                
            }

            
            
        }else if(isHeld && inInventory)
        {
            hideHighlightAnim();
            

            if(Mathf.Abs(trackerScript.worldScrollVelocityX) > 0 && trackerScript.AtLeftBoundary == false && trackerScript.AtRightBoundary == false)
            {
                hideObj();
            }else
            {
                showObj();
            }

            if(playerScript.hidden)
            {
                hideObj();
            } else
            {
                if(Input.GetKeyDown(KeyCode.R))
                {
                    useItem();
                }
            }
            transform.position = handPosition.position;

        }else if(!isHeld && inInventory)
        {
            hideHighlightAnim();
            hideObj();
        }

        if(inInventory && Player.insideBuilding)
        {
            floorHeight = 187f;
        }else if(inInventory && !Player.insideBuilding)
        {
            floorHeight = -14f;
        }
    }

    public void hideObj(){
        objRenderer.enabled = false;
    }
    public void showObj() {
        objRenderer.enabled = true;
    }


    public void itemPickedUp()
    {
        objectMovement.active = false;   
        HotBarManagerScript inventory = playerScript.GetComponentInChildren<HotBarManagerScript>();
        inventory.slots[inventory.selectedSlot] = this;
    }

    public void itemDropped()
    {
        objectMovement.active = true;
        HotBarManagerScript inventory = playerScript.GetComponentInChildren<HotBarManagerScript>();
        inventory.slots[inventory.selectedSlot] = null;
        
    }

    public void useItem()
    {
        bool destroyedUponUse = true;

        if(type == "food" || type == "drink" || type == "healing")
        {
            if(playerScript.hunger + hungerRestore <= playerScript.maxHunger)
            {
                playerScript.hunger += hungerRestore;
            }else
            {
                playerScript.hunger = playerScript.maxHunger;
            }

            if(playerScript.thirst + thirstRestore <= playerScript.maxThirst)
            {
                playerScript.thirst += thirstRestore;
            }else
            {
                playerScript.thirst = playerScript.maxThirst;
            }

            if(playerScript.health + healthRestore <= playerScript.maxHealth)
            {
                playerScript.health += healthRestore;
            }else
            {
                playerScript.health = playerScript.maxHealth;
            }
            
        }
        else if(type == "fuel"|| type == "coolant"||type == "repairItem"||type == "CoolantUpgrade"||type == "EngineUpgrade")
        {
            GameObject vehicle = GameObject.FindWithTag("Vehicle");
            Vehicle vehicleScript = vehicle.GetComponent<Vehicle>();
            EngineScript engineScript = vehicle.GetComponent<EngineScript>();
            if(!Vehicle.inVehicle && vehicleScript.transform.position.x <= 10 && !Player.insideBuilding)
            {
                if(type == "fuel")
                {
                    Vehicle.fuel += hungerRestore;
                }else if(type == "coolant")
                {
                    if(engineScript.coolant + hungerRestore > EngineScript.maxCoolant)
                    {
                        engineScript.coolant += EngineScript.maxCoolant;
                    }else
                    {
                        engineScript.coolant += hungerRestore;
                    }
                    
                }else if(type == "CoolantUpgrade")
                {
                    engineScript.coolingEfficiency += 0.02f;
                }else if(type == "EngineUpgrade")
                {
                    Vehicle.gearIncrement += hungerRestore;
                    
                    Vehicle.vehicleMaxSpeed += Vehicle.gearIncrement*Vehicle.maxGears;
                    Vehicle.hardVehicleMaxSpeed = Vehicle.vehicleMaxSpeed;
                }
            }else
            {
                return;
            }
        }
        else if(type == "weapon")
        {
            destroyedUponUse = false;
            GameObject gun = GameObject.FindWithTag("Gun");
            gunScript gunInfo = gun.GetComponent<gunScript>(); 
            if(gunInfo.maxAmmo >= gunInfo.magazineSize)
            {
                gunInfo.maxAmmo -= gunInfo.magazineSize-gunInfo.ammo;
                gunInfo.ammo = gunInfo.magazineSize;
            }else
            {
                if(gunInfo.maxAmmo >= (gunInfo.magazineSize-gunInfo.ammo))
                {
                    int ammoChange = gunInfo.magazineSize-gunInfo.ammo;
                    gunInfo.ammo += ammoChange;
                    gunInfo.maxAmmo -= ammoChange;
                }
                
            }
        }
        else if(type == "ammo")
        {
            GameObject gun = GameObject.FindWithTag("Gun");
            gunScript gunInfo = gun.GetComponent<gunScript>(); 
            gunInfo.maxAmmo += hungerRestore;
        }else if(type == "WeaponUpgrade")
        {
            GameObject gun = GameObject.FindWithTag("Gun");
            gunScript gunInfo = gun.GetComponent<gunScript>(); 
            if(gunInfo.fireRate > 0.25)
            {
                gunInfo.fireRate -= 0.05f;
                
            }
            if(gunInfo.magazineSize < 20)
            {
                gunInfo.magazineSize += 1;
            }
            if(gunInfo.damage <30)
            {
                gunInfo.damage += 2;
            }
        }else if(type == "HealthUpgrade")
        {
            playerScript.maxHealth += 25;
        }
        if (destroyedUponUse)
        {
            playerScript.isHoldingObject = false;
            Destroy(gameObject);
        }
            
    }

    private void highlightAnim()
    {
        highLightAnimObject.enabled = true;
    }

    private void hideHighlightAnim()
    {
        highLightAnimObject.enabled = false;
    }

}
