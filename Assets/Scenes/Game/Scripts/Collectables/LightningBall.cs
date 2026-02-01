public class LightningBall : Collectable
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
        foreach (Ball ball in BallsManager.Instance.Balls)
        {
            ball.StartLightningBall();
        }
    }   // ApplyEffect()
    #endregion


}   // class LightningBall
