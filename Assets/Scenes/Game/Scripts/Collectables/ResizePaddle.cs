public class ResizePaddle : Collectable
{
    // --------------------------------------------------------------
    // Public Variables:
    // -----------------
    //  NewWidth
    // --------------------------------------------------------------

    #region .  Public Variables  .

    public float NewWidth = 2.5f;

    #endregion
    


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
        if (Paddle.Instance != null && !Paddle.Instance.PaddleIsTransforming)
        {
            Paddle.Instance.StartWidthAnimation(this.NewWidth);
        }

    }   // ApplyEffect()
    #endregion


}   // class ResizePaddle
