using UnityEngine;

public class Building : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void startBuilding(int numberOfEnemies, int itemsOnGroundNum, int chestNum, bool specialChest, float positionX, Sprite insideImage, Sprite OutsideImage)
    {
        transform.position = new Vector3(positionX, 0f, 0f);
        BuildingInterior intScript = GetComponentInChildren<BuildingInterior>();
        BuildingExterior extScript = GetComponentInChildren<BuildingExterior>();
        extScript.startBuildingExterior(OutsideImage);
        intScript.startBuildingInterior(numberOfEnemies, itemsOnGroundNum, chestNum, specialChest, insideImage);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
