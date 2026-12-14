using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float Speed = 5f;
    [SerializeField] GameObject groundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] float jumpIndex = 15f;
    [SerializeField] private Joystick joystick;

    [SerializeField] float dashSpeed = 18f;
    [SerializeField] float dashDuration = 0.15f;
    [SerializeField] float dashCooldown = 5f;
    [SerializeField] private Image cooldownOverlay;
    [Header("Dash Ghost")]
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private float ghostInterval = 0.04f;
    [SerializeField] private float ghostLifetime = 0.3f;

    private Animator animator;
    private int jumpCount = 0;
    private int maxJumpCount = 2;
    private SpriteRenderer rbSprite;
    private bool isGrounded;
    private float moveInput;
    private Rigidbody2D rb;
    private float facingDirection = 1f;
    private bool isDashing;
    private bool canDash = true;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rbSprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        this.Flip();
        this.GetInput();
        this.CheckGround();
        this.Jump();
        this.Dash();
        this.UpdateAnimation();
    }
    void GetInput()
    {
        float keyboardInput = Input.GetAxis("Horizontal");
        float joystickInput = joystick != null ? joystick.Horizontal : 0f;
        this.moveInput = Mathf.Abs(joystickInput) > Mathf.Abs(keyboardInput) ? joystickInput : keyboardInput;
    }
    private void FixedUpdate()
    {
        this.Move();
    }
    void Move()
    {
        if (this.isDashing) return;
        rb.velocity = new Vector2(this.moveInput * this.Speed, rb.velocity.y);
    }
    void CheckGround()
    {
        this.isGrounded = Physics2D.OverlapCircle(this.groundCheck.transform.position, this.groundCheckRadius, this.groundLayer);
        if (this.isGrounded && this.rb.velocity.y <= 0f)
        {
            this.jumpCount = 0;
        }
    }
    void Jump()
    {
        if (Input.GetButtonDown("Jump")) OnJumpButtonDown();
        if (Input.GetButtonUp("Jump")) OnJumpButtonUp();
    }
    public void OnJumpButtonDown()
    {
        if (this.jumpCount >= this.maxJumpCount) return;
        this.rb.velocity = new Vector2(rb.velocity.x, this.jumpIndex);
        this.jumpCount++;
    }
    public void OnJumpButtonUp()
    {
        if (this.rb.velocity.y > 0f)
        {
            this.rb.velocity = new Vector2(this.rb.velocity.x, this.rb.velocity.y * 0.5f);
        }
    }
    void Flip()
    {
        if (this.moveInput < 0)
        {
            this.rbSprite.flipX = false;
            this.facingDirection = -1f;
        }
        else if (this.moveInput > 0)
        {
            this.rbSprite.flipX = true;
            this.facingDirection = 1f;
        }
    }
    void Dash()
    {
        if (Input.GetKeyDown(KeyCode.J)) DashButton();
    }
    public void DashButton()
    {
        if (!this.canDash) return;
        StartCoroutine(DashRoutine());
    }
    IEnumerator DashRoutine()
    {
        this.canDash = false;
        this.isDashing = true;
        float normalGravity = this.rb.gravityScale;
        this.rb.gravityScale = 0f;
        this.rb.velocity = new Vector2(this.facingDirection * this.dashSpeed, 0f);
        float endTime = Time.time + this.dashDuration;
        while (Time.time < endTime)
        {
            SpawnGhost();
            yield return new WaitForSeconds(this.ghostInterval);
        }

        this.rb.gravityScale = normalGravity;
        this.isDashing = false;

        yield return StartCoroutine(CooldownRoutine());
        this.canDash = true;
    }
    IEnumerator CooldownRoutine()
    {
        float timer = this.dashCooldown;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            this.SetCooldownFill(timer / this.dashCooldown);
            yield return null;
        }
        this.SetCooldownFill(0f);
    }
    void SetCooldownFill(float amount)
    {
        if (this.cooldownOverlay != null)
        {
            this.cooldownOverlay.fillAmount = amount;
        }
    }
    void SpawnGhost()
    {
        GameObject ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity);
        ghost.transform.localScale = transform.localScale;
        SpriteRenderer ghostSprite = ghost.GetComponent<SpriteRenderer>();
        ghostSprite.sprite = this.rbSprite.sprite;
        ghostSprite.flipX = this.rbSprite.flipX;
        Destroy(ghost, ghostLifetime);
    }
    void UpdateAnimation()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        animator.SetBool("IsGrounded", isGrounded);
    }
}
