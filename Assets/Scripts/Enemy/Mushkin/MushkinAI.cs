
using UnityEngine;

public class MushkinAI : EnemyAI
{
    private enum MushkinState
    {
        Idle,
        Approaching,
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

    private MushkinState currentState = MushkinState.Idle;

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
            return;

        // Finish recovery before considering another attack.
        if (currentState == MushkinState.Recovering)
        {
            movement.SetMovement(Vector2.zero);

            if (Time.time >= recoveryTimer)
            {
                currentState = MushkinState.Idle;
            }

            return;
        }

        // Never interrupt an attack.
        if (currentState == MushkinState.Attacking)
        {
            movement.SetMovement(Vector2.zero);
            return;
        }

        float playerDistance = Vector2.Distance(
            transform.position,
            player.transform.position
        );

        Vector2 directionToPlayer =
            (player.transform.position - transform.position).normalized;

        // Player is too far away.
        if (playerDistance > followDistance)
        {
            currentState = MushkinState.Idle;
            movement.SetMovement(Vector2.zero);
            return;
        }

        // Player is within attack range.
        if (playerDistance <= attackDistance)
        {
            StartAttack(directionToPlayer);
            return;
        }

        // Approach the player.
        currentState = MushkinState.Approaching;

        movement.Move(directionToPlayer);
        movement.SetMovement(directionToPlayer);
    }

    private void StartAttack(Vector2 direction)
    {
        currentState = MushkinState.Attacking;

        movement.SetMovement(Vector2.zero);

        attackDirection = direction;
        leapStarted = false;

        float facingDirection = direction.x >= 0f ? 1f : -1f;

        mushkinAnimator.PlayAttack(facingDirection);
        Debug.Log("Attack direction: " + facingDirection);
    }

    // Called by an Animation Event when the leap begins.

    public void BeginLeap()
    {
        Debug.Log("Mushkin BeginLeap event fired!");

        if (currentState != MushkinState.Attacking || leapStarted)
            return;

        leapStarted = true;

        movement.StartLeap(
            attackDirection,
            leapDistance,
            leapDuration
        );
    }

    // Called by an Animation Event when the attack finishes.
    public void FinishAttack()
    {
        Debug.Log("Mushkin FinishAttack event fired!");

        if (currentState != MushkinState.Attacking)
            return;

        currentState = MushkinState.Recovering;
        recoveryTimer = Time.time + recoveryTime;

        movement.SetMovement(Vector2.zero);
    }
}