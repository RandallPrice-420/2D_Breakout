using UnityEngine;


public class Bullet : MonoBehaviour
{
    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //  OnCollisionEnter2D()
    // -------------------------------------------------------------------------

    #region .  OnCollisionEnter2D()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnCollisionEnter2D()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);

    }   // OnCollisionEnter2D()
    #endregion


}   // class Bullet
