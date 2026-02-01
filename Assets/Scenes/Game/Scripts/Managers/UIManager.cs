using UnityEngine;
using TMPro;


public class UIManager : MonoBehaviour
{
    // --------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   TMP_BlocksValue
    //   TMP_InitialBlocksValue
    //   TMP_LevelValue
    //   TMP_LivesValue
    //   TMP_ScoreValue
    // --------------------------------------------------------------

    #region .  Public Variables  .

    public int Score { get; set; }

    public TMP_Text TMP_BlocksValue;
    public TMP_Text TMP_InitialBlocksValue;
    public TMP_Text TMP_LevelValue;
    public TMP_Text TMP_LivesValue;
    public TMP_Text TMP_ScoreValue;

    #endregion



    // --------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   OnBrickDestruction()
    //   OnDisable()
    //   OnEnable()
    //   OnLevelLoaded()
    //   OnLiveLost()
    //   Start()
    //   UpdateBlocksValue()
    //   UpdateInitialBlocksValue()
    //   UpdateLevelValue()
    //   UpdateLivesValue()
    //   UpdateScoreValue()
    // --------------------------------------------------------------

    #region .  OnBrickDestruction()  .
    // --------------------------------------------------------------
    //  Method.......:  OnBrickDestruction()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void OnBrickDestruction(Brick obj)
    {
        this.UpdateBlocksValue();
        this.UpdateScoreValue(10);

    }   // OnBrickDestruction()
    #endregion


    #region .  OnDisable()  .
    // --------------------------------------------------------------
    //  Method.......:  OnDisable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void OnDisable()
    {
        Brick        .OnBrickDestruction -= OnBrickDestruction;
        BricksManager.OnLevelLoaded      -= OnLevelLoaded;
        GameManager  .LiveLost           -= OnLiveLost;

    }   // OnDisable()
    #endregion


    #region .  OnEnable()  .
    // --------------------------------------------------------------
    //  Method.......:  OnEnable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void OnEnable()
    {
        Brick        .OnBrickDestruction += OnBrickDestruction;
        BricksManager.OnLevelLoaded      += OnLevelLoaded;
        GameManager  .LiveLost           += OnLiveLost;

    }   // OnEnable()
    #endregion


    #region .  OnLevelLoaded()  .
    // --------------------------------------------------------------
    //  Method.......:  OnLevelLoaded()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void OnLevelLoaded(int level)
    {
        this.UpdateLevelValue(level);
        this.UpdateBlocksValue();
        this.UpdateInitialBlocksValue();

        //this.UpdateScoreValue(0);

    }   // OnLevelLoaded()
    #endregion


    #region .  OnLiveLost()  .
    // --------------------------------------------------------------
    //  Method.......:  OnLiveLost()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void OnLiveLost(int remainingLives)
    {
        this.UpdateLivesValue(remainingLives);

    }   // OnLiveLost()
    #endregion


    #region .  Start()  .
    // --------------------------------------------------------------
    //  Method.......:  Start()
    //  Description..:  Start is called before the first frame update.
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void Start()
    {
        this.OnLiveLost(GameManager.Instance.AvailableLives);

    }   // Start()
    #endregion


    #region .  UpdateBlocksValue()  .
    // --------------------------------------------------------------
    //  Method.......:  UpdateBlocksValue()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void UpdateBlocksValue()
    {
        this.TMP_BlocksValue.text = $"{BricksManager.Instance.RemainingBricks.Count}";

    }   // UpdateBlocksValue()
    #endregion


    #region .  UpdateInitialBlocksValue()  .
    // --------------------------------------------------------------
    //  Method.......:  UpdateInitialBlocksValue()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void UpdateInitialBlocksValue()
    {
        this.TMP_InitialBlocksValue.text = $"{BricksManager.Instance.InitialBricksCount}";

    }   // UpdateInitialBlocksValue()
    #endregion


    #region .  UpdateLevelValue()  .
    // --------------------------------------------------------------
    //  Method.......:  UpdateLevelValue()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void UpdateLevelValue(int level)
    {
        this.TMP_LevelValue.text = level.ToString();

    }   // UpdateLevelValue()
    #endregion


    #region .  UpdateLivesValue()  .
    // --------------------------------------------------------------
    //  Method.......:  UpdateLivesValue()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void UpdateLivesValue(int remainingLives)
    {
        this.TMP_LivesValue.text = remainingLives.ToString();

    }   // UpdateLivesValue()
    #endregion


    #region .  UpdateScoreValue()  .
    // --------------------------------------------------------------
    //  Method.......:  UpdateScoreValue()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void UpdateScoreValue(int increment)
    {
        this.Score              += increment;
        this.TMP_ScoreValue.text = this.Score.ToString();

    }   // UpdateScoreValue()
    #endregion


}   // class UIManager
