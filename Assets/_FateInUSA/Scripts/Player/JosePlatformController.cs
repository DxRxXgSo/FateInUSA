using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public sealed class JosePlatformController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 6f;
    [SerializeField, Min(0f)] private float jumpImpulse = 12f;

    [Header("Grounding")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask = (1 << 6) | (1 << 7);
    [SerializeField, Min(0.01f)] private float groundProbeDistance = 0.06f;
    [SerializeField, Range(0f, 1f)] private float minimumGroundNormalY = 0.65f;
    [SerializeField, Min(0f)] private float sensorRadius = 0.08f;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private Animator animator;
    private ContactFilter2D groundFilter;
    private float horizontalInput;
    private bool jumpQueued;
    private bool jumpAvailable;
    private bool externalInputActive;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();

        if (groundMask.value == 0)
            groundMask = LayerMask.GetMask("Ground", "Platforms");

        groundFilter = new ContactFilter2D();
        groundFilter.SetLayerMask(groundMask);
        groundFilter.useTriggers = false;
    }

    private void Update()
    {
        if (!externalInputActive)
            horizontalInput = Input.GetAxisRaw("Horizontal");

        // GetButtonDown represents one key-down edge. A key held across frames
        // cannot queue more jumps, and an edge made while airborne is discarded.
        if (Input.GetButtonDown("Jump"))
            QueueJumpInputEvent();

        RefreshGroundCheckPosition();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);
        bool grounded = IsGrounded();
        if (grounded && body.linearVelocity.y <= 0.05f && !jumpQueued)
            jumpAvailable = true;

        if (jumpQueued)
        {
            jumpQueued = false;
            if (jumpAvailable && grounded)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpImpulse);
                jumpAvailable = false;
            }
        }

        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(horizontalInput);
            transform.localScale = scale;
        }

        RefreshGroundCheckPosition();
    }

    /// <summary>Queues one jump key-down edge. Calls made in mid-air are ignored.</summary>
    public void QueueJumpInputEvent()
    {
        if (!jumpQueued && jumpAvailable && IsGrounded())
            jumpQueued = true;
    }

    /// <summary>Sets normalized horizontal input for the legacy keyboard axis or an input adapter.</summary>
    public void SetMovementInput(float value)
    {
        externalInputActive = true;
        horizontalInput = Mathf.Clamp(value, -1f, 1f);
    }

    public bool IsGrounded()
    {
        if (bodyCollider == null || groundMask.value == 0)
            return false;

        groundFilter.SetLayerMask(groundMask);
        groundFilter.useTriggers = false;
        int hitCount = bodyCollider.Cast(Vector2.down, groundFilter, groundHits, groundProbeDistance);
        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = groundHits[i];
            if (hit.collider == null || hit.collider == bodyCollider || hit.collider.isTrigger)
                continue;
            if (hit.normal.y >= minimumGroundNormalY)
                return true;
        }
        return false;
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetFloat("VerticalSpeed", body.linearVelocity.y);
        animator.SetBool("Grounded", IsGrounded());
    }

    private void RefreshGroundCheckPosition()
    {
        if (groundCheck == null || bodyCollider == null)
            return;

        Bounds bounds = bodyCollider.bounds;
        groundCheck.position = new Vector3(bounds.center.x, bounds.min.y - groundProbeDistance * 0.35f, transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D playerCollider = bodyCollider != null ? bodyCollider : GetComponent<Collider2D>();
        if (playerCollider == null)
            return;

        Bounds bounds = playerCollider.bounds;
        Vector3 origin = new Vector3(bounds.center.x, bounds.min.y - groundProbeDistance * 0.35f, transform.position.z);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, sensorRadius);
        Gizmos.DrawLine(origin, origin + Vector3.down * groundProbeDistance);
    }
}
