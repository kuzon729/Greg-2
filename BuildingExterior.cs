using UnityEngine;

public class BuildingExterior : MonoBehaviour
{

    public SpriteRenderer enterSign;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hideHighlightEntranceAnim();
    }
    
    public void startBuildingExterior(Sprite exteriorImage)
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = exteriorImage;
        transform.position = new Vector3(transform.position.x, 3f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void highlightEntranceAnim()
    {
        enterSign.enabled = true;
    }

    public void hideHighlightEntranceAnim()
    {
        enterSign.enabled = false;
    }
}
