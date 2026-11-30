
using UnityEngine;

public class MushkinAnimator : CharacterAnimator
{
    private void Awake()
    {
        base.Awake();
        movement = GetComponent<MushkinMovement>();
    }

    public void PlayAttack(float direction)
    {
        animator.SetFloat("AttackDirection", direction);
        animator.SetTrigger("Attack");
    }
}
