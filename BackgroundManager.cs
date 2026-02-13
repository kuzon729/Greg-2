using UnityEngine;

public class BackgroundManager : MonoBehaviour
{


    public GameObject canvas;

    public float Offset;

    private int PreviousBgChange;

    private Player playerScript;

    public Sprite[] bgImages;
    

    public Sprite[] Stage1BgLoopImages;
    public Sprite[] Stage2BgLoopImages;
    public Sprite[] Stage3BgLoopImages;
    public GameObject[] backGroundPieces;
    private Tracker trackerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();

        backGroundPieces[0].transform.position = new Vector3(-95.5f, 0, 0);
        backGroundPieces[1].transform.position = new Vector3(24.5f, 0, 0);
        backGroundPieces[2].transform.position = new Vector3(144.5f, 0, 0);
        GameObject tracker = GameObject.FindWithTag("Tracker");
        trackerScript = tracker.GetComponent<Tracker>();
        GameObject Vehicle = GameObject.FindWithTag("Vehicle");
        EngineScript engineScript = Vehicle.GetComponent<EngineScript>();
        engineScript.ambientTemp = 20;
    }

    public void reset()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        float baseX = 24.5f;
        float seg = 120f;
        float currentX = trackerScript.worldScrollX;

        if (currentX < 84.5f)
        {
            SetBG(bgImages[0], bgImages[1], bgImages[2]);
            if(!Player.insideBuilding)
                playerScript.changeGregColor(189,213,219,255);
        }
        else if (currentX < 144.5f)
        {
            SetBG(bgImages[3], bgImages[1], bgImages[2]);
            if(!Player.insideBuilding)
                playerScript.changeGregColor(255,255,255,255);
        }
        else if (currentX < 204.5f)
        {
            SetBG(bgImages[3], bgImages[4], bgImages[2]);
        }
        else if (currentX < 264.5f)
        {
            SetBG(bgImages[3], bgImages[4], bgImages[2]);
        }
        else if (currentX < 324.5f)
        {
            SetBG(bgImages[3], bgImages[4], bgImages[5]);
        }
        else if (currentX < 384.5f)
        {
            SetBG(bgImages[3], bgImages[4], bgImages[5]);
        }
        else if (currentX < 444.5f)
        {
            SetBG(bgImages[6], bgImages[4], bgImages[5]);
        }
        else if (currentX < 504.5f)
        {
            SetBG(bgImages[6], bgImages[4], bgImages[5]);
        }
        else if (currentX < baseX + seg * 83)
        {
            SetBGLoop(1);
        }
        else if (currentX < baseX + seg * 84)
        {
            SetBG(bgImages[6], bgImages[7], bgImages[6]);
        }
        else if (currentX < baseX + seg * 85)
        {
            SetBG(bgImages[6], bgImages[7], bgImages[8]);
        }
        else if (currentX < baseX + seg * 86)
        {
            EngineAmbient(20);
            SetBG(bgImages[9], bgImages[7], bgImages[8]);
        }
        else if (currentX < baseX + seg * 87)
        {
            
            EngineAmbient(30);
            SetBG(bgImages[9], Stage2BgLoopImages[1], Stage2BgLoopImages[2]);
        }
        else if (currentX < baseX + seg * 163)
        {
            
            SetBGLoop(2);
        }
        else if (currentX < baseX + seg * 164)
        {
            SetBG(bgImages[10], Stage2BgLoopImages[2], Stage2BgLoopImages[1]);
        }
        else if (currentX < baseX + seg * 165)
        {
            SetBG(bgImages[10], bgImages[8], Stage2BgLoopImages[1]);
        }
        else if (currentX < baseX + seg * 166)
        {   
            EngineAmbient(30);
            SetBG(bgImages[10], bgImages[8], bgImages[11]); 
        }
        else if (currentX < baseX + seg * 167)
        {
            
            EngineAmbient(12);
            SetBG(Stage3BgLoopImages[1], Stage3BgLoopImages[1], bgImages[11]);
        }
        else if (currentX < baseX + seg * 243)
        {
            SetBGLoop(3);
        }
        else if (currentX < baseX + seg * 244)
        {
            DisableLoop();
            backGroundPieces[0].GetComponent<SpriteRenderer>().sprite = Stage3BgLoopImages[1];
            backGroundPieces[1].GetComponent<SpriteRenderer>().sprite = Stage3BgLoopImages[0];
            backGroundPieces[2].GetComponent<SpriteRenderer>().sprite = bgImages[12];
        }else if (currentX < baseX + seg * 245)
        {
            DisableLoop();
            backGroundPieces[0].GetComponent<SpriteRenderer>().sprite = bgImages[8];
            backGroundPieces[1].GetComponent<SpriteRenderer>().sprite = bgImages[8];
            backGroundPieces[2].GetComponent<SpriteRenderer>().sprite = bgImages[12];
            
        }else if (currentX < baseX + seg * 246)
        {
            DisableLoop();
            SetBG(bgImages[8], bgImages[8],bgImages[8]); 
        }
        else
        {
            endGame();
        }

        
    }

    void endGame()
    {
        canvas.GetComponent<UIManager>().endMessage();

    }
    void SetBG(Sprite a, Sprite b, Sprite c)
    {
        DisableLoop();
        backGroundPieces[0].GetComponent<SpriteRenderer>().sprite = a;
        backGroundPieces[1].GetComponent<SpriteRenderer>().sprite = b;
        backGroundPieces[2].GetComponent<SpriteRenderer>().sprite = c;
    }

    void SetBGLoop(int biome)
    {
        for(int i=0;i<3;i++)
        {
            var bg = backGroundPieces[i].GetComponent<BackgroundPiece>();
            bg.LoopingBackground = true;
            bg.biome = biome;
        }
    }

    void DisableLoop()
    {
        for(int i=0;i<3;i++)
            backGroundPieces[i].GetComponent<BackgroundPiece>().LoopingBackground = false;
    }

    void EngineAmbient(float temp)
    {
        GameObject vehicle = GameObject.FindWithTag("Vehicle");
        vehicle.GetComponent<EngineScript>().ambientTemp = temp;
    }

}




