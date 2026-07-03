// WARN: W01 = Create a That Corresponding Script first, its usually required to have those.

using UnityEngine;
// using System.Collections;

public class PlayerController : MonoBehaviour
{
    // [SerializeField] private float movementSpeed = 10.0f;
    // [SerializeField] private float accelAmount = 8.0f;
    // [SerializeField] private float deccelAmount = 4.5f;
    // [SerializeField] private float jumpHeight = 4.0f;
    // [SerializeField] private float fallSpeed = 15.0f;
    // [SerializeField] private float maxFallSpeed = 24.0f;
    // [SerializeField] private float jumpHangTime = 0.55f;
    // [SerializeField] private float airHangMultiplier = 0.3f;
    // [SerializeField] private float coyoteTime = 0.2f;
    // [SerializeField] private float wallJumpTime = 0.5f;
    // [SerializeField] private float wallJumpLockTime = 0.045f;
    // [SerializeField] private float jumpInputBuffer = 0.5f;
    // [SerializeField] private float slideSpeed = 2.0f;
    // [SerializeField] private float airAccel = 0.5f;
    // [SerializeField] private float defaultGravity = 5.0f;
    // [SerializeField] private float hurtLength = 0.3f;
    // [SerializeField] private float poiseLength = 0.8f;
    // [SerializeField] private float knockMultiplier = 0.375f;

