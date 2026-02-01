using System.Collections.Generic;
using UnityEngine;


public class BallsManager : Singleton<BallsManager>
{
    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   Balls
    //   InitialBallSpeed
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public List<Ball> Balls { get; set; }

    public float InitialBallSpeed = 250.0f;

    #endregion



    // -------------------------------------------------------------------------
    // Private SerializeFields:
    // ------------------------
    //   _ballPrefab
    // -------------------------------------------------------------------------

    #region .  SerializeFields  .

    [SerializeField] private Ball _ballPrefab;

    #endregion



    // -------------------------------------------------------------------------
    // Private Variables:
    // ------------------
    //   _initialBall
    //   _initialBallRb
    // -------------------------------------------------------------------------

    #region .  Private Variables  .

    private Ball        _initialBall;
    private Rigidbody2D _initialBallRb;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   ClearBalls()
    //   ResetBalls()
    //   SpawnBalls()
    // -------------------------------------------------------------------------

    #region .  ClearBalls()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ClearBalls()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------------------
    public void ClearBalls()
    {
        foreach (var ball in this.Balls)
        {
            if (ball != null)
            {
                Destroy(ball.gameObject);
            }
        }

    }   // ClearBalls()
    #endregion


    #region .  ResetBalls()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ResetBalls()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------------------
    public void ResetBalls()
    {
        this.ClearBalls();
        this.InitializeBall();

    }   // ResetBalls()
    #endregion


    #region .  SpawnBalls()  .
    // -------------------------------------------------------------------------
    //  Method.......:  SpawnBalls()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------------------
    public void SpawnBalls(Vector3 position, int count, bool isLightningBall)
    {
        for (int i = 0; i < count; i++)
        {
            Ball spawnedBall = Instantiate(this._ballPrefab, position, Quaternion.identity) as Ball;

            if (isLightningBall)
            {
                spawnedBall.StartLightningBall();
            }

            Rigidbody2D spawnedBallRb = spawnedBall.GetComponent<Rigidbody2D>();
            spawnedBallRb.isKinematic = false;
            spawnedBallRb.AddForce(new Vector2(0, this.InitialBallSpeed));

            this.Balls.Add(spawnedBall);
        }

    }   // SpawnBalls()
    #endregion



    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   InitializeBall()
    //   Start()
    //   Update()
    // -------------------------------------------------------------------------

    #region .  InitializeBall()  .
    // -------------------------------------------------------------------------
    //  Method.......:  InitializeBall()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void InitializeBall()
    {
        Vector3 paddlePosition   = Paddle.Instance.gameObject.transform.position;
        Vector3 startingPosition = new(paddlePosition.x, paddlePosition.y + 0.27f, 0f);

        this._initialBall   = Instantiate(this._ballPrefab, startingPosition, Quaternion.identity);
        this._initialBallRb = this._initialBall.GetComponent<Rigidbody2D>();

        this.Balls = new List<Ball> { this._initialBall };

        this._initialBall.IsLightningBall = false;

    }   // InitializeBall()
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
        InitializeBall();

    }   // Start()
    #endregion


    #region .  Update()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Update()
    //  Description..:  Update is called once per frame
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Update()
    {
        if (!GameManager.Instance.IsGameStarted)
        {
            // Align Ball position to center of Paddle.
            Vector3 paddlePosition = Paddle.Instance.gameObject.transform.position;
            Vector3 ballPosition   = new(paddlePosition.x, paddlePosition.y + 0.27f, 0f);

            this._initialBall.transform.position = ballPosition;

            // Start the Ball on left mouse click.
            if (Input.GetMouseButtonDown(0))
            {
                this._initialBallRb.isKinematic = false;
                this._initialBallRb.AddForce(new Vector2(0f, this.InitialBallSpeed));

                GameManager.Instance.IsGameStarted = true;
            }
        }

    }   // Update()
        #endregion


    }   // class BallsManager
