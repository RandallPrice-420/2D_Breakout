using System;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : Singleton<GameManager>
{
    // -------------------------------------------------------------------------
    // Public Events:
    // --------------
    //   LiveLost
    // -------------------------------------------------------------------------

    #region .  Public Events  .

    public static event Action<int> LiveLost = delegate { };

    #endregion



    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   IsGameStarted
    //   IsMainMenuCalled
    //   Lives
    //   AvailableLives
    //   GameOverPanel
    //   VictoryPanel
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public bool       IsGameStarted    = false;
    public bool       IsMainMenuCalled = false;
    public int        Lives            = 0;
    public int        Score            = 0;
    public int        AvailableLives   = 3;
    public GameObject GameOverPanel;
    public GameObject VictoryPanel;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   RestartGame()
    //   ShowVictoryPanel()
    // -------------------------------------------------------------------------

    #region .  RestartGame()  .
    // -------------------------------------------------------------------------
    //  Method.......:  RestartGame()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void RestartGame()
    {
        SceneManager.LoadScene("Scene_Game");

    } // RestartGame()
    #endregion


    #region .  ShowVictoryPanel()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ShowVictoryPanel()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void ShowVictoryPanel()
    {
        BallsManager.Instance.ResetBalls();

        VictoryPanel.SetActive(true);

    }   // ShowVictoryPanel()
    #endregion



    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   OnBallDeath()
    //   OnBrickDestruction()
    //   OnDisable()
    //   OnEnable()
    //   Start()
    // -------------------------------------------------------------------------

    #region .  OnBallDeath()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnBallDeath()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnBallDeath(bool obj)
    {
        if (BallsManager.Instance.Balls.Count <= 0)
        {
            this.Lives--;

            LiveLost?.Invoke(this.Lives);

            if (this.Lives < 1)
            {
                this.GameOverPanel.SetActive(true);
            }
            else
            {
                BallsManager.Instance.ResetBalls();
                this.IsGameStarted = false;

                // Commented out so reloading the level leaves the remaining
                // brick as they are instead of resetting the original bricks.
                //BricksManager.Instance.LoadLevel(BricksManager.Instance.CurrentLevel);
            }
        }

    }   // OnBallDeath()

    #endregion


    #region .  OnBrickDestruction()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnBrickDestruction()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnBrickDestruction(Brick obj)
    {
        // Are all the bricks destroyed?
        if (BricksManager.Instance.RemainingBricks.Count <= 0)
        {
            BallsManager .Instance.ResetBalls();
            BricksManager.Instance.LoadNextLevel();
            Paddle       .Instance.StopShooting();
        }

    }   // OnBrickDestruction()
    #endregion


    #region .  OnDisable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnDisable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnDisable()
    {
        Ball .BallDeath        -= this.OnBallDeath;
        Brick.OnBrickDestruction -= this.OnBrickDestruction;

    }   // OnDisable()

    #endregion


    #region .  OnEnable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnEnable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnEnable()
    {
        Ball .BallDeath        += this.OnBallDeath;
        Brick.OnBrickDestruction += this.OnBrickDestruction;

    }   // OnEnable()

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
        if (!SceneInfo.IsMainMenuCalled)
        {
            SceneManager.LoadScene("Scene_MainMenu");
            return;
        }

        Screen.SetResolution(540, 960, false);

        this.Lives = this.AvailableLives;

    }   // Start()
    #endregion


}   // class GameManager
