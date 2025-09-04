using UnityEngine;

public class StupidZombies : MonoBehaviour
{
    public GameObject startPanel;
     bool isGameStarted = false;

    public static StupidZombies Instance;
    private void Awake()
    {  
         Instance = this;       
    }
    void Start()
    {
        isGameStarted = false;
        //Debug.Log("Game Initialized");
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public void StartGame()
    {
        if (isGameStarted)
        {
            //Debug.Log("Game is already started.");
            return; // Prevent starting the game multiple times
        }
        startPanel.SetActive(false); 
        //Debug.Log("Game Started");
    }
}
