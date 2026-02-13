using UnityEngine;

public class CameraManager : MonoBehaviour
{
    float buildingCamY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        buildingCamY = 200;
        transform.position = new Vector3(0,0,-1);
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.insideBuilding)
        {
            transform.position = new Vector3(transform.position.x, buildingCamY, transform.position.z);
        }else
        {
            transform.position = new Vector3(0, 0, transform.position.z);
        }
    }


}
