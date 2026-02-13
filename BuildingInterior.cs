using UnityEngine;

public class BuildingInterior : MonoBehaviour
{

    public Renderer exitSign;
    public Sprite[] objectImages;
    public GameObject insideObjects;

    
    string buildingType;    

    public bool insideThisBuilding;

    float buildingEntranceWidth;

    int numberOfChests;

    int numberOfItemsOnGround;

    int numberOfEnemies;

    bool hasSpecialChest;

    bool executed;

    Vector3 velocity;

    float previousTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void startBuildingInterior(int numberOfEn, int itemsOnGroundNum, int chestNum, bool specialChest, Sprite interiorImage)
    {
        numberOfEnemies = numberOfEn;
        numberOfItemsOnGround = itemsOnGroundNum;
        numberOfChests = chestNum;
        hasSpecialChest = specialChest;
        transform.position = new Vector3(transform.position.x, 200f, 0f);
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = interiorImage;
        insideThisBuilding = false;
        executed = false;

        
    }

    public void highlightExitAnim()
    {
        exitSign.enabled = true;
    }

    public void hideHighlightExitAnim()
    {
        exitSign.enabled = false;
    }

    public void generateItem(Vector3 position)
    {
        GameObject clone = Instantiate(insideObjects);
        string itemType = GetRandomItem();
        string itemCategory = null;
        int thisItemHungerValue = 0;
        int thisItemThirstValue = 0;
        int thisItemHealthValue = 0;
        int spriteIndex = 0;
       switch(itemType)
        {
            case "Chips":         thisItemHungerValue = 20; thisItemThirstValue = -2; spriteIndex = 0; itemCategory = "food"; break;
            case "Chocolate Bar": thisItemHungerValue = 10; thisItemThirstValue = 0; spriteIndex = 1; itemCategory = "food"; break;
            case "Cookies":       thisItemHungerValue = 20; thisItemThirstValue = 0; spriteIndex = 2; itemCategory = "food"; break;
            case "Apple":         thisItemHungerValue = 5; thisItemThirstValue = 5; spriteIndex = 3; itemCategory = "food"; break;
            case "Banana":        thisItemHungerValue = 10; thisItemThirstValue = 0; spriteIndex = 4; itemCategory = "food"; break;
            case "Watermelon":    thisItemHungerValue = 5; thisItemThirstValue = 15; spriteIndex = 5; itemCategory = "food"; break;
            case "Corn":          thisItemHungerValue = 25; thisItemThirstValue = 10; spriteIndex = 6; itemCategory = "food"; break;
            case "Beans":         thisItemHungerValue = 35; spriteIndex = 7; itemCategory = "food"; break;
            case "Spam":          thisItemHungerValue = 60; thisItemThirstValue = -10; spriteIndex = 8; itemCategory = "food"; break;
            case "Bottled Water": thisItemThirstValue = 30; spriteIndex = 9; itemCategory = "drink"; break;
            case "Koke":          thisItemThirstValue = 25; thisItemHungerValue = 5; spriteIndex = 10; itemCategory = "drink"; break;
            case "Energy Drink":  thisItemThirstValue = 40; thisItemHealthValue = 5; spriteIndex = 11; itemCategory = "drink"; break;
            case "Small Ammo":    thisItemHungerValue = 6; spriteIndex = 12; itemCategory = "ammo"; break;
            case "Medium Ammo":   thisItemHungerValue = 12; spriteIndex = 12; itemCategory = "ammo"; break;
            case "Large Ammo":    thisItemHungerValue = 24; spriteIndex = 12; itemCategory = "ammo";break;

            // --- RARE ITEMS (20%) ---
            case "Bandages":      thisItemHealthValue = 20; spriteIndex = 13; itemCategory = "healing";break;
            case "Medkit":        thisItemHealthValue = 100; spriteIndex = 14; itemCategory = "healing"; break;
            case "Small Fuel":    thisItemHungerValue = 1; spriteIndex = 15; itemCategory = "fuel"; break;
            case "Med Fuel":      thisItemHungerValue = 3; spriteIndex = 15; itemCategory = "fuel"; break;
            case "Large Fuel":    thisItemHungerValue = 5; spriteIndex = 15; itemCategory = "fuel"; break;
            case "Small Coolant":    thisItemHungerValue = 2; spriteIndex = 16; itemCategory = "coolant"; break;
            case "Med Coolant":      thisItemHungerValue = 4; spriteIndex = 16; itemCategory = "coolant"; break;
            case "Large Coolant":    thisItemHungerValue = 6; spriteIndex = 16; itemCategory = "coolant"; break;

            // --- EPIC ITEMS (10%) ---

            case "WeaponUpgrade": thisItemHungerValue = 1; spriteIndex = 17; itemCategory = "WeaponUpgrade"; break;
            case "EngineUpgrade": thisItemHungerValue = 2; spriteIndex = 18; itemCategory = "EngineUpgrade"; break;
            case "CoolantUpgrade": thisItemHungerValue = 1; spriteIndex = 19; itemCategory = "CoolantUpgrade"; break;
        }
        clone.GetComponent<Object>().startObject(itemType, itemCategory, thisItemHealthValue, thisItemHungerValue, thisItemThirstValue, position, objectImages[spriteIndex], 187f);
    }

