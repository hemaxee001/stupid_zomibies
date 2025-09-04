using UnityEngine;

public class enemy : MonoBehaviour
{


    
    //var clone  = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
    // Sprite s = clone.GetComponentInChildren<Sprite>();          

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            GunShoot.Instance.enemyDestroyed++; // Increment the enemy destroyed count
            print("Enemy destroyed count: " + GunShoot.Instance.enemyDestroyed);
           
            Destroy(gameObject); // Destroy the enemy object
        }
        if(collision.CompareTag("sqaure"))
        {
            GunShoot.Instance.enemyDestroyed++;
            Destroy(gameObject); // Destroy the enemy object
        }
        if (collision.CompareTag("circle"))
        {
            GunShoot.Instance.enemyDestroyed++;
            Destroy(gameObject); // Destroy the enemy object
        }
        
    }
}
