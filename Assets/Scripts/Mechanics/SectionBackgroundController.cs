using UnityEngine;

/// <summary>
/// Displays the correct world-space background for each story section.
/// Uses StoryProgressionController events; it does not change story progress.
/// </summary>
[DisallowMultipleComponent]
public sealed class SectionBackgroundController : MonoBehaviour
{
    [Header("Required Reference")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private SpriteRenderer backgroundRenderer;

    [Header("Section Backgrounds")]
    [SerializeField] private Sprite morningBackground;
    [SerializeField] private Sprite middayBackground;
    [SerializeField] private Sprite afternoonBackground;
    [SerializeField] private Sprite nightBackground;

    private bool isSubscribed;

    private void OnEnable()
    {
        SubscribeToProgressionEvents();
    }

    private void Start()
    {
        if (storyProgression == null)
        {
            Debug.LogError(
                "SectionBackgroundController: StoryProgressionController is not assigned.",
                this
            );
            return;
        }

        if (backgroundRenderer == null)
        {
            Debug.LogError(
                "SectionBackgroundController: Background SpriteRenderer is not assigned.",
                this
            );
            return;
        }

        ApplySection(storyProgression.CurrentSection);
    }

    private void OnDisable()
    {
        UnsubscribeFromProgressionEvents();
    }

    private void SubscribeToProgressionEvents()
    {
        if (isSubscribed || storyProgression == null)
            return;

        storyProgression.OnSectionChanged += HandleSectionChanged;
        storyProgression.OnProgressReset += HandleProgressReset;
        isSubscribed = true;
    }

    private void UnsubscribeFromProgressionEvents()
    {
        if (!isSubscribed || storyProgression == null)
            return;

        storyProgression.OnSectionChanged -= HandleSectionChanged;
        storyProgression.OnProgressReset -= HandleProgressReset;
        isSubscribed = false;
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        ApplySection(newSection);
    }

    private void HandleProgressReset()
    {
        ApplySection(StorySection.Morning);
    }

    private void ApplySection(StorySection section)
    {
        if (backgroundRenderer == null)
            return;

        // Keep the Night world background while the ending presentation takes over.
        if (section == StorySection.Completed)
            return;

        Sprite selectedBackground = null;

        switch (section)
        {
            case StorySection.Morning:
                selectedBackground = morningBackground;
                break;
            case StorySection.Midday:
                selectedBackground = middayBackground;
                break;
            case StorySection.Afternoon:
                selectedBackground = afternoonBackground;
                break;
            case StorySection.Night:
                selectedBackground = nightBackground;
                break;
        }

        if (selectedBackground == null)
        {
            Debug.LogWarning(
                "SectionBackgroundController: No background is assigned for section " +
                section + ". The previous background will remain visible.",
                this
            );
            return;
        }

        backgroundRenderer.sprite = selectedBackground;
        Debug.Log("SectionBackgroundController: Background changed to " + section + ".", this);
    }

    private void OnValidate()
    {
        // Keep the controller safe when references are changed in the Inspector.
        if (Application.isPlaying && isActiveAndEnabled && isSubscribed)
        {
            UnsubscribeFromProgressionEvents();
            SubscribeToProgressionEvents();
        }
    }
}
