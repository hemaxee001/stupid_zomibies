using UnityEditor.PackageManager;
using UnityEngine;

public class GunShoot : MonoBehaviour
{
    public GameObject target, bulletPrefab;
    public Transform gunPoint;
    public float speed;
    public int countFirePoint = 0;

    public int destroyBulletCount = 0; // Count of bullets destroyed

    public GameObject[] bullets;

    // public GameObject gameOverPanel;

    private bool isGameOver = false;
    public bool isGameShoot = false;
    public float inputDelayTimer = 0f; // Delay after play/reset
    public float inputDelayTime = 0.2f; // How long to wait
    public static GunShoot Instance;


    private bool isGameWon = false;  
    

    public int totalEnemy = 0; // Count of enemies
    public int enemyDestroyed = 0; // Count of enemies destroyed

    public GameObject gameover;
    public GameObject gamewin;

    //public int  = 0;
    //public int maxBullets = 5;

    private void Awake()
    {
        Instance = this;
    }

    //==================================================================Start=============================================================
    void Start()
    {

        totalEnemy = GameObject.FindGameObjectsWithTag("enemy").Length;
        //print("Total Enemies: " + totalEnemy);
        countFirePoint = 0;
        destroyBulletCount = 0;

        
            //isGameOver = false;
            isGameShoot = true;
            isGameOver = true; // Set game over state to true initially
        
        //usedBullets = 0;
        target.SetActive(false);
        //Debug.Log("Game Initialized");
    }
    //==================================================================Update=============================================================
    void Update()
    {
        //print("==================================== ");
        if (!isGameOver || !isGameShoot  || isGameWon) // f t
        {

            return;
        }
        //print("++++++++++++++++++++++");
        if (inputDelayTimer > 0)
        {
            // print("++++++++++++++++++++++");
            inputDelayTimer -= Time.deltaTime;

            return;
        }
        // print("++++++++++++++++++++++");
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        // var target = gameObject.transform.GetChild(1); 
        if (Input.GetMouseButtonDown(0))
        {
            //print("start drag");
            target.SetActive(true);
        }
        if (Input.GetMouseButton(0))
        {
            //print("dragging");
            target.transform.position = mousePosition; // Update position while dragging
            var offset = mousePosition - transform.position;
            var angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        if (Input.GetMouseButtonUp(0))
        {
            //print("end drag");
            target.SetActive(false);
            target.SetActive(false);

            var offset = mousePosition - transform.position;
            var angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
            shoot(angle);


        }
        OnBulletDestroy();
    }
    //==================================================================shoot=============================================================
    private void shoot(float angle)
    {
        if (countFirePoint >= bullets.Length || !isGameOver || isGameWon)
        {
            return;
        }

        GameObject bullet = Instantiate(bulletPrefab, gunPoint.position, Quaternion.Euler(0, 0, angle + 90));

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        var pos = Camera.main.WorldToScreenPoint(transform.position);
        var offset = Input.mousePosition - pos;
        rb.AddForce(offset.normalized * (speed * 100));

        bullets[countFirePoint].SetActive(false);
        countFirePoint++;
        Debug.Log("Bullet Count: " + countFirePoint);
    }
    //==================================================================gameOver=============================================================
    public void gameOver()
    {
        destroyBulletCount++;
        if (destroyBulletCount >= 5 || !isGameOver)
        {
            print("Game Over! No more bullets left. Destroyed bullets: " + destroyBulletCount);
            //screenManager.Instance.Over();
            gameover.SetActive(true);
            //print("Game Over! No more bullets left.");
            isGameOver = true;
        }

    }
    //==================================================================restart=============================================================
    public void restart()
    {
        enemyDestroyed = 0; // Reset enemy destroyed count
        countFirePoint = 0;
        destroyBulletCount = 0;
        isGameOver = true;
        isGameShoot = false;
        inputDelayTimer = inputDelayTime;
        //UnityEngine.SceneManagement.SceneManager.LoadScene("level-1");

        //UnityEngine.SceneManagement.SceneManager.LoadScene("level-2");

        var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        print("currentScene---->" + currentScene);
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene.name);
        //print("SCENCE LOADED:   "+ UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        foreach (var bullet in bullets)
        {
            bullet.SetActive(true);
        }
        gameover.SetActive(false);
        isGameWon = false;
        
    }
    public void OnBulletDestroy()
    {
        if (enemyDestroyed == totalEnemy && !isGameWon )
        {
            print("All enemies destroyed! : " + enemyDestroyed);       
            gamewin.SetActive(true);            
            isGameOver = true;
            isGameWon = true; // Set the game as won
            return;
        }
    }
    public void OnNextLevel()
    {
        //print("isgameOver: " + isGameOver);
        if (isGameOver)
        {
            var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var nextscene = currentScene.buildIndex + 1;
            print("currentScene---->" + currentScene);
            print("nextscene---->" + nextscene);
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextscene);
            gamewin.SetActive(false); // Hide the win screen
            isGameOver = false; // Reset game over state for the next level
            isGameWon = false; // Reset game won state for the next level
        }
    }
}
