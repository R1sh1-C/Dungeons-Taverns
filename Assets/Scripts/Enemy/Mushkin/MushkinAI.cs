
using UnityEngine;

public class MushkinAI : EnemyAI
{
    private enum MushkinState
    {
        Chasing,
        Attacking,
        Recovering
    }

    [Header("Detection")]
    [SerializeField] private float followDistance = 5f;
    [SerializeField] private float attackDistance = 1.2f;

    [Header("Attack")]
    [SerializeField] private float leapDistance = 3f;
    [SerializeField] private float leapDuration = 0.7f;
    [SerializeField] private float recoveryTime = 3f;

    private MushkinMovement movement;
    private MushkinAnimator mushkinAnimator;

    private MushkinState currentState = MushkinState.Chasing;

    private Vector2 attackDirection;
    private float recoveryTimer;
    private bool leapStarted;

    protected override void Awake()
    {
        base.Awake();

        movement = GetComponent<MushkinMovement>();
        mushkinAnimator = GetComponent<MushkinAnimator>();
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            movement.SetMovement(Vector2.zero);
            return;
        }

        // ATTACKING: Do not perform normal walking.
        if (currentState == MushkinState.Attacking)
        {
            movement.SetMovement(Vector2.zero);
            return;
        }

        // RECOVERING: Wait until the timer finishes.
        if (currentState == MushkinState.Recovering)
        {
            movement.SetMovement(Vector2.zero);

            if (Time.time < recoveryTimer)
                return;

            currentState = MushkinState.Chasing;
        }

        // Check player distance.
        float playerDistance = Vector2.Distance(
            transform.position,
            player.transform.position
        );

        // Player is outside follow distance.
        if (playerDistance > followDistance)
        {
            movement.SetMovement(Vector2.zero);
            return;
        }

        Vector2 directionToPlayer =
            (player.transform.position - transform.position).normalized;

        // Player is within attack distance.
        if (playerDistance <= attackDistance)
        {
            StartAttack(directionToPlayer);
            return;
        }

        // Otherwise, chase the player.
        movement.Move(directionToPlayer);
        movement.SetMovement(directionToPlayer);
    }

    private void StartAttack(Vector2 direction)
    {
        currentState = MushkinState.Attacking;

        attackDirection = direction;
        leapStarted = false;

        movement.SetMovement(Vector2.zero);

        float facingDirection = direction.x >= 0f ? 1f : -1f;

        mushkinAnimator.PlayAttack(facingDirection);
    }

    // Animation Event: Leap begins.
    public void BeginLeap()
    {
        if (currentState != MushkinState.Attacking || leapStarted)
            return;

        leapStarted = true;

        movement.StartLeap(
            attackDirection,
            leapDistance,
            leapDuration
        );
    }

    // Animation Event: Full attack animation finishes.
    public void FinishAttack()
    {
        if (currentState != MushkinState.Attacking)
            return;

        movement.StopLeap();
        movement.SetMovement(Vector2.zero);

        currentState = MushkinState.Recovering;
        recoveryTimer = Time.time + recoveryTime;
    }
}
