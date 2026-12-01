using System;
using UnityEngine;

/// <summary>
/// Stable clue identifiers shared by the investigation system and
/// StoryProgressionController.
/// </summary>
public static class InvestigationClueIds
{
    public const string Date = "CLUE_DATE";
    public const string Expense = "CLUE_EXPENSE";
    public const string Workers = "CLUE_WORKERS";
    public const string Seal = "CLUE_SEAL";
}

/// <summary>
/// Thin bridge between a successful evidence comparison and story progression.
/// It deliberately delegates duplicate protection and section restrictions to
/// StoryProgressionController, which remains the source of truth.
/// </summary>
[DisallowMultipleComponent]
public class ClueTracker : MonoBehaviour
{
    [Header("Required Reference")]
    [SerializeField] private StoryProgressionController storyProgression;

    /// <summary>Raised only when a clue is newly accepted by story progression.</summary>
    public event Action<string> OnClueRegistered;

    /// <summary>Raised when a new playthrough resets the clue state.</summary>
    public event Action OnCluesReset;

    public int FoundClueCount => storyProgression != null
        ? storyProgression.FoundClueCount
        : 0;

    public int RequiredClueCount => storyProgression != null
        ? storyProgression.RequiredClueCount
        : 0;

    private void OnEnable()
    {
        SubscribeToProgression();
    }

    private void OnDisable()
    {
        UnsubscribeFromProgression();
    }

    private void OnValidate()
    {
        if (storyProgression == null)
        {
            Debug.LogWarning(
                "ClueTracker: StoryProgressionController reference is not assigned.",
                this
            );
        }
    }

    /// <summary>
    /// Tries to register one of the four known clues. This should only be called
    /// after EvidenceController has validated the document pair.
    /// </summary>
    public bool TryRegisterClue(string clueId)
    {
        if (storyProgression == null)
        {
            Debug.LogError("ClueTracker: StoryProgressionController is missing.", this);
            return false;
        }

        string normalizedId = NormalizeId(clueId);
        if (!IsKnownClue(normalizedId))
        {
            Debug.LogWarning(
                "ClueTracker: Unknown clue ID '" + normalizedId + "'. Registration rejected.",
                this
            );
            return false;
        }

        // Narrative gate: Morning is reserved for the first date discrepancy.
        // The remaining supporting-document clues become available in Midday.
        if (storyProgression.CurrentSection == StorySection.Morning &&
            normalizedId != InvestigationClueIds.Date)
        {
            Debug.LogWarning(
                "ClueTracker: Only CLUE_DATE can be registered during Morning. " +
                "The other supporting clues are available during Midday.",
                this
            );
            return false;
        }

        if (storyProgression.CurrentSection != StorySection.Morning &&
            storyProgression.CurrentSection != StorySection.Midday)
        {
            Debug.LogWarning(
                "ClueTracker: Clues can only be registered during Morning or Midday.",
                this
            );
            return false;
        }

        bool registered = storyProgression.RegisterClueFound(normalizedId);
        if (!registered)
        {
            Debug.Log(
                "ClueTracker: Clue was not newly registered: " + normalizedId + ".",
                this
            );
            return false;
        }

        Debug.Log(
            "ClueTracker: New clue accepted: " + normalizedId +
            " (" + FoundClueCount + "/" + RequiredClueCount + ").",
            this
        );

        OnClueRegistered?.Invoke(normalizedId);
        return true;
    }

    public bool HasFoundClue(string clueId)
    {
        if (storyProgression == null)
            return false;

        string normalizedId = NormalizeId(clueId);
        return IsKnownClue(normalizedId) && storyProgression.HasFoundClue(normalizedId);
    }

    private void SubscribeToProgression()
    {
        if (storyProgression == null)
            return;

        storyProgression.OnProgressReset -= HandleProgressReset;
        storyProgression.OnProgressReset += HandleProgressReset;
    }

    private void UnsubscribeFromProgression()
    {
        if (storyProgression != null)
            storyProgression.OnProgressReset -= HandleProgressReset;
    }

    private void HandleProgressReset()
    {
        OnCluesReset?.Invoke();
        Debug.Log("ClueTracker: Clue state reset for a new playthrough.", this);
    }

    private static bool IsKnownClue(string clueId)
    {
        return clueId == InvestigationClueIds.Date ||
               clueId == InvestigationClueIds.Expense ||
               clueId == InvestigationClueIds.Workers ||
               clueId == InvestigationClueIds.Seal;
    }

    private static string NormalizeId(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToUpperInvariant();
    }
}
