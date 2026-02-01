using System;
using System.Collections;
using UnityEngine;


public class Ball : MonoBehaviour
{
    // -------------------------------------------------------------------------
    // Public Events:
    // --------------
    //   BallDeath
    //   LigntningBallDisable
    //   LigntningBallEnable
    // -------------------------------------------------------------------------

    #region .  Public Events  .

    public static event Action<bool> BallDeath            = delegate { };
    public static event Action<bool> LightningBallDisable = delegate { };
    public static event Action<bool> LightningBallEnable  = delegate { };

    #endregion



    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   IsLightningBall
    //   LightningBallDuration
    //   LightningBallEffect
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public bool           IsLightningBall { get; set; }
    public float          LightningBallDuration;
    public ParticleSystem LightningBallEffect;

    #endregion



    // -------------------------------------------------------------------------
    // Private Variables:
    // ------------------
    //   _spriteRenderer
    // -------------------------------------------------------------------------

    #region .  Private Variables  .

    private SpriteRenderer _spriteRenderer;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   ClearAllBalls()
    //   Die()
    //   StartLightningBall()
    //   StopLightningBall()
    // -------------------------------------------------------------------------

    #region .  ClearAllBalls()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ClearAllBalls()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void ClearAllBalls()
    {
        foreach (Ball ball in BallsManager.Instance.Balls)
        {
            if (ball != null)
            {
                Destroy(ball.gameObject);
            }
        }

    }   // ClearAllBalls()
    #endregion


    #region .  Die()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Die()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void Die()
    {
        BallDeath?.Invoke(this);
        Destroy(gameObject, 0.25f);

    }   // Die()
    #endregion


    #region .  StartLightningBall()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StartLightningBall()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void StartLightningBall()
    {
        if (!this.IsLightningBall)
        {
            this.IsLightningBall         = true;
            this._spriteRenderer.enabled = false;

            this.LightningBallEffect.gameObject.SetActive(true);
            StartCoroutine(StopLightningBallAfterTime(this.LightningBallDuration));

            LightningBallEnable?.Invoke(this);
        }

    }   // StartLightningBall()
    #endregion


    #region .  StopLightningBall()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StopLightningBall()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void StopLightningBall()
    {
        if (this.IsLightningBall)
        {
            this.IsLightningBall         = false;
            this._spriteRenderer.enabled = true;

            this.LightningBallEffect.gameObject.SetActive(false);

            LightningBallDisable?.Invoke(this);
        }

    }   // StopLightningBall()
    #endregion



    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   Awake()
    //   OnCollisionEnter2D()
    //   StopLightningBallAfterTime()
    // -------------------------------------------------------------------------

    #region .  Awake()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Awake()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Awake()
    {
        this._spriteRenderer = GetComponentInChildren<SpriteRenderer>();

    }   // Awake()
    #endregion


    #region .  OnCollisionEnter2D()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnCollisionEnter2D()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "WallLeft":
                SoundManager.Instance.PlaySound(SoundManager.Sounds.Ball_Hit_Wall_Left);
                break;

            case "WallRight":
                SoundManager.Instance.PlaySound(SoundManager.Sounds.Ball_Hit_Wall_Right);
                break;

            case "WallTop":
                SoundManager.Instance.PlaySound(SoundManager.Sounds.Ball_Hit_Wall_Top);
                break;

        }

    }   // OnCollisionEnter2D()
    #endregion


    #region .  StopLightningBallAfterTime()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StopLightningBallAfterTime()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private IEnumerator StopLightningBallAfterTime(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        this.StopLightningBall();

    }   // StopLightningBallAfterTime()
    #endregion


}   // class Ball
