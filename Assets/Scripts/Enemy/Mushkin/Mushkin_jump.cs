using UnityEngine;
using System.Collections;

public class MushkinJump : MonoBehaviour
{
    [SerializeField] private float jumpDistance = 5f;
    [SerializeField] private float jumpTravelTime = 0.5f;
    [SerializeField] private Collider2D jumpHitbox;

    private bool facingRight = true;
    private Coroutine jumpRoutine;

    public void PlayAttack(bool goRight)
    {
        facingRight = goRight;

        Animator animator = GetComponent<Animator>();

        if (goRight)
            animator.SetTrigger("attack");
        else
            animator.SetTrigger("attackLeft");
    }

    // Animation Event at takeoff
    public void JumpStart()
    {
        if (jumpRoutine != null)
            StopCoroutine(jumpRoutine);

        if (jumpHitbox != null)
            jumpHitbox.enabled = true;

        jumpRoutine = StartCoroutine(MoveForward());
    }

    // Animation Event at landing
    public void JumpLand()
    {
        if (jumpHitbox != null)
            jumpHitbox.enabled = false;

        if (jumpRoutine != null)
        {
            StopCoroutine(jumpRoutine);
            jumpRoutine = null;
        }
    }

    private IEnumerator MoveForward()
    {
        Vector3 start = transform.position;
        Vector3 end = start + Vector3.right *
            (facingRight ? jumpDistance : -jumpDistance);

        float elapsed = 0f;

        while (elapsed < jumpTravelTime)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / jumpTravelTime);

            transform.position = new Vector3(
                Mathf.Lerp(start.x, end.x, progress),
                start.y,
                start.z
            );

            yield return null;
        }

        transform.position = end;
        jumpRoutine = null;
    }

    private void OnDisable()
    {
        if (jumpHitbox != null)
            jumpHitbox.enabled = false;

        if (jumpRoutine != null)
            StopCoroutine(jumpRoutine);
    }
}