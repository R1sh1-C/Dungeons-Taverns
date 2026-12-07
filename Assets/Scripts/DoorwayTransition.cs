
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DoorwayTransition : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerController;
    public Rigidbody2D playerBody;

    [Header("Doorway")]
    public Transform doorWalkTarget;

    [Header("Cinematic UI")]
    public RectTransform topBar;
    public RectTransform bottomBar;
    public CanvasGroup fadeScreen;

    [Header("Destination")]
    public string nextRoom;
    public string arrivalID;

    [Header("Settings")]
    public float barHeight = 100f;
    public float barDuration = 0.4f;
    public float walkSpeed = 2f;
    public float fadeDuration = 0.6f;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered)
            return;

        Transform hit = other.attachedRigidbody != null
            ? other.attachedRigidbody.transform
            : other.transform;

        if (hit == player ||
            hit.IsChildOf(player) ||
            other.transform.IsChildOf(player))
        {
            triggered = true;
            StartCoroutine(LeaveRoom());
        }
    }

    IEnumerator LeaveRoom()
    {
        // Pause the world
        Time.timeScale = 0f;

        // Disable normal player controls
        if (playerController != null)
            playerController.enabled = false;

        // Stop physics movement during the cinematic
        if (playerBody != null)
        {
            playerBody.linearVelocity = Vector2.zero;
            playerBody.simulated = false;
        }

        // Slide in the cinematic bars
        yield return AnimateBars(0f, barHeight);

        // Ryker walks into the doorway
        yield return WalkToTarget(doorWalkTarget.position);

        // Fade to black
        yield return Fade(0f, 1f);

        // Remember which entrance to use in the next room
        RoomTransitionData.PrepareTransition(arrivalID);

        // Load the next room
        SceneManager.LoadScene(nextRoom);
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

    IEnumerator AnimateBars(float start, float end)
    {
        float timer = 0f;

        while (timer < barDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                timer / barDuration
            );

            float height = Mathf.Lerp(start, end, progress);

            SetBarHeight(height);

            yield return null;
        }

        SetBarHeight(end);
    }

    IEnumerator Fade(float start, float end)
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                timer / fadeDuration
            );

            fadeScreen.alpha = Mathf.Lerp(
                start, end, progress
            );

            yield return null;
        }

        fadeScreen.alpha = end;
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
}
