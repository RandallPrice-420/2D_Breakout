using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;


public class Brick : MonoBehaviour
{
    // -------------------------------------------------------------------------
    // Public Events:
    // --------------
    //   OnBrickDestruction
    // -------------------------------------------------------------------------

    #region . Public Events  .

    public static event Action<Brick> OnBrickDestruction = delegate { };

    #endregion



    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   DestroyBrickEffect
    //   HitPoints
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public ParticleSystem DestroyBrickEffect;
    public int            HitPoints = 1;

    #endregion



    // -------------------------------------------------------------------------
    // Private Variables:
    // ------------------
    //   _boxCollider
    //   _spriteRenderer
    // -------------------------------------------------------------------------

    #region .  Private Variables  .

    private BoxCollider2D  _boxCollider2D;
    private SpriteRenderer _spriteRenderer;

    #endregion



    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   ApplyCollisionLogic()
    //   Awake()
    //   InitializeBrick()
    //   OnBrickDestroy()
    //   OnCollisionEnter2D()
    //   OnDisable()
    //   OnEnable()
    //   OnLightningBallDisable()
    //   OnLightningBallEnable()
    //   OnTriggerEntered2D()
    //   SpawnCollectable()
    //   SpawnDestroyEffect()
    // -------------------------------------------------------------------------

    #region .  ApplyCollisionLogic()  .
    // -------------------------------------------------------------------------
    //  Method.......:  InitializeBall()
    //  Description..:  Called when the ball collides with a bick.
    //                  Subtract one from the brick HitPoints, and if
    //                  it is zero then destroy the brick.  Otherwise,
    //                  change the brick spite to the next image.
    //  Parameters...:  ball - reference to the ball GameObject that
    //                         collided with the brick.
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void ApplyCollisionLogic(bool forceApply)
    {
        this.HitPoints--;

        if (this.HitPoints <= 0 || forceApply)
        {
            SoundManager.Instance.PlaySound(SoundManager.Sounds.Brick_Destroyed_1);

            BricksManager.Instance.RemainingBricks.Remove(this);

            this.OnBrickDestroy();
            this.SpawnDestroyEffect();

            Destroy(this.gameObject);

            return;
        }

        SoundManager.Instance.PlaySound(SoundManager.Sounds.Brick_Cracked_1);
        this._spriteRenderer.sprite = BricksManager.Instance.Sprites[this.HitPoints - 1];

    }   // ApplyCollisionLogic()
    #endregion


    #region .  Awake()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Awake()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Awake()
    {
        this._boxCollider2D  = this.GetComponent<BoxCollider2D>();
        this._spriteRenderer = this.GetComponent<SpriteRenderer>();

    }   // Awake()
    #endregion


    #region .  InitializeBrick()  .
    // -------------------------------------------------------------------------
    //  Method.......:  InitializeBrick()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void InitializeBrick(Transform containerTransform, Sprite sprite, Color color, int hitPoints)
    {
        this.transform.SetParent(containerTransform);

        this._spriteRenderer.sprite = sprite;
        this._spriteRenderer.color  = color;
        this.HitPoints              = hitPoints;

    }   // InitializeBrick()
    #endregion


    #region .  OnBrickDestroy()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnBrickDestroy()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnBrickDestroy()
    {
        bool  alreadySpawned    = false;
        float buffSpawnChance   = UnityEngine.Random.Range(0, 100);
        float debuffSpawnChance = UnityEngine.Random.Range(0, 100);

        if (buffSpawnChance <= CollectablesManager.Instance.BuffChance)
        {
            alreadySpawned      = true;
            //Collectable newBuff = this.SpawnCollectable(true);
            CollectablesManager.Instance.SpawnCollectable(true);
        }

        if (debuffSpawnChance <= CollectablesManager.Instance.DebuffChance && !alreadySpawned)
        {
            //Collectable newDebuff = this.SpawnCollectable(false);
            CollectablesManager.Instance.SpawnCollectable(false);
        }

        OnBrickDestruction?.Invoke(this);

    }   // OnBrickDestroy()
    #endregion


    #region .  OnCollisionEnter2D()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnCollisionEnter2D()
    //  Description..:  Called when the ball collides with a brick.
    //                  Call the method to handle the collision logic.
    //  Parameters...:  collision - the GameObject (ball) colliding
    //                              with the brick.
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // -----------
        // TEST CODE 2
        // -----------
        bool   forceApply = false;
        string objectName = collision.gameObject.tag.ToString().ToLower();

