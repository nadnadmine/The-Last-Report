using TMPro;
using UnityEngine;

/// <summary>
/// Presents the accepted Final Verdict and the ending selected by EndingResolver.
/// This component observes EndingResolver events; it does not calculate or submit
/// verdicts and must not call EndingResolver manually.
/// </summary>
[DisallowMultipleComponent]
public class InvestigationOutcomeController : MonoBehaviour
{
    [Header("Required Reference")]
    [SerializeField] private EndingResolver endingResolver;

    [Header("Result UI")]
    [SerializeField] private GameObject endingResultPanel;
    [SerializeField] private GameObject finalVerdictPanel;
    [SerializeField] private TMP_Text outcomeTitleText;
    [SerializeField] private TMP_Text outcomeDescriptionText;
    [SerializeField] private TMP_Text resolvedEndingTitleText;
    [SerializeField] private TMP_Text resolvedEndingSubtitleText;
    [SerializeField] private TMP_Text verdictSummaryText;
    [SerializeField] private TMP_Text trustSummaryText;

    [Header("Display Settings")]
    [Min(0)]
    [SerializeField] private int maximumDisplayTrust = 4;
    [SerializeField] private bool hideFinalVerdictPanelWhenEndingIsShown = true;

    private InvestigationOutcome latestOutcome = InvestigationOutcome.NotSubmitted;

    private void Awake()
    {
        if (endingResultPanel != null)
            endingResultPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (endingResolver == null)
        {
            Debug.LogError(
                "InvestigationOutcomeController: EndingResolver reference belum dihubungkan.",
                this
            );
            return;
        }

        endingResolver.OnInvestigationOutcomeResolved -= HandleInvestigationOutcomeResolved;
        endingResolver.OnEndingResolved -= HandleEndingResolved;
        endingResolver.OnEndingResolutionReset -= HandleEndingResolutionReset;

        endingResolver.OnInvestigationOutcomeResolved += HandleInvestigationOutcomeResolved;
        endingResolver.OnEndingResolved += HandleEndingResolved;
        endingResolver.OnEndingResolutionReset += HandleEndingResolutionReset;

        // Supports enabling this UI after an ending has already been resolved.
        if (endingResolver.HasResolved)
        {
            latestOutcome = endingResolver.CurrentOutcome;
            ShowResolvedEnding(endingResolver.CurrentEnding);
        }
        else if (endingResultPanel != null)
        {
            endingResultPanel.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (endingResolver == null)
            return;

        endingResolver.OnInvestigationOutcomeResolved -= HandleInvestigationOutcomeResolved;
        endingResolver.OnEndingResolved -= HandleEndingResolved;
        endingResolver.OnEndingResolutionReset -= HandleEndingResolutionReset;
    }

    private void OnValidate()
    {
        if (maximumDisplayTrust < 0)
            maximumDisplayTrust = 0;

        if (endingResolver == null)
        {
            Debug.LogWarning(
                "InvestigationOutcomeController: Assign EndingResolver in the Inspector.",
                this
            );
        }
    }

    private void HandleInvestigationOutcomeResolved(InvestigationOutcome outcome)
    {
        latestOutcome = outcome;
    }

    private void HandleEndingResolved(GameEnding ending)
    {
        ShowResolvedEnding(ending);
    }

    private void ShowResolvedEnding(GameEnding ending)
    {
        if (endingResolver == null)
            return;

        FinalVerdict verdict = endingResolver.SubmittedVerdict;
        int trust = endingResolver.TrustAtResolution;

        if (outcomeTitleText != null)
        {
            outcomeTitleText.text = latestOutcome == InvestigationOutcome.Success
                ? "INVESTIGATION COMPLETED"
                : latestOutcome == InvestigationOutcome.Failed
                    ? "VERDICT INCORRECT"
                    : "INVESTIGATION RESULT";
        }

        if (outcomeDescriptionText != null)
        {
            outcomeDescriptionText.text = verdict == FinalVerdict.ReportB
                ? "Laporan B sesuai dengan bukti pendukung yang telah diperiksa."
                : verdict == FinalVerdict.ReportA
                    ? "Laporan A tidak sesuai dengan bukti pendukung. Cerita tetap berlanjut, tetapi ending terbaik terkunci."
                    : "Hasil investigasi belum memiliki Final Verdict yang valid.";
        }

        if (resolvedEndingTitleText != null)
            resolvedEndingTitleText.text = EndingResolver.GetEndingTitle(ending);

        if (resolvedEndingSubtitleText != null)
            resolvedEndingSubtitleText.text = EndingResolver.GetEndingSubtitle(ending);

        if (verdictSummaryText != null)
        {
            string verdictLabel = verdict == FinalVerdict.ReportB
                ? "Laporan B (Benar)"
                : verdict == FinalVerdict.ReportA
                    ? "Laporan A (Salah)"
                    : "Belum dikirim";
            verdictSummaryText.text = "Final Verdict: " + verdictLabel;
        }

        if (trustSummaryText != null)
            trustSummaryText.text = "Trust Daendels: " + trust + " / " + maximumDisplayTrust;

        if (hideFinalVerdictPanelWhenEndingIsShown && finalVerdictPanel != null)
            finalVerdictPanel.SetActive(false);

        if (endingResultPanel != null)
            endingResultPanel.SetActive(true);

        Debug.Log(
            "InvestigationOutcomeController: Displaying " + latestOutcome +
            " / " + EndingResolver.GetEndingTitle(ending) +
            " (Verdict: " + verdict + ", Trust: " + trust + ").",
            this
        );
    }

    private void HandleEndingResolutionReset()
    {
        latestOutcome = InvestigationOutcome.NotSubmitted;

        if (endingResultPanel != null)
            endingResultPanel.SetActive(false);

        if (finalVerdictPanel != null)
            finalVerdictPanel.SetActive(false);

        if (outcomeTitleText != null)
            outcomeTitleText.text = string.Empty;

        if (outcomeDescriptionText != null)
            outcomeDescriptionText.text = string.Empty;

        if (resolvedEndingTitleText != null)
            resolvedEndingTitleText.text = string.Empty;

        if (resolvedEndingSubtitleText != null)
            resolvedEndingSubtitleText.text = string.Empty;

        if (verdictSummaryText != null)
            verdictSummaryText.text = string.Empty;

        if (trustSummaryText != null)
            trustSummaryText.text = string.Empty;

        Debug.Log("InvestigationOutcomeController: Result UI reset for a new playthrough.", this);
    }
}
