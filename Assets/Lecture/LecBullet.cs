using UnityEngine;

public class LecBullet : MonoBehaviour
{

    Rigidbody2D rb;
    Vector2 lastVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        lastVelocity = rb.linearVelocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var lastSpeed = lastVelocity.magnitude;
        var reflaction = Vector2.Reflect(lastVelocity.normalized, collision.contacts[0].normal); // use new direction 
        var angle = Mathf.Atan2(reflaction.y, reflaction.x) * Mathf.Rad2Deg;
        rb.rotation = angle + 90; // Adjust rotation to match the reflection direction
        rb.linearVelocity = reflaction * lastSpeed;
        print("velocity:  "+ rb.linearVelocity);
    }

}