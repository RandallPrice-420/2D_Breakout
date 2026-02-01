using UnityEngine;


public class DeathWall : MonoBehaviour
{
    // --------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   OnTriggerEnter2D()
    // --------------------------------------------------------------

    #region .  OnTriggerEnter2D()  .
    // --------------------------------------------------------------
    //  Method.......:  OnTriggerEnter2D()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            if (collision.TryGetComponent<Ball>(out var ball))
            {
                BallsManager.Instance.Balls.Remove(ball);
                ball.Die();
            }
        }

    }   // OnTriggerEnter2D()
    #endregion


}   // class DeathWall
