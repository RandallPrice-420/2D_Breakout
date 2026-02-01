using System.Collections;
using UnityEngine;


public class Paddle : Singleton<Paddle>
{
    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   ExpandShrinkDuration
    //   PaddleHeight
    //   PaddleWidth
    //   BulletPrefab
    //   LeftMuzzle
    //   RightMuzzle
    //   PaddleIsShooting
    //   PaddleIsTransforming
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public Bullet     BulletPrefab;
    public GameObject LeftMuzzle;
    public GameObject RightMuzzle;

    public float      ExpandShrinkDuration = 10.0f;
    public float      PaddleHeight         =  0.28f;
    public float      PaddleWidth          =  2.0f;

    public bool       PaddleIsShooting     { get; set; }
    public bool       PaddleIsTransforming { get; set; }

    #endregion



    // -------------------------------------------------------------------------
    // Private Variables:
    // ------------------
    //   defaultLeftClamp
    //   defaultRightClamp
    //   defaultPaddleWidthInPixels
    //   paddleInitialY
    //   boxCollider
    //   mainCamera
    //   spriteRenderer
    // -------------------------------------------------------------------------

    #region .  Private Variables  .

    private readonly float _defaultLeftClamp           = 135;
    private readonly float _defaultRightClamp          = 410;
    private readonly float _defaultPaddleWidthInPixels = 200;
    private          float _paddleInitialY;

    private BoxCollider2D  _boxCollider;
    private Camera         _mainCamera;
    private SpriteRenderer _spriteRenderer;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   AnimatePaddleWidth()
    //   StartPaddleShooting()
    //   StopShooting()
    //   StartWidthAnimation()
    //   StopShooting()
    // -------------------------------------------------------------------------

    #region .  AnimatePaddleWidth()  .
    // -------------------------------------------------------------------------
    //  Method.......:  AnimatePaddleWidth()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public IEnumerator AnimatePaddleWidth(float newWidth)
    {
        this.PaddleIsTransforming = true;
        this.StartCoroutine(this.ResetPaddleWidthAfterTime(this.ExpandShrinkDuration));

        float currentWidth = this._spriteRenderer.size.x;

        if (newWidth > this._spriteRenderer.size.x)
        {
            while (currentWidth < newWidth)
            {
                currentWidth             += Time.deltaTime * 2f;
                this._spriteRenderer.size = new Vector2(currentWidth, this.PaddleHeight);
                this._boxCollider   .size = this._spriteRenderer.size;
                yield return null;
            }
        }
        else
        {
            while (currentWidth > newWidth)
            {
                currentWidth             -= Time.deltaTime * 2f;
                this._spriteRenderer.size = new Vector2(currentWidth, this.PaddleHeight);
                this._boxCollider   .size = this._spriteRenderer.size;
                yield return null;
            }
       }

        this.PaddleIsTransforming = false;

    }   // AnimatePaddleWidth()
    #endregion


    #region .  StartPaddleShooting()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StartPaddleShooting()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public IEnumerator StartPaddleShooting()
    {
        float fireCooldown         =  0.5f;
        float fireCooldownLeft     =  0.0f;
        float shootingDuration     = 10.0f;
        float shootingDurationLeft = shootingDuration;

        while (shootingDurationLeft >= 0f)
        {
            fireCooldownLeft     -= Time.deltaTime;
            shootingDurationLeft -= Time.deltaTime;

            if (fireCooldownLeft <= 0f)
            {
                this.Shoot();

                fireCooldownLeft = fireCooldown;
            }

            yield return null;
        }

        this.StopShooting();

    }   // StartPaddleShooting()
    #endregion


    #region .  StartShooting()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StartShooting()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void StartShooting()
    {
        if (!this.PaddleIsShooting)
        {
            this.PaddleIsShooting = true;
            StartCoroutine(this.StartPaddleShooting());
        }

    }   // StartShooting()
    #endregion


    #region .  StartWidthAnimation()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StartWidthAnimation()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void StartWidthAnimation(float newWidth)
    {
        StartCoroutine(this.AnimatePaddleWidth(newWidth));

    }   // StartWidthAnimation()
    #endregion


