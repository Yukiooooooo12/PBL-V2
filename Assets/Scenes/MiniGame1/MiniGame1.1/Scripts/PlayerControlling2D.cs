using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 8f;
    public float maxSpeed = 20f;
    public float speedIncreaseRate = 0.2f;

    [Header("Jump & Slide")]
    public float jumpForce = 10f;
    public float jumpCooldown = 0.15f;
    public float slideDuration = 0.7f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private bool isGrounded;
    private bool isSliding;
    private bool localStarted;
    private float lastJumpTime = -1f;
    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        col = GetComponent<BoxCollider2D>();
        originalColliderSize = col.size;
        originalColliderOffset = col.offset;

        if (groundLayer.value == 0)
            groundLayer = ~0;
    }

    private void Update()
    {
        if (IsGameOver())
            return;

        CheckGrounded();

        // Sebelum mulai: diam menunggu tombol lompat/klik ditekan (seperti Chrome Dino)
        if (!IsGameStarted())
        {
            if (GetJumpPressed())
            {
                localStarted = true;
                if (GameManager2D.Instance != null)
                    GameManager2D.Instance.StartGame();

                Jump();
            }
            return;
        }

        // Setelah mulai: lari makin cepat & terima kontrol lompat/slide
        if (forwardSpeed < maxSpeed)
            forwardSpeed += speedIncreaseRate * Time.deltaTime;

        if (GetJumpPressed() && isGrounded && Time.time - lastJumpTime >= jumpCooldown)
            Jump();

        if (GetSlidePressed() && !isSliding)
            StartCoroutine(Slide());
    }

    private void FixedUpdate()
    {
        if (!IsGameStarted() || IsGameOver())
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(forwardSpeed, rb.linearVelocity.y);
    }

    private bool IsGameStarted()
    {
        if (GameManager2D.Instance != null)
            return GameManager2D.Instance.isGameStarted;
        return localStarted;
    }

    private bool IsGameOver()
    {
        if (GameManager2D.Instance != null)
            return GameManager2D.Instance.isGameOver;
        return false;
    }

    private void CheckGrounded()
    {
        Vector2 checkPos = groundCheck != null
            ? (Vector2)groundCheck.position
            : (Vector2)transform.position + Vector2.down * (col.bounds.extents.y + 0.05f);

        isGrounded = false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(checkPos, groundCheckRadius, groundLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] != col && !hits[i].isTrigger)
            {
                isGrounded = true;
                break;
            }
        }
    }

    private bool GetJumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) return true;
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) return true;
#endif
        return false;
    }

    private bool GetSlidePressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) return true;
#endif
        return false;
    }

    private void Jump()
    {
        lastJumpTime = Time.time;
        isGrounded = false;

        if (isSliding)
        {
            StopAllCoroutines();
            ResetCollider();
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private IEnumerator Slide()
    {
        isSliding = true;
        col.size = new Vector2(originalColliderSize.x, originalColliderSize.y * 0.5f);
        col.offset = new Vector2(originalColliderOffset.x, originalColliderOffset.y - (originalColliderSize.y * 0.25f));

        if (!isGrounded)
            rb.AddForce(Vector2.down * jumpForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(slideDuration);

        ResetCollider();
    }

    private void ResetCollider()
    {
        col.size = originalColliderSize;
        col.offset = originalColliderOffset;
        isSliding = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckObstacle(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckObstacle(other.gameObject);
    }

    private void CheckObstacle(GameObject obj)
    {
        bool isObstacle = obj.name.ToLower().Contains("obstacle");
        if (!isObstacle)
        {
            try { isObstacle = obj.CompareTag("Obstacle"); } catch { }
        }

        if (isObstacle)
        {
            if (GameManager2D.Instance != null)
                GameManager2D.Instance.GameOver();
            else
                Time.timeScale = 0f;
        }
    }
}