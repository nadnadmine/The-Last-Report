using UnityEngine;

/// <summary>
/// Controls expressive Visual Novel character movement on UI character portraits:
/// smooth entrance slide-in, gentle vertical breathing/sway, cursor-reactive parallax,
/// and an optional interactive approach/lean reaction (e.g., when a report card is dragged toward Daendels).
/// Operates on RectTransform.anchoredPosition so it composes cleanly alongside a scale-based Unity Animator.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class CharacterMovementController : MonoBehaviour
{
    [Header("Entrance Slide Movement")]
    [SerializeField] private bool playEntranceOnEnable = true;
    [SerializeField] private Vector2 entranceOffset = new Vector2(140f, 0f);
    [Min(0.1f)] [SerializeField] private float entranceDuration = 0.85f;

    [Header("Idle Sway & Breathing")]
    [SerializeField] private float verticalBobAmplitude = 7f;
    [SerializeField] private float verticalBobSpeed = 1.45f;
    [SerializeField] private float horizontalSwayAmplitude = 4f;
    [SerializeField] private float horizontalSwaySpeed = 0.85f;

    [Header("Cursor-Reactive Movement")]
    [SerializeField] private bool followCursorParallax = true;
    [SerializeField] private float cursorParallaxX = 14f;
    [SerializeField] private float cursorParallaxY = 6f;

    [Header("Interactive Approach Reaction")]
    [SerializeField] private Vector2 approachOffset = new Vector2(0f, 14f);
    [SerializeField] private float movementSmoothSpeed = 6f;

    private RectTransform rectTransform;
    private Vector2 homeAnchoredPosition;
    private bool capturedHomePosition;
    private float entranceElapsed;
    private float motionTime;
    private bool isApproaching;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        CaptureHomePositionIfNeeded();
    }

    private void OnEnable()
    {
        CaptureHomePositionIfNeeded();
        isApproaching = false;

        if (playEntranceOnEnable)
        {
            entranceElapsed = 0f;
            if (rectTransform != null)
                rectTransform.anchoredPosition = homeAnchoredPosition + entranceOffset;
        }
        else
        {
            entranceElapsed = entranceDuration;
        }
    }

    private void Update()
    {
        if (rectTransform == null || PauseMenuController.IsGamePaused)
            return;

        float dt = Time.deltaTime;
        motionTime += dt;

        Vector2 entranceDelta = Vector2.zero;
        if (entranceElapsed < entranceDuration)
        {
            entranceElapsed = Mathf.Min(entranceDuration, entranceElapsed + dt);
            float t = entranceElapsed / Mathf.Max(0.01f, entranceDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            entranceDelta = Vector2.Lerp(entranceOffset, Vector2.zero, eased);
        }

        Vector2 idleOffset = new Vector2(
            Mathf.Sin(motionTime * horizontalSwaySpeed) * horizontalSwayAmplitude,
            Mathf.Sin(motionTime * verticalBobSpeed) * verticalBobAmplitude
        );

        Vector2 pointerOffset = Vector2.zero;
        if (followCursorParallax && Screen.width > 0 && Screen.height > 0)
        {
            float nx = Mathf.Clamp((Input.mousePosition.x / Screen.width) * 2f - 1f, -1f, 1f);
            float ny = Mathf.Clamp((Input.mousePosition.y / Screen.height) * 2f - 1f, -1f, 1f);
            pointerOffset = new Vector2(-nx * cursorParallaxX, -ny * cursorParallaxY);
        }

        Vector2 reactionOffset = isApproaching ? approachOffset : Vector2.zero;
        Vector2 targetPos = homeAnchoredPosition + entranceDelta + idleOffset + pointerOffset + reactionOffset;

        if (entranceElapsed < entranceDuration)
        {
            rectTransform.anchoredPosition = targetPos;
        }
        else
        {
            rectTransform.anchoredPosition = Vector2.Lerp(
                rectTransform.anchoredPosition,
                targetPos,
                1f - Mathf.Exp(-movementSmoothSpeed * dt)
            );
        }
    }

    /// <summary>Triggers a subtle forward/approach character movement reaction.</summary>
    public void SetApproachReaction(bool active)
    {
        isApproaching = active;
    }

    private void CaptureHomePositionIfNeeded()
    {
        if (capturedHomePosition)
            return;

        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        homeAnchoredPosition = rectTransform.anchoredPosition;
        capturedHomePosition = true;
    }
}
