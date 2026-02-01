using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class BricksManager : Singleton<BricksManager>
{
    // -------------------------------------------------------------------------
    // Public Events:
    // --------------
    //   OnLevelLoaded
    // -------------------------------------------------------------------------

    #region .  LevelLoaded  .

    public static event Action<int> OnLevelLoaded = delegate { };

    #endregion



    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   BrickColors
    //   BrickPrefab
    //   CurrentLevel
    //   Sprites
    //   InitialBricksCount
    //   LevelsData
    //   RemainingBricks
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public Color[]      BrickColors;
    public Brick        BrickPrefab;
    public int          CurrentLevel;
    public Sprite[]     Sprites;

    public int          InitialBricksCount { get; set; }
    public List<int[,]> LevelsData         { get; set; }
    public List<Brick>  RemainingBricks    { get; set; }

    #endregion



    // -------------------------------------------------------------------------
    // Private Variables:
    // ------------------
    //   _bricksContainer
    //   _maxCols
    //   _maxRows
    //   _initialBrickSpawnPositionX
    //   _initialBrickSpawnPositionY
    //   _shiftAmount
    // -------------------------------------------------------------------------

    #region .  Private Variables  .

    private GameObject     _bricksContainer;
    private readonly int   _maxCols                    = 12;
    private readonly int   _maxRows                    = 17;
    private readonly float _initialBrickSpawnPositionX = -1.96f;
    private readonly float _initialBrickSpawnPositionY =  3.325f;
    private readonly float _shiftAmount                =  0.365f;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   LoadLevel()
    //   LoadNextLevel()
    // -------------------------------------------------------------------------

    #region .  LoadLevel()  .
    // -------------------------------------------------------------------------
    //  Method.......:  LoadLevel()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void LoadLevel(int level)
    {
        this.CurrentLevel = level;

        this.ClearRemainigBricks();
        this.GenerateBricks();

        OnLevelLoaded?.Invoke(level);

    }   // LoadLevel()
    #endregion


    #region .  LoadNextLevel()  .
    // -------------------------------------------------------------------------
    //  Method.......:  LoadNextLevel()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void LoadNextLevel()
    {
        this.CurrentLevel++;

        //CollectablesManager.Instance.ClearAllCollectables();

        if (this.CurrentLevel >= this.LevelsData.Count)
        {
            GameManager.Instance.ShowVictoryPanel();
            this.CurrentLevel = 1;
        }
        else
        {
            this.LoadLevel(this.CurrentLevel);
        }

    }   // LoadNextLevel()
    #endregion



    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   ClearRemainigBricks()
    //   GenerateBricks()
    //   LoadLevelData()
    //   Start()
    // -------------------------------------------------------------------------

    #region .  ClearRemainigBricks()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ClearRemainigBricks()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void ClearRemainigBricks()
    {
        foreach (Brick brick in this.RemainingBricks.ToList())
        {
            if (brick != null)
            {
                Destroy(brick.gameObject);
            }
        }

    }   // ClearRemainigBricks()
    #endregion


    #region .  GenerateBricks()  .
    // -------------------------------------------------------------------------
    //  Method.......:  GenerateBricks()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void GenerateBricks()
    {
        Destroy(this._bricksContainer);

        this._bricksContainer   = new GameObject("bricksContainer");
        int[,] currenrLevelData = this.LevelsData[this.CurrentLevel];
        float  currentSpawnX    = this._initialBrickSpawnPositionX;
        float  currentSpawnY    = this._initialBrickSpawnPositionY;
        float  zShift           = 0.0f;

        for (int row = 0; row < this._maxRows; row++)
        {
            for (int col = 0; col < this._maxCols; col++)
            {
                int brickType = currenrLevelData[row, col];

                if (brickType > 0)
                {
                    Brick newBrick = Instantiate(this.BrickPrefab, new Vector3(currentSpawnX, currentSpawnY, 0.0f - zShift), Quaternion.identity) as Brick;
                    newBrick.InitializeBrick(this._bricksContainer.transform, this.Sprites[brickType - 1], this.BrickColors[brickType - 1], brickType);

                    this.RemainingBricks.Add(newBrick);
                    zShift += 0.0001f;
                }

                currentSpawnX += this._shiftAmount;

                if (col + 1 == this._maxCols)
                {
                    currentSpawnX = this._initialBrickSpawnPositionX;
                }
            }

            currentSpawnY -= this._shiftAmount;
        }

        this.InitialBricksCount = this.RemainingBricks.Count;

    }   // GenerateBricks()
    #endregion


    #region .  LoadLevelData()  .
    // -------------------------------------------------------------------------
    //  Method.......:  LoadLevelData()
    //  Description..:  Load the levels data by parsing the Levels.txt file.
    //  Parameters...:  None
    //  Returns......:  List<int[,]> containing the levels data.
    // -------------------------------------------------------------------------
    private List<int[,]> LoadLevelData()
    {
        int          currentRow   = 0;
        int[,]       currentLevel = new int[this._maxRows, this._maxCols];
        List<int[,]> levelsData   = new();
        TextAsset    text         = Resources.Load("Levels") as TextAsset;
        string[]     rows         = text.text.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

        for (int row = 0; row < rows.Length; row++)
        {
            string line = rows[row];

            if (line.IndexOf("--") == -1)
            {
                string[] bricks = line.Split(',', StringSplitOptions.RemoveEmptyEntries);

                for (int col = 0; col < this._maxCols; col++)
                {
                    currentLevel[currentRow, col] = int.Parse(bricks[col]);
                }

                currentRow++;
            }
            else
            {
                levelsData.Add(currentLevel);

                currentRow   = 0;
                currentLevel = new int[this._maxRows, this._maxCols];
            }
        }

        return levelsData;

    }   // LoadLevelData()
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
        this.RemainingBricks = new List<Brick>();
        this.LevelsData      = this.LoadLevelData();

        this.LoadLevel(1);

    }   // Start()
    #endregion


}   // class BricksManager
