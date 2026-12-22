using UnityEngine;

public class MushkinMovement : CharacterMovement
{
    [Header("Jump")]
    [SerializeField] private float jumpArcHeight = 2f;
    [SerializeField] private float jumpTravelTime = 0.5f;

    [Header("Landing slide")]
    [SerializeField] private float slideDistance = 0.25f;
    [SerializeField] private float slideDuration = 0.6f;

    [Header("Hitbox")]
    [SerializeField] private Collider2D jumpHitbox;

    private bool jumping;
    private bool sliding;

    private Vector2 jumpStartPosition;
    private Vector2 jumpTargetPosition;
    private float jumpTime;

    private Vector2 slideStartPosition;
    private Vector2 slideDirection;
    private float slideTime;

    private void FixedUpdate()
    {
        if (jumping)
        {
            jumpTime += Time.fixedDeltaTime;

            float duration = Mathf.Max(0.01f, jumpTravelTime);
            float progress = Mathf.Clamp01(jumpTime / duration);

            Vector2 groundPosition =
                Vector2.Lerp(jumpStartPosition, jumpTargetPosition, progress);

            float arcHeight =
                Mathf.Sin(progress * Mathf.PI) * jumpArcHeight;

            character.Rb.MovePosition(
                groundPosition + Vector2.up * arcHeight
            );

            return;
        }

        if (sliding)
        {
            slideTime += Time.fixedDeltaTime;

            float duration = Mathf.Max(0.01f, slideDuration);
            float progress = Mathf.Clamp01(slideTime / duration);

            // Ease out so the slide slows as it finishes.
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            Vector2 target =
                slideStartPosition +
                slideDirection * slideDistance * easedProgress;

            character.Rb.MovePosition(target);

            if (progress >= 1f)
                sliding = false;

            return;
        }

        character.Rb.MovePosition(
            character.Rb.position +
            moveDirection * character.MovementSpeed * Time.fixedDeltaTime
        );
    }

    public void StopImmediately()
    {
        jumping = false;
        sliding = false;

        SetMovement(Vector2.zero);
        character.Rb.linearVelocity = Vector2.zero;
    }

    // Called by MushkinAI when the attack begins.
    public void PrepareJump(Vector2 targetPosition)
    {
        jumpTargetPosition = targetPosition;

        Vector2 direction = targetPosition - character.Rb.position;

        if (Mathf.Abs(direction.x) > 0.01f)
        {
            SetMovement(direction.x > 0f ? Vector2.right : Vector2.left);
            SetMovement(Vector2.zero);
        }
    }

    // Animation Event at takeoff.
    public void JumpStart()
    {
        jumping = true;
        sliding = false;
        jumpTime = 0f;
        jumpStartPosition = character.Rb.position;

        if (jumpHitbox != null)
            jumpHitbox.enabled = true;
    }

    // Animation Event when Mushkin lands and starts sliding.
    public void JumpLand()
    {
        jumping = false;

        if (jumpHitbox != null)
            jumpHitbox.enabled = false;

        // Start from Mushkin's actual position. This avoids snapping forward.
        slideStartPosition = character.Rb.position;
        slideDirection = (jumpTargetPosition - jumpStartPosition).normalized;
        slideTime = 0f;
        sliding = slideDistance > 0f;
    }
}