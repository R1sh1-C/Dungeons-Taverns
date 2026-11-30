
using UnityEngine;
using System.Collections;

public class MushkinMovement : CharacterMovement
{
    private Enemy enemy;
    private Collider2D bodyCollider;
    private Coroutine leapCoroutine;

    [Header("Leap Collision")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private float wallPadding = 0.05f;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        bodyCollider = GetComponent<Collider2D>();
    }

    public void Move(Vector2 direction)
    {
        enemy.Rb.MovePosition(
            enemy.Rb.position +
            direction * enemy.MovementSpeed * Time.fixedDeltaTime
        );
    }

    public void StartLeap(Vector2 direction, float distance, float duration)
    {
        if (leapCoroutine != null)
            StopCoroutine(leapCoroutine);

        leapCoroutine = StartCoroutine(
            LeapRoutine(direction, distance, duration)
        );
    }

    private IEnumerator LeapRoutine(
        Vector2 direction,
        float distance,
        float duration)
    {
        direction.Normalize();

        float speed = distance / duration;
        float remainingDistance = distance;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(obstacleLayers);
        filter.useTriggers = false;

        RaycastHit2D[] hits = new RaycastHit2D[5];

        while (remainingDistance > 0f)
        {
            yield return new WaitForFixedUpdate();

            float step = Mathf.Min(
                speed * Time.fixedDeltaTime,
                remainingDistance
            );

            int hitCount = bodyCollider.Cast(
                direction,
                filter,
                hits,
                step + wallPadding
            );

            float allowedDistance = step;

            for (int i = 0; i < hitCount; i++)
            {
                allowedDistance = Mathf.Min(
                    allowedDistance,
                    Mathf.Max(0f, hits[i].distance - wallPadding)
                );
            }

            if (allowedDistance > 0f)
            {
                enemy.Rb.MovePosition(
                    enemy.Rb.position + direction * allowedDistance
                );
            }

            remainingDistance -= allowedDistance;

            // Stop the leap if a wall is encountered.
            if (hitCount > 0)
                break;
        }

        leapCoroutine = null;
    }
}
