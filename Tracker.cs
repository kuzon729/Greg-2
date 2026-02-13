using UnityEngine;

public class Tracker : MonoBehaviour
{

    private Player playerScript;
    private Movement myMovement;

    public float worldScrollX;

    public float worldScrollVelocityX;

    public float leftBoundary = 0f;

    public float rightBoundary = 50000f;

    public bool AtLeftBoundary;
    public bool AtRightBoundary;

    public bool activelyChecking;

    bool entered = false;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();
        transform.position = new Vector3(-0.001f, 0, 0);
        myMovement = GetComponent<Movement>();
        worldScrollX = -transform.position.x;
        worldScrollVelocityX = 0f;
    }

    void Update()
    {
        if(activelyChecking)
        {
            AtLeftBoundary = worldScrollX <= leftBoundary;
            AtRightBoundary = worldScrollX >= rightBoundary;
        }
        

        if(AtLeftBoundary)
        {
            ClampToLeftBoundary();
        }else if(AtRightBoundary)
        {
            ClampToRightBoundary();
        }

        if(!AtLeftBoundary && !AtRightBoundary)
        {
            worldScrollX = -transform.position.x;
            worldScrollVelocityX = -myMovement.velocity.x;
            
        }
        if(worldScrollX < 0)
        {
            worldScrollX = 0;
        }

        if(!Player.insideBuilding){
            entered = false;
            leftBoundary = 0f;
            rightBoundary = 50000f;
        }

        if(worldScrollX > leftBoundary && worldScrollX < rightBoundary)
        {
            Movement.WorldScrollEnabled = true;
            activelyChecking = true;
        }
        
    }


    
    public void ClampToLeftBoundary()
    {
        worldScrollX = leftBoundary;
    }

    public void ClampToRightBoundary()
    {
        worldScrollX = rightBoundary;
    }
    
}
