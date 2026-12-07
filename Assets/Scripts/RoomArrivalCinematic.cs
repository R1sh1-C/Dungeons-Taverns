
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class ArrivalRoute
{
    public string arrivalID;
    public Transform spawnPoint;
    public Transform walkOutTarget;
}

public class RoomArrivalCinematic : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerController;
    public Rigidbody2D playerBody;

    [Header("Cinematic UI")]
    public RectTransform topBar;
    public RectTransform bottomBar;
    public CanvasGroup fadeScreen;

    [Header("Arrival Routes")]
    public List<ArrivalRoute> arrivalRoutes;

    [Header("Settings")]
    public float barHeight = 100f;
    public float walkSpeed = 2f;
    public float fadeDuration = 0.6f;

    IEnumerator Start()
    {
        // Is Ryker arriving from another room?
        if (!RoomTransitionData.TryGetArrival(out string arrivalID))
        {
            // Normal scene start
            Time.timeScale = 1f;
            fadeScreen.alpha = 0f;
            SetBarHeight(0f);
            yield break;
        }

        // Keep the world paused
        Time.timeScale = 0f;

        if (playerController != null)
            playerController.enabled = false;

        if (playerBody != null)
        {
            playerBody.linearVelocity = Vector2.zero;
            playerBody.simulated = false;
        }

        // Start with a black screen and cinematic bars
        fadeScreen.alpha = 1f;
        SetBarHeight(barHeight);

        // Find the correct entrance
        ArrivalRoute route = null;

        foreach (ArrivalRoute item in arrivalRoutes)
        {
            if (item.arrivalID == arrivalID)
            {
                route = item;
                break;
            }
        }

        if (route == null)
        {
            Debug.LogError(
                "No arrival route found for ID: " + arrivalID
            );

            RestoreGameplay();
            fadeScreen.alpha = 0f;
            SetBarHeight(0f);
            yield break;
        }

        // Place Ryker just inside the doorway
        player.position = route.spawnPoint.position;
        player.rotation = route.spawnPoint.rotation;

        // Walk out of the doorway
        yield return WalkToTarget(route.walkOutTarget.position);

        // Fade in and remove the bars
        yield return FadeAndRemoveBars();

        // Resume gameplay
        RestoreGameplay();
    }

    IEnumerator WalkToTarget(Vector3 target)
    {
        while (Vector2.Distance(player.position, target) > 0.05f)
        {
            player.position = Vector3.MoveTowards(
                player.position,
                target,
                walkSpeed * Time.unscaledDeltaTime
            );

            yield return null;
        }

        player.position = target;
    }

    IEnumerator FadeAndRemoveBars()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                timer / fadeDuration
            );

            // Fade away the black screen
            fadeScreen.alpha = 1f - progress;

            // Slide the bars away
            float height = Mathf.Lerp(
                barHeight, 0f, progress
            );

            SetBarHeight(height);

            yield return null;
        }

        fadeScreen.alpha = 0f;
        SetBarHeight(0f);
    }

    void SetBarHeight(float height)
    {
        topBar.sizeDelta = new Vector2(
            topBar.sizeDelta.x, height
        );

        bottomBar.sizeDelta = new Vector2(
            bottomBar.sizeDelta.x, height
        );
    }

    void RestoreGameplay()
    {
        if (playerBody != null)
            playerBody.simulated = true;

        if (playerController != null)
            playerController.enabled = true;

        Time.timeScale = 1f;
    }
}
