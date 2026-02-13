using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public GameObject Building;

    public Sprite[] interiorImages;
    public Sprite[] exteriorImages;



    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnBuilding(2, 5, 2, false, 285f, interiorImages[1],exteriorImages[0]);

        int numberOfBuildingsTotal = 4*4; //How many buildings there will be
        // Spawn Every Building At The Start with a loop

        for(int i = 1; i <= numberOfBuildingsTotal; i++)
        {   
            
            int numberOfEnemies = Random.Range(2, 8);
            int numberOfItemsOnGround = Random.Range(2, 11);
            int numberOfChests = Random.Range(1, 3);
            int specialChestChance = Random.Range(1, 11);
            bool specialChest = false;
            if(specialChestChance == 5)
            {
                specialChest = true;
                numberOfEnemies +=2;
            }
            int imageIndex;
            if(i <= 4)
            {
                imageIndex = 1;
            }else if( i > 4 && i <= 12)
            {   
                imageIndex = 2;
                numberOfEnemies +=2;
            }else
            {
                numberOfEnemies +=4;
                imageIndex = 3;
            }
            if(i != 4 && i!=5)
            {
                spawnBuilding(numberOfEnemies, numberOfItemsOnGround, numberOfChests, specialChest, i*2500 - Random.Range(250, 1750), interiorImages[imageIndex], exteriorImages[imageIndex]);
            }
            
        }
    }

    public void spawnBuilding(int numberOfEnemies, int numberOfItemsOnGround, int chestNum, bool specialChest, float positionX, Sprite insideImage, Sprite OutsideImage) {
        GameObject clone = Instantiate(Building);
        Building script = clone.GetComponent<Building>();
        script.startBuilding(numberOfEnemies, numberOfItemsOnGround, chestNum, specialChest, positionX, insideImage, OutsideImage);
            
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
