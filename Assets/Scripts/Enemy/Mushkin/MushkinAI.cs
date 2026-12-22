using UnityEngine;

public class MushkinAI : EnemyAI
{
    [SerializeField] private float followDistance = 6f;
    [SerializeField] private float attackDistance = 2f;
    [SerializeField] private float recoveryTime = 1.25f;

    private MushkinMovement movement;
    private Animator animator;
    private bool attacking;
    private float canActAt;

    protected override void Awake()
    {
        base.Awake();
        movement = GetComponent<MushkinMovement>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null)
            return;

        if (attacking)
            return;

        if (Time.time < canActAt)
        {
            movement.SetMovement(Vector2.zero);
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.transform.position
        );

        if (distance <= attackDistance)
        {
            StartAttack();
        }
        else if (distance <= followDistance)
        {
            Vector2 direction =
                (player.transform.position - transform.position).normalized;

            movement.SetMovement(direction);
        }
        else
        {
            movement.SetMovement(Vector2.zero);
        }
    }

    private void StartAttack()
    {
        attacking = true;
        movement.StopImmediately();

        Vector2 targetPosition = player.transform.position;
        movement.PrepareJump(targetPosition);

        bool playerIsRight = targetPosition.x >= transform.position.x;

        if (playerIsRight)
            animator.SetTrigger("attack");
        else
            animator.SetTrigger("attackleft");
    }

    // Animation Event at the end of each attack clip.
    public void AttackFinished()
    {
        attacking = false;
        canActAt = Time.time + recoveryTime;
    }
}