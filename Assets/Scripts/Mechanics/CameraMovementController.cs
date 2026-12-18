using UnityEngine;

/// <summary>
/// Provides smooth cinematic 2D camera movement for The Last Report:
/// subtle cursor parallax, gentle ambient breathing drift, section-based zoom/framing
/// (Morning, Midday, Afternoon, Night), and a brief zoom pulse when a clue is discovered.
/// Clamped strictly within the 16x9 background bounds so empty edges never appear.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CameraMovementController : MonoBehaviour
{
    [Header("Core Reference - Optional")]
    [SerializeField] private StoryProgressionController storyProgression;

    [Header("World Background Bounds")]
    [SerializeField] private float backgroundHalfWidth = 8f;
    [SerializeField] private float backgroundHalfHeight = 4.5f;

    [Header("Section Orthographic Zoom")]
    [SerializeField] private float morningOrthoSize = 4.32f;
    [SerializeField] private float middayOrthoSize = 4.20f;
    [SerializeField] private float afternoonOrthoSize = 3.98f;
    [SerializeField] private float nightOrthoSize = 4.08f;

    [Header("Parallax & Ambient Drift")]
    [SerializeField] private float mouseParallaxX = 0.24f;
    [SerializeField] private float mouseParallaxY = 0.12f;
    [SerializeField] private float ambientDriftAmplitude = 0.04f;
    [SerializeField] private float ambientDriftSpeed = 0.45f;
    [SerializeField] private float positionSmoothSpeed = 3.5f;
    [SerializeField] private float zoomSmoothSpeed = 2.8f;

    [Header("Clue Discovery Pulse")]
    [SerializeField] private float clueZoomImpulse = 0.16f;
    [SerializeField] private float cluePulseDuration = 0.65f;

    private Camera targetCamera;
    private float baseCameraZ = -10f;
    private float targetOrthoSize = 4.32f;
    private Vector2 sectionFocusOffset = Vector2.zero;
    private float cluePulseTimer;
    private float driftTime;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
        baseCameraZ = transform.position.z;
        targetOrthoSize = morningOrthoSize;
    }

    private void OnEnable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnClueFound -= HandleClueFound;
            storyProgression.OnProgressReset -= HandleProgressReset;
            storyProgression.OnSectionChanged += HandleSectionChanged;
            storyProgression.OnClueFound += HandleClueFound;
            storyProgression.OnProgressReset += HandleProgressReset;
        }
    }

    private void OnDisable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnClueFound -= HandleClueFound;
            storyProgression.OnProgressReset -= HandleProgressReset;
        }
    }

    private void Start()
    {
        if (storyProgression != null)
            ApplySectionFraming(storyProgression.CurrentSection);
    }

    private void Update()
    {
        if (targetCamera == null || !targetCamera.orthographic || PauseMenuController.IsGamePaused)
            return;

        float dt = Time.deltaTime;
        driftTime += dt * ambientDriftSpeed;

        float pulseOffset = 0f;
        if (cluePulseTimer > 0f)
        {
            cluePulseTimer = Mathf.Max(0f, cluePulseTimer - dt);
            float normalized = cluePulseTimer / Mathf.Max(0.01f, cluePulseDuration);
            pulseOffset = -clueZoomImpulse * Mathf.Sin(normalized * Mathf.PI);
        }

        float desiredSize = Mathf.Clamp(targetOrthoSize + pulseOffset, 3.5f, backgroundHalfHeight);
        targetCamera.orthographicSize = Mathf.Lerp(
            targetCamera.orthographicSize,
            desiredSize,
            1f - Mathf.Exp(-zoomSmoothSpeed * dt)
        );

        Vector2 normalizedPointer = GetNormalizedPointerOffset();
        Vector2 ambientOffset = new Vector2(
            Mathf.Sin(driftTime) * ambientDriftAmplitude,
            Mathf.Cos(driftTime * 0.7f) * (ambientDriftAmplitude * 0.6f)
        );

        Vector2 desiredPosition = sectionFocusOffset +
                                  new Vector2(normalizedPointer.x * mouseParallaxX, normalizedPointer.y * mouseParallaxY) +
                                  ambientOffset;

        Vector2 clampedPosition = ClampToBackgroundBounds(desiredPosition, targetCamera.orthographicSize);

        Vector3 current = transform.position;
        float smoothFactor = 1f - Mathf.Exp(-positionSmoothSpeed * dt);
        float nextX = Mathf.Lerp(current.x, clampedPosition.x, smoothFactor);
        float nextY = Mathf.Lerp(current.y, clampedPosition.y, smoothFactor);
        transform.position = new Vector3(nextX, nextY, baseCameraZ);
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        ApplySectionFraming(newSection);
    }

    private void HandleClueFound(string clueId)
    {
        cluePulseTimer = cluePulseDuration;
    }

    private void HandleProgressReset()
    {
        cluePulseTimer = 0f;
        ApplySectionFraming(StorySection.Morning);
    }

    private void ApplySectionFraming(StorySection section)
    {
        switch (section)
        {
            case StorySection.Morning:
                targetOrthoSize = morningOrthoSize;
                sectionFocusOffset = new Vector2(0f, 0f);
                break;

            case StorySection.Midday:
                targetOrthoSize = middayOrthoSize;
                sectionFocusOffset = new Vector2(-0.10f, 0.04f);
                break;

            case StorySection.Afternoon:
                targetOrthoSize = afternoonOrthoSize;
                sectionFocusOffset = new Vector2(0.18f, 0.06f);
                break;

            case StorySection.Night:
                targetOrthoSize = nightOrthoSize;
                sectionFocusOffset = new Vector2(0.12f, 0.03f);
                break;

            case StorySection.Completed:
                targetOrthoSize = morningOrthoSize;
                sectionFocusOffset = Vector2.zero;
                break;
        }
    }

    private static Vector2 GetNormalizedPointerOffset()
    {
        if (Screen.width <= 0 || Screen.height <= 0)
            return Vector2.zero;

        Vector3 mouse = Input.mousePosition;
        float nx = Mathf.Clamp((mouse.x / Screen.width) * 2f - 1f, -1f, 1f);
        float ny = Mathf.Clamp((mouse.y / Screen.height) * 2f - 1f, -1f, 1f);
        return new Vector2(nx, ny);
    }

    private Vector2 ClampToBackgroundBounds(Vector2 desired, float orthoSize)
    {
        float halfH = orthoSize;
        float halfW = orthoSize * targetCamera.aspect;

        float maxX = Mathf.Max(0f, backgroundHalfWidth - halfW);
        float maxY = Mathf.Max(0f, backgroundHalfHeight - halfH);

        return new Vector2(
            Mathf.Clamp(desired.x, -maxX, maxX),
            Mathf.Clamp(desired.y, -maxY, maxY)
        );
    }
}
