public class ShootingPaddle : Collectable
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
        Paddle.Instance.StartShooting();

    }   // ApplyEffect()
    #endregion


}   // class ShootingPaddle
