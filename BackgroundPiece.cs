using UnityEngine;

public class BackgroundPiece : MonoBehaviour
{
    public string BackgroundType;
    public float positionX;
    public float distanceToNextSpawn;
    public float yPosition;
    private Tracker trackerScript;

    private BackgroundManager backgroundManagerScript;
    private Movement bgMovement;

    private SpriteRenderer renderer;
    public float pieceWidth = 120f;

    float pallaxMultiplier;

    private float previousPosition;
    private Transform[] pieces;

    public bool LoopingBackground;
    public int biome;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        LoopingBackground = false;
        pieceWidth = 120f;  
        bgMovement = GetComponent<Movement>();
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();
        GameObject backgroundManager = GameObject.FindWithTag("BackgroundManager");
        backgroundManagerScript = backgroundManager.GetComponent<BackgroundManager>();
        distanceToNextSpawn = pieceWidth;
        GameObject[] objs = GameObject.FindGameObjectsWithTag(BackgroundType);
        pieces = new Transform[objs.Length];

        for (int i = 0; i < objs.Length; i++)
        {
            pieces[i] = objs[i].transform;
        }
        
    }

    void LateUpdate()
    {
        float x = transform.position.x;

        if (x <= -pieceWidth * 2f)
        {
            float rightmostX = GetRightmostX();
            transform.position = new Vector3(rightmostX+pieceWidth, transform.position.y, transform.position.z);
            if(LoopingBackground)
            {
                if(biome == 1)
                {
                    renderer.sprite = backgroundManagerScript.Stage1BgLoopImages[Random.Range(0, 5)];
                }else if(biome == 2)
                {
                    renderer.sprite = backgroundManagerScript.Stage2BgLoopImages[Random.Range(0, 4)];
                }else if(biome == 3)
                {
                    renderer.sprite = backgroundManagerScript.Stage3BgLoopImages[Random.Range(0, 4)];
                }
            }
                
            
        }
        if (x >= pieceWidth * 2f)
        {
            float leftmostX = GetLeftmostX();
            transform.position = new Vector3(leftmostX-pieceWidth, transform.position.y, transform.position.z);
            if(LoopingBackground)
            {
                if(biome == 1)
                {
                    renderer.sprite = backgroundManagerScript.Stage1BgLoopImages[Random.Range(0, 5)];
                }else if(biome == 2)
                {
                    renderer.sprite = backgroundManagerScript.Stage2BgLoopImages[Random.Range(0, 4)];
                }else if(biome == 3)
                {
                    renderer.sprite = backgroundManagerScript.Stage3BgLoopImages[Random.Range(0, 4)];
                }
            }
        }
    }

    float GetRightmostX()
    {
        float max = pieces[0].position.x;
        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i].position.x >= max)
            {
                max = pieces[i].position.x;
            } 
        }
        return max;
    }

    float GetLeftmostX()
    {
        float min = pieces[0].position.x;
        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i].position.x <= min) {
                min = pieces[i].position.x;
            }
        }
           
        return min;
    }
}
