using System;
using UnityEngine;

/// <summary>
/// Narrative ending selected after StoryProgressionController accepts the
/// player's Final Verdict.
/// </summary>
public enum GameEnding
{
    TheReport = 0,
    TheConfidant = 1,
    Stay = 2
}

/// <summary>
/// Result of the investigation objective. A failed verdict does not stop the
/// narrative; it only restricts the player to The Report ending.
/// </summary>
public enum InvestigationOutcome
{
    NotSubmitted = 0,
    Success = 1,
    Failed = 2
}

/// <summary>
/// Resolves one of The Last Report's three endings from the final report
/// selection and the Trust value captured at that moment.
///
/// Source rule used for this implementation:
/// - Report A (incorrect) -> The Report, regardless of Trust.
/// - Report B + Trust 0-1 -> The Report.
/// - Report B + Trust 2-3 -> The Confidant.
/// - Report B + Trust 4 -> Stay.
///
/// The detailed conditions and example in the final Trust section of the
/// current narrative script are used. The contradictory summary table
/// (which mentions values 5-6) remains a team decision to reconcile.
/// </summary>
[DisallowMultipleComponent]
public class EndingResolver : MonoBehaviour
{
    [Header("Required References")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private TrustManager trustManager;

    [Header("Ending Thresholds")]
    [Tooltip("Highest Trust value supported by the current narrative rules.")]
    [SerializeField] private int maximumSupportedTrust = 4;

    [Tooltip("Maximum raw Trust from the current local dialogue choices.")]
    [SerializeField] private int maximumRawTrust = 15;

    [Tooltip("Trust values from zero through this value resolve to The Report when Report B is correct.")]
    [SerializeField] private int reportTrustMaximum = 1;

    [Tooltip("Minimum Trust required for The Confidant.")]
    [SerializeField] private int confidantTrustMinimum = 2;

    [Tooltip("Maximum Trust allowed for The Confidant.")]
    [SerializeField] private int confidantTrustMaximum = 3;

    [Tooltip("Exact Trust value required for Stay.")]
    [SerializeField] private int stayTrustRequired = 4;

    [Header("Runtime Result (Read Only During Play Mode)")]
    [SerializeField] private bool hasResolved;
    [SerializeField] private GameEnding currentEnding = GameEnding.TheReport;
    [SerializeField] private InvestigationOutcome currentOutcome = InvestigationOutcome.NotSubmitted;
    [SerializeField] private int trustAtResolution;
    [SerializeField] private FinalVerdict submittedVerdict = FinalVerdict.NotSubmitted;

    /// <summary>Raised once when the investigation result is determined.</summary>
    public event Action<InvestigationOutcome> OnInvestigationOutcomeResolved;

    /// <summary>Raised once when one of the three narrative endings is selected.</summary>
    public event Action<GameEnding> OnEndingResolved;

    /// <summary>Raised when the resolver is reset for a new playthrough.</summary>
    public event Action OnEndingResolutionReset;

    public bool HasResolved => hasResolved;
    public GameEnding CurrentEnding => currentEnding;
    public InvestigationOutcome CurrentOutcome => currentOutcome;
    public int TrustAtResolution => trustAtResolution;
    public FinalVerdict SubmittedVerdict => submittedVerdict;

    private void OnEnable()
    {
        SubscribeToStoryProgression();
    }

    private void OnDisable()
    {
        UnsubscribeFromStoryProgression();
    }

    private void OnValidate()
    {
        ValidateThresholds();
    }

    private void SubscribeToStoryProgression()
    {
        if (storyProgression == null)
        {
            Debug.LogError(
                "EndingResolver: StoryProgressionController reference is not assigned.",
                this
            );
            return;
        }

        // Remove first to prevent duplicate subscriptions if this method is called again.
        storyProgression.OnFinalVerdictSubmitted -= HandleFinalVerdictSubmitted;
        storyProgression.OnProgressReset -= ResetResolution;

        storyProgression.OnFinalVerdictSubmitted += HandleFinalVerdictSubmitted;
        storyProgression.OnProgressReset += ResetResolution;
    }

    private void UnsubscribeFromStoryProgression()
    {
        if (storyProgression == null)
            return;

        storyProgression.OnFinalVerdictSubmitted -= HandleFinalVerdictSubmitted;
        storyProgression.OnProgressReset -= ResetResolution;
    }

    /// <summary>
    /// Called automatically when StoryProgressionController accepts Report A or B.
    /// </summary>
    private void HandleFinalVerdictSubmitted(FinalVerdict verdict)
    {
        if (hasResolved)
        {
            Debug.LogWarning(
                "EndingResolver: An ending has already been resolved for this playthrough. Duplicate request ignored.",
                this
            );
            return;
        }

        if (verdict != FinalVerdict.ReportA && verdict != FinalVerdict.ReportB)
        {
            Debug.LogError(
                "EndingResolver: Cannot resolve an ending from an invalid Final Verdict: " + verdict,
                this
            );
            return;
        }

        submittedVerdict = verdict;

        if (trustManager != null)
        {
            int rawTrust = trustManager.GetTrust();

            if (rawTrust < 0 || rawTrust > maximumRawTrust || maximumRawTrust <= 0)
            {
                trustAtResolution = -1;
                Debug.LogError(
                    "EndingResolver: Raw Trust is outside the configured range 0-" +
                    maximumRawTrust + ". The Report ending will be used.",
                    this
                );
            }
            else
            {
                // Convert the local 0-15 Trust scale to the narrative 0-4 scale.
                trustAtResolution = Mathf.RoundToInt(
                    rawTrust * (float)maximumSupportedTrust / maximumRawTrust
                );
            }
        }
        else
        {
            trustAtResolution = 0;
            Debug.LogError(
                "EndingResolver: TrustManager reference is missing. Trust is treated as 0.",
                this
            );
        }

        currentOutcome = verdict == FinalVerdict.ReportB
            ? InvestigationOutcome.Success
            : InvestigationOutcome.Failed;

        currentEnding = DetermineEnding(verdict, trustAtResolution);
        hasResolved = true;

        Debug.Log(
            "EndingResolver: Investigation outcome = " + currentOutcome +
            ", verdict = " + submittedVerdict +
            ", Trust = " + trustAtResolution +
            ", ending = " + currentEnding + ".",
            this
        );

        OnInvestigationOutcomeResolved?.Invoke(currentOutcome);
        OnEndingResolved?.Invoke(currentEnding);
    }

    private GameEnding DetermineEnding(FinalVerdict verdict, int trust)
    {
        // An incorrect report always locks the player to the professional ending.
        if (verdict == FinalVerdict.ReportA)
            return GameEnding.TheReport;

        // The answer key identifies Report B as correct.
        if (verdict != FinalVerdict.ReportB)
            return GameEnding.TheReport;

        // Out-of-range Trust usually means test values or dialogue rewards have
        // not yet been replaced with the final narrative configuration. Fail safely.
        if (trust < 0 || trust > maximumSupportedTrust)
        {
            Debug.LogError(
                "EndingResolver: Trust value " + trust + " is outside the supported range 0-" +
                maximumSupportedTrust + ". The Report ending is selected until Trust configuration is corrected.",
                this
            );
            return GameEnding.TheReport;
        }

        if (trust <= reportTrustMaximum)
            return GameEnding.TheReport;

        if (trust >= confidantTrustMinimum && trust <= confidantTrustMaximum)
            return GameEnding.TheConfidant;

        if (trust == stayTrustRequired)
            return GameEnding.Stay;

        // Defensive fallback for a gap in threshold configuration.
        Debug.LogError(
            "EndingResolver: Trust value " + trust + " does not match any configured ending threshold. " +
            "The Report ending is selected as a safe fallback.",
            this
        );
        return GameEnding.TheReport;
    }

    /// <summary>
    /// Resets the result when StoryProgressionController starts a new playthrough.
    /// </summary>
    public void ResetResolution()
    {
        hasResolved = false;
        currentEnding = GameEnding.TheReport;
        currentOutcome = InvestigationOutcome.NotSubmitted;
        trustAtResolution = 0;
        submittedVerdict = FinalVerdict.NotSubmitted;

        Debug.Log("EndingResolver: Ending resolution reset for a new playthrough.", this);
        OnEndingResolutionReset?.Invoke();
    }

    private void ValidateThresholds()
    {
        if (maximumSupportedTrust < 0)
            maximumSupportedTrust = 0;

        bool isValid =
            reportTrustMaximum >= 0 &&
            confidantTrustMinimum == reportTrustMaximum + 1 &&
            confidantTrustMaximum >= confidantTrustMinimum &&
            stayTrustRequired == confidantTrustMaximum + 1 &&
            stayTrustRequired == maximumSupportedTrust;

        if (!isValid)
        {
            Debug.LogWarning(
                "EndingResolver: Ending thresholds should form a continuous range. " +
                "Expected defaults: Report 0-1, Confidant 2-3, Stay 4.",
                this
            );
        }
    }

    /// <summary>Returns a display title suitable for an Ending UI.</summary>
    public static string GetEndingTitle(GameEnding ending)
    {
        switch (ending)
        {
            case GameEnding.TheReport:
                return "THE REPORT";
            case GameEnding.TheConfidant:
                return "THE CONFIDANT";
            case GameEnding.Stay:
                return "STAY";
            default:
                return "THE REPORT";
        }
    }

    /// <summary>Returns the narrative subtitle used in the script.</summary>
    public static string GetEndingSubtitle(GameEnding ending)
    {
        switch (ending)
        {
            case GameEnding.TheReport:
                return "Professional One";
            case GameEnding.TheConfidant:
                return "Companion One";
            case GameEnding.Stay:
                return "Beloved One";
            default:
                return "Professional One";
        }
    }
}
