using UnityEngine;

public class screenManager : MonoBehaviour
{
    public GameObject homeScreen;
    public static screenManager Instance;
    private void Awake()
    {
            Instance = this; // Ensure there's only one instance of screenManager
    }
    public void home()
    { 
        homeScreen.SetActive(true); // Hide the home screen
       // gameScreen.SetActive(false); // Show the game screen
        Debug.Log("Game Started");
        // Add any additional logic to initialize the game here
    }
   //public void Game()
   // {

   //     homeScreen.SetActive(false); // Hide the home screen
   //     gameScreen.SetActive(true); // Show the game screen
   // }
    //public void Over()
    //{
    //    homeScreen.SetActive(false); // Hide the home screen
    //    gameScreen.SetActive(true); // Hide the game screen
    //    gameOver.SetActive(true); // Show the game over screen

    //}
    //public void win()
    //{
    //    homeScreen.SetActive(false); // Hide the home screen
    //    gameOver.SetActive(false);
    //    gameScreen.SetActive(true); // Hide the game screen
    //    WinScreen.SetActive(true); // Show the win screen
    //    Debug.Log("You Win!");
    //}
    public void OnPlayButtonClicked()
    {
      UnityEngine.SceneManagement.SceneManager.LoadScene("level-1");   
        //GunShoot.Instance.isGameShoot = true;
       
        //WinScreen.SetActive(false);
       // GunShoot.Instance.inputDelayTimer = 0.2f; // Reset the game over state
    }
   
   
    


}