        switch (objectName)
        {
            case "ball":
                forceApply = (collision.gameObject.GetComponent<Ball>()).IsLightningBall;
                break;

            case "bullet":
                forceApply = true;
                break;

            default:
                break;
        }

        this.ApplyCollisionLogic(forceApply);


        // -----------
        // TEST CODE 1
        // -----------
        //switch (collision.gameObject.tag.ToLower())
        //{
        //    case "ball":
        //        Ball ball = collision.gameObject.GetComponent<Ball>();
        //        if (ball != null)
        //        {
        //            this.ApplyCollisionLogic(ball);
        //        }
        //        break;

        //    case "bullet":
        //        break;
        //}

        // -------------
        // ORIGINAL CODE
        // -------------
        //if (collision.gameObject.CompareTag("Ball"))
        //{
        //    Ball ball = collision.gameObject.GetComponent<Ball>();
        //    if (ball != null)
        //    {
        //        this.ApplyCollisionLogic(ball);
        //    }
        //}

    }   // OnCollisionEnter2D()
    #endregion
    

    #region .  OnDisable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnDisable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnDisable()
    {
        Ball.LightningBallDisable -= OnLightningBallDisable;
        Ball.LightningBallEnable  -= OnLightningBallEnable;

    }   // OnDisable()
    #endregion


    #region .  OnEnable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnEnable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnEnable()
    {
        Ball.LightningBallDisable += OnLightningBallDisable;
        Ball.LightningBallEnable  += OnLightningBallEnable;

    }   // OnEnable()

    #endregion


    #region .  OnLightningBallDisable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnLightningBallDisable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnLightningBallDisable(bool obj)
    {
        if (this != null)
        {
            this._boxCollider2D.isTrigger = false;
        }

    }   // OnLightningBallDisable()
    #endregion


    #region .  OnLightningBallEnable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnLightningBallEnable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnLightningBallEnable(bool obj)
    {
        if (this != null)
        {
            this._boxCollider2D.isTrigger = true;
        }

    }   // OnLightningBallEnable()
    #endregion


    #region .  OnTriggerEnter2D()  .
    // -------------------------------------------------------------------------
    //  Method.......:  OnTriggerEnter2D()
    //  Description..:  When the ball collides with a brick, call the
    //                  method to handle the collision logic.
    //  Parameters...:  collision - the GameObject (ball) that collided
    //                              with the brick.
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Ball"))
        {
            if (collider.gameObject.TryGetComponent<Ball>(out Ball ball))
            {
                this.ApplyCollisionLogic(ball);
            }
        }

    }   // OnTriggerEnter2D()
    #endregion


    #region .  SpawnCollectable()  --  COMMENTED OUT  .
    //// --------------------------------------------------------------
    ////  Method.......:  SpawnCollectable()
    ////  Description..:  
    ////  Parameters...:  None
    ////  Returns......:  Nothing
    //// --------------------------------------------------------------
    //private Collectable SpawnCollectable(bool isBuff)
    //{
    //    List<Collectable> collection = isBuff ? CollectablesManager.Instance.AvailableBuffs
    //                                          : CollectablesManager.Instance.AvailableDebuffs;

    //    int buffIndex = UnityEngine.Random.Range(0, collection.Count);

    //    if (buffIndex >= 0 && buffIndex < collection.Count)
    //    {
    //        Collectable prefab         = collection[buffIndex];
    //        Collectable newCollectable = Instantiate(prefab, this.transform.position, Quaternion.identity) as Collectable;

    //        return newCollectable;
    //    }

    //    return null;

    //}   // SpawnCollectable()
    #endregion


    #region .  SpawnDestroyEffect()  .
    // -------------------------------------------------------------------------
    //  Method.......:  SpawnDestroyEffect()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void SpawnDestroyEffect()
    {
        Vector3    brickPosition = this.gameObject.transform.position;
        Vector3    spawnPosition = new(brickPosition.x, brickPosition.y, brickPosition.z - 0.2f);

        GameObject effect        = Instantiate(this.DestroyBrickEffect.gameObject, spawnPosition, Quaternion.identity);

        MainModule mainModule    = effect.GetComponent<ParticleSystem>().main;
        mainModule.startColor    = this._spriteRenderer.color;

        Destroy(effect, DestroyBrickEffect.main.startLifetime.constant);

    }   // SpawnDestroyEffect()
    #endregion


}   // class Brick
