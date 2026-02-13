using UnityEngine;
using System.Threading.Tasks;

public class Enemy : MonoBehaviour
{
    public int health;
    public int damage;
    public int speed;

    public int attackRate;
    public Vector3 position;
    public Vector3 velocity;
    private Movement enemyMovement; 
    private Animator anim;

    public GameObject fleshObject;
    public Sprite itemDropImage;

    private bool inBuilding;
    private float previousAttackTime;

    private bool previouslyFacingRight;
    private bool facingRight;

    private bool dead;

    private Player playerScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        previouslyFacingRight = false;
        facingRight = false;
        GameObject player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();
        dead = false;
    }

    public async void Attack() {
        anim.SetTrigger("Attack");
        await Task.Delay(500); 
        if(position.x <= 7)
        {
            
            playerScript.takeDamage(damage);
        }
    }

    public void takeDamage(int dmg)
    {
        Debug.Log("hit");
        health -= dmg;
    }

    public void startEnemy(Vector3 pos, bool insideBuilding) {
        velocity.x = 0;
        inBuilding = insideBuilding;
        enemyMovement = GetComponent<Movement>();
        enemyMovement.moveObject(pos);
    }

    async void die()
    {   
        BoxCollider2D myCollider = GetComponent<BoxCollider2D>();
        myCollider.enabled = false;
        anim.SetTrigger("Death");
        if(Random.Range(1,20) == 10)
        {
            GameObject clone = Instantiate(fleshObject);
            float yPos = Player.insideBuilding ? 187f : -14f;
            clone.GetComponent<Object>().startObject("fleshBlob", "HealthUpgrade", 0, 0, 0, transform.position, itemDropImage, yPos);
        }
        await Task.Delay(2000);
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {   
        if(health <= 0) {
            if(!dead)
            {
                die();
                dead = true;
            }
            
        }else if(Player.insideBuilding == inBuilding)
        {
            position = enemyMovement.transform.position;
            if(Mathf.Abs(position.x) < 75 && Mathf.Abs(position.x) >= 5) {
                if(position.x < 0) {
                    velocity.x = speed;
                    facingRight = true;
                    
                }else {
                    velocity.x = -speed;
                    facingRight = false;
                    
                }
                transform.position += new Vector3(velocity.x*Time.deltaTime,velocity.y*Time.deltaTime,0);
                position += new Vector3(velocity.x*Time.deltaTime,velocity.y*Time.deltaTime,0);
            }
            
            
            if(Mathf.Abs(position.x) < 6) {
                
                if(Time.time > previousAttackTime+attackRate)
                {
                    previousAttackTime = Time.time;
                    Attack();
                }
                
            }

            if (facingRight != previouslyFacingRight)
            {
                previouslyFacingRight = facingRight;
                Vector3 theScale = transform.localScale;
                theScale.x *= -1;
                transform.localScale = theScale;
                
            }
        }
        
        
    }
}
