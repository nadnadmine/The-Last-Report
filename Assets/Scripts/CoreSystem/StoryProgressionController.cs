using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The four narrative sections of The Last Report.
/// </summary>
public enum StorySection
{
    Morning = 0,
    Midday = 1,
    Afternoon = 2,
    Night = 3,
    Completed = 4
}

/// <summary>
/// The player's final document selection.
/// Report B is the correct report according to the current script's answer key.
/// </summary>
public enum FinalVerdict
{
    NotSubmitted = 0,
    ReportA = 1,
    ReportB = 2
}

/// <summary>
/// Tracks section progression, required investigation clues, the Afternoon
/// confrontation milestone, and the final verdict.
///
/// This controller deliberately does not award Trust for inspecting documents.
/// Trust changes remain the responsibility of DialogueManager/TrustManager.
/// </summary>
public class StoryProgressionController : MonoBehaviour
{
    public const string ClueDate = "CLUE_DATE";
    public const string ClueExpense = "CLUE_EXPENSE";
    public const string ClueWorkers = "CLUE_WORKERS";
    public const string ClueSeal = "CLUE_SEAL";

    [Header("References")]
    [SerializeField] private TrustManager trustManager;
    [SerializeField] private ProgressionManager progressionManager;

    [Header("Story Progress")]
    [SerializeField] private StorySection currentSection = StorySection.Morning;
    [SerializeField] private string morningRequiredClueId = ClueDate;

    [Tooltip("All four clues must be registered before the player can leave Midday and submit a Final Verdict.")]
    [SerializeField] private string[] requiredClueIds =
    {
        ClueDate,
        ClueExpense,
        ClueWorkers,
        ClueSeal
    };

    [SerializeField] private bool requireAllCluesBeforeFinalVerdict = true;

    private readonly HashSet<string> foundClueIds =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    private bool afternoonConfrontationCompleted;
    private FinalVerdict finalVerdict = FinalVerdict.NotSubmitted;

    /// <summary>Raised when the active narrative section changes.</summary>
    public event Action<StorySection, StorySection> OnSectionChanged;

    /// <summary>Raised once for each newly registered required clue.</summary>
    public event Action<string> OnClueFound;

    /// <summary>Raised when a valid final verdict is submitted.</summary>
    public event Action<FinalVerdict> OnFinalVerdictSubmitted;

    /// <summary>Raised after the final verdict has been recorded and the story is completed.</summary>
    public event Action OnStoryCompleted;

    /// <summary>Raised after StartNewGame resets section, clues, verdict, and Trust.</summary>
    public event Action OnProgressReset;

    public StorySection CurrentSection => currentSection;
    public FinalVerdict CurrentVerdict => finalVerdict;
    public bool AfternoonConfrontationCompleted => afternoonConfrontationCompleted;
    public int FoundClueCount => foundClueIds.Count;
    public int RequiredClueCount => GetRequiredClueSet().Count;
    public bool IsStoryCompleted => currentSection == StorySection.Completed;

    private void Awake()
    {
        ValidateConfiguration();
    }

    private void Start()
    {
        ResolveProgressionManager();

        if (progressionManager != null)
            progressionManager.SyncSection(currentSection);
    }

    private void ResolveProgressionManager()
    {
        if (progressionManager != null)
            return;

        progressionManager = ProgressionManager.Instance;

        if (progressionManager == null)
            progressionManager = FindObjectOfType<ProgressionManager>();
    }

    private void OnValidate()
    {
        ValidateConfiguration();
    }

    /// <summary>
    /// Starts a fresh playthrough. Connect the Main Menu's Start Game button
    /// to this method when the gameplay scenes are assembled.
    /// </summary>
    public void StartNewGame()
    {
        StorySection previousSection = currentSection;

        foundClueIds.Clear();
        afternoonConfrontationCompleted = false;
        finalVerdict = FinalVerdict.NotSubmitted;
        currentSection = StorySection.Morning;

        if (trustManager != null)
        {
            trustManager.ResetTrust();
        }
        else
        {
            Debug.LogWarning(
                "StoryProgressionController: TrustManager is not assigned. " +
                "Story progress was reset, but Trust was not reset.",
                this
            );
        }

        ResolveProgressionManager();

        if (progressionManager != null)
            progressionManager.ResetProgress();

        if (previousSection != currentSection)
        {
            OnSectionChanged?.Invoke(previousSection, currentSection);
        }

        OnProgressReset?.Invoke();
        Debug.Log("StoryProgressionController: New game started at Morning.", this);
    }

