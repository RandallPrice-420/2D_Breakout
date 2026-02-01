using UnityEngine;


public abstract class Collectable : MonoBehaviour
{
    // --------------------------------------------------------------
    // Private Methods:
    // ----------------
    //  OnTriggerEnter2D()
    // --------------------------------------------------------------

    #region .  OnTriggerEnter2D()  .
    // --------------------------------------------------------------
    //  Method.......:  OnTriggerEnter2D()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // --------------------------------------------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Paddle"))
        {
            this.ApplyEffect();
        }

        if (collision.CompareTag("Paddle") || collision.CompareTag("WallDeath"))
        {
            Destroy(this.gameObject);
        }

    }   // OnTriggerEnter2D()
    #endregion


    // --------------------------------------------------------------
    // Abstract Methods:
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
    protected abstract void ApplyEffect();

    #endregion


}   // class Collectable
