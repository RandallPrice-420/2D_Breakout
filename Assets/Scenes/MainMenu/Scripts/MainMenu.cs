using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    // --------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   PlayGame()
    //   QuitGame()
    //   Start()
    // --------------------------------------------------------------

    #region .  PlayGame()  .
    // --------------------------------------------------------------
    //  Method.......:  PlayGame()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    public void PlayGame()
    {
        SceneManager.LoadScene("Scene_Game");

    }   // PlayGame()
    #endregion


    #region .  QuitGame()  .
    // --------------------------------------------------------------
    //  Method.......:  QuitGame()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    public void QuitGame()
    {
        Application.Quit();

    }   // QuitGame()
    #endregion


    #region .  Start()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Start()
    //  Description..:  Start is called before the first frame update.
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Start()
    {
        SceneInfo.IsMainMenuCalled = true;

    }   // Start()
    #endregion


}   // class MainMenu