    /// <summary>
    /// Registers a required investigation clue. Duplicate clues are ignored.
    /// This method never changes Trust.
    /// </summary>
    public bool RegisterClueFound(string clueId)
    {
        if (currentSection != StorySection.Morning && currentSection != StorySection.Midday)
        {
            Debug.LogWarning(
                "StoryProgressionController: Clues can only be registered during Morning or Midday.",
                this
            );
            return false;
        }

        string normalizedId = NormalizeId(clueId);
        if (string.IsNullOrEmpty(normalizedId))
        {
            Debug.LogWarning("StoryProgressionController: Clue ID cannot be empty.", this);
            return false;
        }

        HashSet<string> required = GetRequiredClueSet();
        if (!required.Contains(normalizedId))
        {
            Debug.LogWarning(
                "StoryProgressionController: '" + normalizedId +
                "' is not listed in Required Clue IDs. The clue was not registered.",
                this
            );
            return false;
        }

        if (!foundClueIds.Add(normalizedId))
        {
            Debug.Log("StoryProgressionController: Clue already registered: " + normalizedId, this);
            return false;
        }

        ResolveProgressionManager();

        if (progressionManager != null &&
            !progressionManager.RegisterClueFound(normalizedId))
        {
            foundClueIds.Remove(normalizedId);
            Debug.LogError(
                "StoryProgressionController: Clue gagal disinkronkan ke ProgressionManager.",
                this
            );
            return false;
        }

        Debug.Log(
            "StoryProgressionController: Clue found: " + normalizedId +
            " (" + foundClueIds.Count + "/" + required.Count + ").",
            this
        );
        OnClueFound?.Invoke(normalizedId);
        return true;
    }

    // Parameterless wrappers can be connected to Unity UI Events or other Inspector events.
    public void RegisterDateClueFound() => RegisterClueFound(ClueDate);
    public void RegisterExpenseClueFound() => RegisterClueFound(ClueExpense);
    public void RegisterWorkersClueFound() => RegisterClueFound(ClueWorkers);
    public void RegisterSealClueFound() => RegisterClueFound(ClueSeal);

    public bool HasFoundClue(string clueId)
    {
        string normalizedId = NormalizeId(clueId);
        return !string.IsNullOrEmpty(normalizedId) && foundClueIds.Contains(normalizedId);
    }

    /// <summary>
    /// Returns true when the current section's completion requirements are met.
    /// </summary>
    public bool CanAdvanceSection()
    {
        switch (currentSection)
        {
            case StorySection.Morning:
                return HasFoundClue(morningRequiredClueId);

            case StorySection.Midday:
                return HasAllRequiredClues();

            case StorySection.Afternoon:
                return afternoonConfrontationCompleted;

            case StorySection.Night:
            case StorySection.Completed:
            default:
                return false;
        }
    }

    /// <summary>
    /// Attempts to advance Morning -> Midday -> Afternoon -> Night.
    /// Night is completed through SubmitFinalVerdict instead.
    /// </summary>
    public bool TryAdvanceSection()
    {
        if (!CanAdvanceSection())
        {
            Debug.LogWarning(GetAdvanceBlockedReason(), this);
            return false;
        }

        StorySection nextSection;
        switch (currentSection)
        {
            case StorySection.Morning:
                nextSection = StorySection.Midday;
                break;
            case StorySection.Midday:
                nextSection = StorySection.Afternoon;
                break;
            case StorySection.Afternoon:
                nextSection = StorySection.Night;
                break;
            default:
                return false;
        }

        ChangeSection(nextSection);
        return true;
    }

    /// <summary>Parameterless wrapper for Button/UnityEvent connections.</summary>
    public void AdvanceSection()
    {
        TryAdvanceSection();
    }

    /// <summary>
    /// Marks the Afternoon confrontation as completed and advances to Night.
    /// Call this only after the Afternoon's final dialogue/choice has finished.
    /// </summary>
    public void CompleteAfternoonConfrontation()
    {
        if (currentSection != StorySection.Afternoon)
        {
            Debug.LogWarning(
                "StoryProgressionController: Afternoon confrontation can only be completed during Afternoon.",
                this
            );
            return;
        }

        afternoonConfrontationCompleted = true;
        TryAdvanceSection();
    }

