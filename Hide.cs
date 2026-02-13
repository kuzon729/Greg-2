using UnityEngine;

public class Hide : MonoBehaviour
{

    private Renderer objectRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectRenderer = GetComponent<SpriteRenderer>();
        objectRenderer.enabled = false;
        transform.position = new Vector3(-100000, 0, 0);
        
    }

    // Update is called once per frame
    void Update()
    {
    }
}
