using UnityEngine;

public class EnemySpawnerScript : MonoBehaviour
{

    public GameObject GregZombie;
    public GameObject ManZombie;
    public GameObject WomanZombie;
    private Tracker trackerScript;
    
    public static Vector3 spawnPosition;
    public static Vector3 realSpawnPosition;

    private int distanceCounter;
    private int distanceIncrement;
    private int previousDistanceCounter; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPosition = new Vector3(150, 0, 0);
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();

    }


    public void spawnEnemy(Vector3 position, int enemyType, bool inBuilding) {
        Debug.Log("spawned");
        GameObject clone = null;
        if(enemyType == 1)
        {
            clone = Instantiate(GregZombie);
        }else if(enemyType == 2)
        {
            clone = Instantiate(ManZombie);
        }else if(enemyType == 3)
        {
            clone = Instantiate(WomanZombie);
        }else
        {
            clone = Instantiate(ManZombie);
        }
        
        Enemy script = clone.GetComponent<Enemy>();
        script.startEnemy(position, inBuilding);
        
    }

    void Update()
    {


    }
}