    #region .  StopShooting()  .
    // -------------------------------------------------------------------------
    //  Method.......:  StopShooting()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void StopShooting()
    {
        if (this.PaddleIsShooting)
        {
            this.PaddleIsShooting = false;

            this.RightMuzzle.SetActive(false);
            this.LeftMuzzle .SetActive(false);
        }

    }   // StopShooting()
    #endregion



    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   OnCollisionEnter2D()
    //   PaddleMovement()
    //   ResetPaddleWidthAfterTime()
    //   Shoot()
    //   SpawnBullet()
    //   Start()
    //   Update()
    //   UpdateMuzzlePosition()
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
        if (collision.gameObject.CompareTag("Ball"))
        {
            Rigidbody2D ballRb       = collision.gameObject.GetComponent<Rigidbody2D>();
            Vector3     hitPoint     = collision.contacts[0].point;
            Vector3     paddleCenter = new(this.gameObject.transform.position.x,
                                                  this.gameObject.transform.position.y,
                                                  0f);

            ballRb.velocity  = Vector2.zero;
            float difference = paddleCenter.x - hitPoint.x;
            int   sign       = (hitPoint.x < paddleCenter.x ? -1 : 1);

            ballRb.AddForce(new Vector2(sign * (Mathf.Abs(difference * 200f)), BallsManager.Instance.InitialBallSpeed));

            SoundManager.Instance.PlaySound(SoundManager.Sounds.Ball_Hit_Paddle);
        }

    }   // OnCollisionEnter2D()
    #endregion


    #region.  PaddleMovement()  .
    // -------------------------------------------------------------------------
    //  Method.......:  PaddleMovement()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void PaddleMovement()
    {
        float paddleShift         = (this._defaultPaddleWidthInPixels - ((this._defaultPaddleWidthInPixels / 2f) * this._spriteRenderer.size.x)) / 2f;
        float leftClamp           = this._defaultLeftClamp  - paddleShift;
        float rightClamp          = this._defaultRightClamp + paddleShift;
        float mousePositionPixels = Mathf.Clamp(Input.mousePosition.x, leftClamp, rightClamp);
        float mousePositionWorldX = this._mainCamera.ScreenToWorldPoint(new Vector3(mousePositionPixels, 0f, 0f)).x;
        this.transform.position   = new Vector3(mousePositionWorldX, this._paddleInitialY, 0f);

    }   // PaddleMovement()
    #endregion


    #region .  ResetPaddleWidthAfterTime()  .
    // -------------------------------------------------------------------------
    //  Method.......:  ResetPaddleWidthAfterTime()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private IEnumerator ResetPaddleWidthAfterTime(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        this.StartWidthAnimation(this.PaddleWidth);

    }   // ResetPaddleWidthAfterTime()
    #endregion


    #region .  Shoot()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Shoot()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Shoot()
    {
        this.LeftMuzzle .SetActive(false);
        this.RightMuzzle.SetActive(false);

        this.LeftMuzzle .SetActive(true);
        this.RightMuzzle.SetActive(true);

        this.SpawnBullet(LeftMuzzle);
        this.SpawnBullet(RightMuzzle);

    }   // Shoot()
    #endregion


    #region .  SpawnBullet()  .
    // -------------------------------------------------------------------------
    //  Method.......:  SpawnBullet()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void SpawnBullet(GameObject muzzle)
    {
        Vector3 spawnPosition = new(muzzle.transform.position.x,
                                           muzzle.transform.position.y + 0.2f,
                                           muzzle.transform.position.z);

        Bullet      bullet   = Instantiate(this.BulletPrefab, spawnPosition, Quaternion.identity);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        bulletRb.AddForce(new Vector3(0, 450.0f));

    }   // SpawnBullet()
    #endregion


    #region .  Start()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Start()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Start()
    {
        this._mainCamera     = FindFirstObjectByType<Camera>();
        this._boxCollider    = GetComponent<BoxCollider2D>();
        this._spriteRenderer = GetComponent<SpriteRenderer>();
        this._paddleInitialY = this.transform.position.y;

    }   // Start()
    #endregion


    #region .  Update()  .
    // -------------------------------------------------------------------------
    //  Method.......:  Update()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void Update()
    {
        this.PaddleMovement();
        this.UpdateMuzzlePosition();

    }   // Update()
    #endregion


    #region .  UpdateMuzzlePosition()  .
    // -------------------------------------------------------------------------
    //  Method.......:  UpdateMuzzlePosition()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private void UpdateMuzzlePosition()
    {
        float size = this._spriteRenderer.size.x / 2.0f;
        float x    = this.transform.position.x;
        float y    = this.transform.position.y + 0.2f;
        float z    = this.transform.position.z;

        this.LeftMuzzle .transform.position = new Vector3(x - size + 0.1f,   y, z);
        this.RightMuzzle.transform.position = new Vector3(x + size - 0.153f, y, z);

    }   // UpdateMuzzlePosition()
    #endregion


}   // class Paddle
