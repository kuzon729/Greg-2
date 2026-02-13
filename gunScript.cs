using UnityEngine;

public class gunScript : MonoBehaviour
{
    public GameObject bulletPrefab;

    public Sprite gunSprite;

    public bool equipped;
    public int damage;
    public int ammo;

    public int magazineSize;
    public int maxAmmo;
    SpriteRenderer renderer;

    private Object objectScript;

    public bool isPlayerMoving;
    public Transform firePoint;
    public float bulletSpeed = 35f;

    public float fireRate = 1f;
    private float nextFire;
    public int dir;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        damage = 20;
        objectScript = GetComponent<Object>();
        ammo = 12;
        maxAmmo = 24;
        magazineSize = 12;
        fireRate = 0.4f;
        equipped = false;
        transform.position = GetComponentInParent<Transform>().position;
        renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = gunSprite;
    }

    // Update is called once per frame
    void Update()
    {
        
        equipped = objectScript.isHeld;

        

        if(objectScript.inInventory)
        {
            objectScript.hideObj();
            // Get the mouse position in world space
            Vector3 cursorWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            
            // Ensure the Z position is correct for a 2D space (e.g., 0)
            cursorWorldPosition.z = 0f; 

            // Calculate the direction from the object to the cursor
            Vector3 direction = (cursorWorldPosition - transform.position).normalized;

            // Calculate the angle using Mathf.Atan2 and convert to degrees
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Apply the rotation around the Z-axis
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        
            
        }else
        {
            transform.rotation = Quaternion.identity;
            objectScript.showObj();
        
            
        }
        
        if (!Vehicle.inVehicle && Input.GetMouseButtonDown(0) && !isPlayerMoving && equipped && Time.time > nextFire && ammo >0)
        {
            GameObject player = GameObject.FindWithTag("Player");
            Animator playerAnim = player.GetComponent<Animator>();
            playerAnim.SetTrigger("Shoot");
            nextFire = Time.time + fireRate;
            shoot();
        }
    }
    void shoot()
    {

        ammo--;

        GameObject bullet = Instantiate(bulletPrefab);

        

        Bullet b = bullet.GetComponent<Bullet>();
        b.speed = bulletSpeed;
        b.damage = damage;
        b.Fire(firePoint.position);
    }


}
