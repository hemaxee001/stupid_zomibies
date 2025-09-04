using UnityEngine;

public class LectureGun : MonoBehaviour
{
    public GameObject target, bulletPrefab;
    public Transform gunPoint;
    //bool isGameStart = false;
    public float speed;

    void Start()
    {
        target.SetActive(false);
        //isGameStart = false;
        Debug.Log("Game Initialized");
    }
    void Update()
    {
        //if (!isGameStart) return; // If the game hasn't started, do nothing

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0; // Set z to 0 since we're in 2D space
                             // var target = gameObject.transform.GetChild(1); 
        if (Input.GetMouseButtonDown(0))
        {
            print("start drag");
            target.SetActive(true); // Activate the target when shooting
        }
        if (Input.GetMouseButton(0))
        {
            print("dragging");
            target.transform.position = mousePosition; // Update position while dragging

            var offset = mousePosition - transform.position;
            var angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0,0, angle);

        }
        if (Input.GetMouseButtonUp(0))
        {
            print("end drag");
            target.SetActive(false); // Activate the target when shooting

            var offset = mousePosition - transform.position;
            var angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
            shoot(angle);

        }
    }

    private void shoot(float angle)
    {
        GameObject bullet = Instantiate(bulletPrefab, gunPoint.position, Quaternion.Euler(0,0, angle + 90));
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        var pos = Camera.main.WorldToScreenPoint(transform.position);
        var offset = Input.mousePosition - pos;

        rb.AddForce(offset.normalized * (speed * 100));
    }

}

