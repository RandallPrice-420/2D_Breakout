using System.Linq;


public class MultiBall : Collectable
{
    // --------------------------------------------------------------
    // Override Methods:
    // -----------------
    //  ApplyEffect()
    // --------------------------------------------------------------

    #region .  ApplyEffect()  .
    // --------------------------------------------------------------
    //  Method.......:  ApplyEffect()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    protected override void ApplyEffect()
    {
        foreach (Ball ball in BallsManager.Instance.Balls.ToList())
        {
            BallsManager.Instance.SpawnBalls(ball.gameObject.transform.position, 2, ball.IsLightningBall);
        }

    }   // ApplyEffect()
    #endregion


}   // class MultiBall
