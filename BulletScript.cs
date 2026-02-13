using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 100f;
    public int damage = 25;
    public float lifetime = 1f;

    private Vector3 velocity;

    Vector3 newScale;

    public void Fire(Vector3 position)
    {
        transform.position = position;
        damage = 25;
        lifetime = 1f;
        speed = 150f;
        newScale = transform.localScale;
        Destroy(gameObject, lifetime);
        GameObject player = GameObject.FindWithTag("Player");
        Player playerScript = player.GetComponent<Player>();
        if(!playerScript.facingRight)
        {
            speed *= -1;
        }
        
        
    }

    void Update()
    {
        newScale.x += 10f*Time.deltaTime;
        transform.localScale = newScale;
        transform.position += new Vector3(speed * Time.deltaTime, 0f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<Enemy>().takeDamage(damage); 
            Destroy(gameObject);
        }
    }
}