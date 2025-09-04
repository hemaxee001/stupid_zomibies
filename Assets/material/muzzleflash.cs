using UnityEngine;

public class muzzleflash : MonoBehaviour
{
    public Transform firePoint;
    public ParticleSystem muzzleFlash;

    public static muzzleflash Instance;

    private void Awake()
    {
        Instance = this; // Singleton instance
    }

    void Update()
    {
          Fire();
    }
    public void Fire()
    { 
        muzzleFlash.Play();

        // You can add bullet shooting here
    }
}
