using UnityEngine;

public class bulletManager : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 lastVelocity;
    public int countBullet = 0;

    public static bulletManager Instance;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //// Ensure continuous collision to avoid tunneling
        //rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        //rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        //// Make sure bullet never slows down due to friction
        //Collider2D col = GetComponent<Collider2D>();
        //if (col != null)
        //{
        //    PhysicsMaterial2D noFriction = new PhysicsMaterial2D();
        //    noFriction.friction = 0f;
        //    noFriction.bounciness = 0f;
        //    col.sharedMaterial = noFriction;
        //}
    }
    void Update()
    {
        lastVelocity = rb.linearVelocity;
    }
    //void FixedUpdate()
    //{
    //    lastVelocity = rb.linearVelocity;
    //}
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //var lastSpeed = 10;
        var lastSpeed = lastVelocity.magnitude;
        var reflection = Vector2.Reflect(lastVelocity.normalized , collision.contacts[0].normal);
        var angle = Mathf.Atan2(reflection.y, reflection.x) * Mathf.Rad2Deg;
        rb.rotation = angle + 90; // Adjust rotation to match the reflection direction


        // rb.linearVelocity = reflection * lastSpeed;
        rb.linearVelocity = reflection * Mathf.Max(lastSpeed, 0.1f); ;
      
        countBullet++;

        Debug.Log("Bullet Count: " + countBullet);
        if (countBullet >= 9) // Example condition to destroy the bullet 5>=5
        {
            if(GunShoot.Instance.enemyDestroyed < GunShoot.Instance.totalEnemy) //4 < 6
            {
                GunShoot.Instance.gameOver(); // Call the game over method from GunShoot instance
            }
            Destroy(gameObject);
        }
       
    }
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.CompareTag("Enemy"))
    //    {
    //        GunShoot.Instance.enemyDestroyed++;
    //        Destroy(collision.gameObject);
    //        Destroy(gameObject);
    //    }
    //}
    /* if (collision.gameObject.CompareTag("enemy"))
        {
            print("Bullet hit an enemy!");    
            GunShoot.Instance.enemyDestroyed++; // Increment the enemy destroyed count

            print("Enemy destroyed count: " + GunShoot.Instance.enemyDestroyed);
            //GunShoot.Instance.OnEnemyDestroy(); // Increment the destroy bullet count
            //enemy ss = collision.transform.parent.gameObject.GetComponentInChildren<enemy>(); // Get the stick component from the arrow object
            //ss.heavyMass();
            //Destroy(collision.gameObject); // Destroy the enemy object
        }
     */

}