    /// <summary>
    /// Records the final report selection. Report B is the correct answer.
    /// A valid verdict triggers EndingResolver through OnFinalVerdictSubmitted.
    /// </summary>
    public bool SubmitFinalVerdict(FinalVerdict verdict)
    {
        if (currentSection != StorySection.Night)
        {
            Debug.LogWarning(
                "StoryProgressionController: Final Verdict can only be submitted during Night.",
                this
            );
            return false;
        }

        if (finalVerdict != FinalVerdict.NotSubmitted)
        {
            Debug.LogWarning("StoryProgressionController: A Final Verdict has already been submitted.", this);
            return false;
        }

        if (verdict != FinalVerdict.ReportA && verdict != FinalVerdict.ReportB)
        {
            Debug.LogWarning("StoryProgressionController: Invalid Final Verdict selection.", this);
            return false;
        }

        if (requireAllCluesBeforeFinalVerdict && !HasAllRequiredClues())
        {
            Debug.LogWarning(
                "StoryProgressionController: Final Verdict is locked. " +
                "All required investigation clues must be found first.",
                this
            );
            return false;
        }

        ResolveProgressionManager();

        if (progressionManager != null &&
            !progressionManager.SubmitFinalVerdict(verdict == FinalVerdict.ReportB))
        {
            Debug.LogWarning(
                "StoryProgressionController: ProgressionManager menolak Final Verdict.",
                this
            );
            return false;
        }

        finalVerdict = verdict;
        Debug.Log("StoryProgressionController: Final Verdict submitted: " + verdict, this);

        // EndingResolver subscribes to this event and resolves the correct ending.
        OnFinalVerdictSubmitted?.Invoke(finalVerdict);

        ChangeSection(StorySection.Completed);
        OnStoryCompleted?.Invoke();
        return true;
    }

    // Parameterless wrappers can be connected to Final Verdict drop-zone events.
    public void SubmitReportA() => SubmitFinalVerdict(FinalVerdict.ReportA);
    public void SubmitReportB() => SubmitFinalVerdict(FinalVerdict.ReportB);

    public string GetAdvanceBlockedReason()
    {
        switch (currentSection)
        {
            case StorySection.Morning:
                return "StoryProgressionController: Morning cannot advance until the date discrepancy clue (" +
                       NormalizeId(morningRequiredClueId) + ") is found.";

            case StorySection.Midday:
                return "StoryProgressionController: Midday cannot advance until all required clues are found. " +
                       "Current progress: " + foundClueIds.Count + "/" + RequiredClueCount + ".";

            case StorySection.Afternoon:
                return "StoryProgressionController: Afternoon cannot advance until the confrontation is completed.";

            case StorySection.Night:
                return "StoryProgressionController: Night ends by submitting the Final Verdict.";

            default:
                return "StoryProgressionController: The story is already completed.";
        }
    }

    private bool HasAllRequiredClues()
    {
        HashSet<string> required = GetRequiredClueSet();
        if (required.Count == 0)
            return false;

        foreach (string clueId in required)
        {
            if (!foundClueIds.Contains(clueId))
                return false;
        }

        return true;
    }

    private HashSet<string> GetRequiredClueSet()
    {
        HashSet<string> required = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (requiredClueIds == null)
            return required;

        foreach (string clueId in requiredClueIds)
        {
            string normalizedId = NormalizeId(clueId);
            if (!string.IsNullOrEmpty(normalizedId))
                required.Add(normalizedId);
        }

        return required;
    }

    private void ChangeSection(StorySection newSection)
    {
        if (currentSection == newSection)
            return;

        StorySection previousSection = currentSection;
        currentSection = newSection;

        ResolveProgressionManager();

        if (progressionManager != null)
            progressionManager.SyncSection(newSection);

        Debug.Log(
            "StoryProgressionController: Section changed from " + previousSection +
            " to " + currentSection + ".",
            this
        );

        OnSectionChanged?.Invoke(previousSection, currentSection);
    }

    private static string NormalizeId(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Trim();
    }

    private static string Normalized(string value)
    {
        return NormalizeId(value);
    }

    private void ValidateConfiguration()
    {
        if (string.IsNullOrWhiteSpace(morningRequiredClueId))
            morningRequiredClueId = ClueDate;

        if (requiredClueIds == null || requiredClueIds.Length == 0)
        {
            requiredClueIds = new[]
            {
                ClueDate,
                ClueExpense,
                ClueWorkers,
                ClueSeal
            };
        }

        HashSet<string> required = GetRequiredClueSet();
        string morningId = NormalizeId(morningRequiredClueId);

        if (!required.Contains(morningId))
        {
            Debug.LogWarning(
                "StoryProgressionController: Morning Required Clue ID is not included in Required Clue IDs. " +
                "Add it to the list or change the Morning ID.",
                this
            );
        }

        if (required.Count != requiredClueIds.Length)
        {
            Debug.LogWarning(
                "StoryProgressionController: Required Clue IDs contain empty or duplicate entries. " +
                "Only unique, non-empty IDs are counted.",
                this
            );
        }
    }
}