    [SerializeField] private Transform groundPos;
    [SerializeField] private Transform rightwallPos;
    [SerializeField] private LayerMask colliderMask;
    [SerializeField] private LayerMask oneWayCollider;
    [SerializeField] private LayerMask enemyCollider;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(10.0f, 2.5f);
    [SerializeField] private Vector2 knockbackForce = new Vector2(2.0f, 4.5f);
    // [SerializeField] private GameObject interactPrompt;
    // [SerializeField] private LayerMask boundsBoxLayer; //only for testing, so i can move the player starting position wherever i want
    [SerializeField] private Vector2 wallCheckSize = new Vector2(0.15f, 0.75f);
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.75f, 0.15f);

    // NOTE: Added Function
    // QL
    [SerializeField] private ParticleSystem dusttrail;

    private int walljumpDir; // Direction integer
    private int state, prevState; // Animation State
    private float movement; // Movement Speed
    private float walljumpStart, onWallTime; // Wall Jump Timer Logic 
    private float rollTime; // Basic Timer
    private float lastGroundTime, lastJumpTime, lastWallTime; // Last Timed value 
    private bool lockOnWallJump; // Boolean for Forcing Wall jump 
    // private bool checkBoundingBox;

    private Rigidbody2D rb;
    private CapsuleCollider2D col;
    private Animator anim;
    private Vector2 dir, knockforce;

    // NOTE: W01
    private PlayerTerminal t;

    private readonly int idle = Animator.StringToHash("idle");
    private readonly int walk = Animator.StringToHash("walk");
    private readonly int attack = Animator.StringToHash("attack");
    private readonly int skill = Animator.StringToHash("skill");
    private readonly int dodge = Animator.StringToHash("dodge");
    private readonly int hurt = Animator.StringToHash("hurt");
    private readonly int jump = Animator.StringToHash("jump");
    private readonly int fall = Animator.StringToHash("fall");
    private readonly int slide = Animator.StringToHash("slide");

    private bool canJump()
    {
        return lastGroundTime > 0 && !t.onJump && !t.onHurt && !t.onRoll;
    }

    private bool canWallJump()
    {
        return t.onSlide && onWallTime > 0.025f && lastWallTime > 0 && !t.onHurt;
    }

    private bool canSlide()
    {
        return lastGroundTime <= 0 && lastWallTime > 0 && !t.onHurt;
    }

    private bool canRoll()
    {
        return (lastGroundTime > 0 || t.currentForm.tag == "blue" && t.onWater) && !t.onAttack;
    }

    //------------------------PRIVATE FUNCTION-------------------------//
    private void Start()
    {
        // NOTE: Template Function
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();
        t = GetComponent<PlayerTerminal>();

        t.facingDirection = 1;
        t.defaultMovementSpeed = t.stats.movementSpeed;
        movement = t.defaultMovementSpeed;

        // NOTE: W01
        dusttrail.Stop();

        // hitflash = GetComponent<HitflashComponent>();
        // attackController = GetComponent<PlayerAttack>();
        // skillController = GetComponent<playerSkill>();
        // stat = GetComponent<PlayerStats>();
        // interactable = null;

        // interactPrompt.SetActive(false);
    }

    private void CollisionCheck()
    {
        if (Physics2D.OverlapBox(groundPos.position, groundCheckSize, 0, colliderMask) && !t.onJump)
        {
            if (lastGroundTime == 0)
                Audio.instances.PlaySFX("landed");

            lastGroundTime = t.stats.coyoteTime;
            t.lastWaterTime = 0;
            t.onGreenJump = false;
        }

        if (Physics2D.OverlapBox(rightwallPos.position, wallCheckSize, 0, colliderMask))
        {
            if (lastWallTime == 0)
                Audio.instances.PlaySFX("landed");

            lastWallTime = t.stats.coyoteTime;
        }
    }

    private void Movement()
    {   
        if (lockOnWallJump)
            return;

        if (!t.onRoll && movement != t.defaultMovementSpeed)
            movement = t.defaultMovementSpeed;

        if (lastGroundTime > 0)
        {
            dusttrail.gameObject.SetActive(true);
            if (dir.x != 0 && !dusttrail.isPlaying)
                dusttrail.Play(); else 
            if (dir.x == 0)
                dusttrail.Stop();
        } else {
            dusttrail.Stop();
            dusttrail.gameObject.SetActive(false);
        }

        float targetSpeed = dir.x * movement;
        float acceleration;

        if (t.onWallJump)
            acceleration = (Mathf.Abs(targetSpeed) > 0.01f) ? t.stats.accelAmount * t.stats.airAccel : t.stats.deccelAmount * t.stats.airAccel; 
        else 
            acceleration = (Mathf.Abs(targetSpeed) > 0.01f) ? t.stats.accelAmount : t.stats.deccelAmount; 

        float diff = targetSpeed - rb.linearVelocity.x;
        float move = diff * acceleration;
        
        rb.AddForce(move * Vector2.right, ForceMode2D.Force);
    }

    private void JumpInput()
    {
        Audio.instances.PlaySFX("jump");
        lastJumpTime = t.stats.jumpInputBuffer;
    }

    private void Jump()
    {
        lastJumpTime = 0;
        lastGroundTime = 0;

        float jumpForce = Mathf.Sqrt(t.stats.jumpHeight * (Physics2D.gravity.y * t.stats.defaultGravity) * -2) * rb.mass;
        float force = jumpForce;
        if (rb.linearVelocity.y < 0)
            force -= rb.linearVelocity.y;
        
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
    }

    private void JumpCut()
    {
        if (t.onWallJump)
            return;
    
        t.onJumpCut = true;
    }

    private void WallJump(int wdir)
    {
        lastJumpTime = 0;
        lastGroundTime = 0;
        lastWallTime = 0;

        float jumpForce = Mathf.Sqrt(wallJumpForce.y * (Physics2D.gravity.y * t.stats.defaultGravity) * -2) * rb.mass;
        Vector2 force = new Vector2((wallJumpForce.x) * wdir, jumpForce);

        if (Mathf.Sign(rb.linearVelocity.x) != Mathf.Sign(force.x))
            force.x -= rb.linearVelocity.x;
        if (rb.linearVelocity.y < 0)
            force.y -= rb.linearVelocity.y;

        rb.AddForce(force, ForceMode2D.Impulse);
    }

    private void WaterJump()
    {
        t.lastWaterTime = 0;

        float jumpForce = Mathf.Sqrt(t.stats.jumpHeight * (Physics2D.gravity.y * t.stats.defaultGravity) * -2) * rb.mass;
        float force = jumpForce*1.5f;

        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, 32.0f); // NOTE: FIXED at 32 for better generalization 
    }

    private void GreenJump()
    {   
        t.onGreenJump = false;

        float jumpForce = Mathf.Sqrt(t.stats.jumpHeight * (Physics2D.gravity.y * t.stats.defaultGravity) * -2) * rb.mass;
        float force = jumpForce* 1.5f;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, 20.0f); 
    }

    private void Slide()
    {
        if (t.onWallJump)
            return;

        if (rb.linearVelocity.y > 0)
            rb.linearVelocity = Vector2.zero;

        rb.AddForce(Vector2.down * t.stats.slideSpeed);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -t.stats.slideSpeed));
    }

    private void RollStart()
    {
        Audio.instances.PlaySFX("dash");
        rollTime = Time.time;
        t.onRoll = true;
        t.canBeHurt = false;
    }

    private void Roll()
    {
        if (dir.x == 0)
        {
            // Debug.Log(stat.rollMultiplier);
            // Vector2 rdir = new Vector2(facingDirection * (defaultMovementSpeed * stat.rollMultiplier) * Time.deltaTime, 0);
            Vector2 rdir = new Vector2(t.facingDirection * (t.defaultMovementSpeed * t.stats.rollMultiplier) * Time.deltaTime, 0);
            rb.AddForce(rdir, ForceMode2D.Impulse);
        } else {
            movement = t.defaultMovementSpeed*t.stats.rollMultiplier;
        }

        if (Time.time > rollTime + 0.5f)
        {
            movement = t.defaultMovementSpeed;
            t.onRoll = false;
            t.canBeHurt = true;
        }
    }

    private void ControlFacingDirection()
    {
        if (t.onAttack)
            return;

        transform.Rotate(0, 180, 0);
        t.facingDirection *= -1;
        // interactPrompt.transform.Rotate(0, 180, 0);
    }

    private int AnimationStateController() 
    {
        if (t.onHurt)
        {
            return hurt;
        } else 
        if (t.onSkill)
        {
            return skill;
        } else 
        if (t.onAttack) 
        { 
            return attack;
        } else 
        if (t.onRoll) { return dodge; } else 
        if (lastGroundTime > 0)
        {
            return Mathf.Abs(rb.linearVelocity.x) < 2f ? idle : walk;
        } else {
            if (t.onSlide) 
                return slide;
            else 
                return rb.linearVelocity.y > 0 ? jump : fall;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0)
            return;

        if (SaveManager.loading)
            return;

        if (t.onHenshin)
            return;

        if (lastJumpTime > 0) { lastJumpTime -= Time.deltaTime; }
        if (lastGroundTime > 0) { lastGroundTime -= Time.deltaTime; }
        if (lastWallTime > 0) { lastWallTime -= Time.deltaTime; }
        if (t.onSlide) { onWallTime += Time.deltaTime; } else { onWallTime = 0; }

        CollisionCheck();

        state = AnimationStateController();
        if (state != prevState)
        {
        	anim.CrossFade(state, 0, 0);
        	prevState = state;
        }

        if (t.onSlide)
            dir = new Vector2(t.input.wasd.ReadValue<Vector2>().x ,0);
        else 
            dir = t.input.wasd.ReadValue<Vector2>();

        if (dir.normalized.x != 0 && dir.normalized.x != t.facingDirection && dir.normalized.y == 0)
            ControlFacingDirection();
        
        if (t.input.jump.WasPressedThisFrame())
        {
            // if (dir.y < 0)
            //     StartCoroutine(GoDown());
            // else 
                JumpInput();
        }

        if (t.input.jump.WasReleasedThisFrame())
            JumpCut();
        if (t.input.dodge.WasPressedThisFrame() && canRoll())
            RollStart();

        if (rb.linearVelocity.y > 0 && t.lastWaterTime > 0 && t.currentForm.tag == "blue")
            WaterJump();

        if (t.onJump && rb.linearVelocity.y < 0)
            t.onJump = false;

        if (lastGroundTime > 0)
            t.onJumpCut = false;

        if (t.onWallJump)
        {
            if (Time.time - walljumpStart > t.stats.wallJumpTime)
                t.onWallJump = false;
            if (Time.time > walljumpStart + t.stats.wallJumpLockTime)
                lockOnWallJump = false;
        }

        if (lastJumpTime > 0 && (canJump() && !canWallJump() || t.onWater && t.currentForm.tag == "blue"))
        {
            t.onJump = true;
            t.onJumpCut = false;
            t.onWallJump = false;
            Jump();
        } 

        if (canSlide() && rb.linearVelocity.y < 0)// && ((facingDirection == -1 && dir.x < 0) || (facingDirection == 1 && dir.x > 0)))
            t.onSlide = true;
        else 
            t.onSlide = false;

        if (t.onSlide)
        {
            rb.gravityScale = 0;
        } else
        if (rb.linearVelocity.y < 0 && dir.y < 0)
        {
            rb.gravityScale = t.stats.maxFallSpeed;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -t.stats.maxFallSpeed));
        } else 
        if (t.onJumpCut)
        {
            rb.gravityScale = t.stats.fallSpeed;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -t.stats.fallSpeed));
        } else 
        if ((t.onJump || t.onWallJump) && Mathf.Abs(rb.linearVelocity.y) < t.stats.jumpHangTime)
        {
            rb.gravityScale = t.stats.defaultGravity * t.stats.airHangMultiplier;
        } else 
        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = t.stats.fallSpeed;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -t.stats.fallSpeed));
        }
        else 
        {
            rb.gravityScale = t.stats.defaultGravity;
        }
    }

    private void FixedUpdate()
    {
        if (SaveManager.loading)
            return;

        if (t.onHenshin || t.onAttack && (t.currentForm.tag != "green" && t.currentForm.tag != "blue"))
        {
            dusttrail.Stop();
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // if (UIInputManager.instances.onUI || Time.timeScale == 0)
        if (Time.timeScale == 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (t.onHurt)
        {
            if (t.knockbackTime + 0.25f <= Time.time && t.knockbackTime != 0)
            {
                t.knockbackTime = 0;
                rb.linearVelocity = Vector2.zero;
            }

            if (t.knockbackTime == 0)
                return;

            Vector2 force = new Vector2((knockbackForce.x) * t.knockbackDir, knockbackForce.y * t.stats.knockMultiplier);

            if (rb.linearVelocity.y < 0)
                force.y -= rb.linearVelocity.y;

            rb.linearVelocity = Vector2.zero;
            rb.AddForce(force, ForceMode2D.Impulse);

            return;
            // rb.gravityScale = t.stats.defaultGravity * t.stats.airHangMultiplier;
        }

        Movement();

        if (t.onGreenJump)
            GreenJump();

        if (lastJumpTime > 0 && canWallJump() && !canJump())
        {
            t.onWallJump = true;
            lockOnWallJump = true;
            t.onJumpCut = false;
            t.onJump = false;
            walljumpStart = Time.time;
            walljumpDir = (t.facingDirection == 1) ? -1 : 1;
            WallJump(walljumpDir);
        }


        if (t.onSlide)
            Slide();

        if (t.onRoll)
            Roll();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundPos.position, new Vector3(groundCheckSize.x, groundCheckSize.y, 0.1f));
        Gizmos.DrawWireCube(rightwallPos.position, new Vector3(wallCheckSize.x, wallCheckSize.y, 0.1f));
    }

    private void PlayFootstep()
        => Audio.instances.PlaySFX("footstep");

    // NOTE: for now we dont really need this func yet
    // private IEnumerator GoDown() 
    // {
    //     Collider2D collBelow = Physics2D.OverlapCircle(groundPos.position, 0.5f, oneWayCollider);
    //     if (collBelow != null)
    //     {
    //         Physics2D.IgnoreCollision(col, collBelow.GetComponentsInParent<Collider2D>()[1], true);
    //         yield return new WaitForSeconds(0.5f);
    //
    //         Physics2D.IgnoreCollision(col, collBelow.GetComponentsInParent<Collider2D>()[1], false);
    //     }
    // }


}