   public string GetRandomItem()
    {
        float mainRoll = Random.Range(0f, 100f);

        // --- COMMON (60%) ---
        if (mainRoll < 60f) 
        {
            float subRoll = Random.Range(0f, 100f);
            if (subRoll < 33f) return GetCommonFood();
            if (subRoll < 66f) return GetCommonDrink();
            return GetCommonAmmo();
        }
        // --- RARE (30%) ---
        else if (mainRoll < 90f) 
        {
            float subRoll = Random.Range(0f, 100f);
            if (subRoll < 30f) return GetRareHealing();
            if (subRoll < 65f) return GetRareFuel(); 
            return GetRareCoolant();
        }
        // --- EPIC (10%) ---
        else 
        {
            return GetEpicItem();
        }
    
    }
    string GetRareFuel() {
        float r = Random.Range(0f, 100f);
        if (r < 60f) return "Small Fuel";
        if (r < 90f) return "Med Fuel";
        return "Large Fuel";
    }

    string GetRareCoolant() {
        float r = Random.Range(0f, 100f);
        if (r < 60f) return "Small Coolant";
        if (r < 90f) return "Med Coolant";
        return "Large Coolant";
    }

    string GetCommonFood()
    {
        float qualityRoll = Random.Range(0f, 100f);

        // Quality 1 - Packaged Foods (60%)
        if (qualityRoll < 30f)
        {
            float itemRoll = Random.Range(0f, 100f);
            if (itemRoll < 33f) return "Chips";
            if (itemRoll < 66f) return "Chocolate Bar";
            return "Cookies";
        }
        // Quality 2 - Fruit (30%)
        else if (qualityRoll < 70f) // 60 + 30
        {
            float itemRoll = Random.Range(0f, 100f);
            if (itemRoll < 33f) return "Apple";
            if (itemRoll < 66f) return "Banana";
            return "Watermelon";
        }
        // Quality 3 - Canned Food (10%)
        else
        {
            float itemRoll = Random.Range(0f, 100f);
            if (itemRoll < 33f) return "Corn";
            if (itemRoll < 66f) return "Beans";
            return "Spam";
        }
    }
    string GetCommonDrink() {
        float r = Random.Range(0f, 100f);
        if (r < 60f) return "Bottled Water";
        if (r < 90f) return "Koke";
        return "Energy Drink";
    }

    string GetCommonAmmo() {
        float r = Random.Range(0f, 100f);
        if (r < 60f) return "Small Ammo";
        if (r < 90f) return "Medium Ammo";
        return "Large Ammo";
    }

    string GetRareHealing() {
        float r = Random.Range(0f, 100f);
        if (r < 75f) return "Bandages";
        return "Medkit";
    }
    string GetEpicItem() {
        float r = Random.Range(0f, 100f);
        if (r < 33f) return "EngineUpgrade";
        if (r < 66f) return "CoolantUpgrade";
        return "WeaponUpgrade";
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(insideThisBuilding && !executed)
        {
            for(int i = 0; i < numberOfItemsOnGround; i++)
            {
                Vector3 spawnPos = new Vector3(20*(i+1) - Random.Range(10, 40), -10f, 0f) + transform.position;
                
                generateItem(spawnPos);
                
            }
            for(int i =0; i < numberOfEnemies; i++)
            {
                Vector3 spawnPos = new Vector3(20*(i+1) - Random.Range(10, 40), -10f, 0f) + transform.position;
                GameObject enemySpawner = GameObject.FindWithTag("EnemySpawner");
                enemySpawner.GetComponent<EnemySpawnerScript>().spawnEnemy(spawnPos, Random.Range(1, 4), true);
            }
            executed = true;
        }

        
    }
    public void offSet(float x)
    {
        transform.position -= new Vector3(x,0,0);
    }
}
