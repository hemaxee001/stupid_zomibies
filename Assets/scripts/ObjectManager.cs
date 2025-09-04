using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public int heavyMass = 0;
    public int lightMass = 0;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {


        
    }
    public void SetMass(int massType)
    {
        if (massType == heavyMass)
        {
            rb.mass = 10f; // Set to heavy mass
        }
        else if (massType == lightMass)
        {
            rb.mass = 1f; // Set to light mass
        }
        else
        {
            Debug.LogWarning("Invalid mass type specified.");
        }
    }
}
