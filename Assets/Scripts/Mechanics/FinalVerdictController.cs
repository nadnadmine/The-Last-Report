using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Coordinates the Final Verdict UI and submits the selected report to
/// StoryProgressionController. EndingResolver receives the verdict through
/// StoryProgressionController.OnFinalVerdictSubmitted; this class does not
/// resolve endings directly.
/// </summary>
[DisallowMultipleComponent]
public class FinalVerdictController : MonoBehaviour
{
    [Header("Required Reference")]
    [SerializeField] private StoryProgressionController storyProgression;

    [Header("Final Verdict UI")]
    [SerializeField] private GameObject finalVerdictPanel;
    [SerializeField] private GameObject reportSelectionArea;
    [SerializeField] private GameObject verdictFeedbackPanel;
    [SerializeField] private TMP_Text verdictFeedbackTitleText;
    [SerializeField] private TMP_Text verdictFeedbackDescriptionText;
    [SerializeField] private TMP_Text interactionStatusText;

    [Header("Investigation UI - Optional")]
    [SerializeField] private GameObject documentInvestigationPanel;
    [SerializeField] private GameObject documentInspectionPanel;
    [SerializeField] private DocumentController documentController;

    [Header("Draggable Report Cards")]
    [SerializeField] private VerdictDraggableCard reportACard;
    [SerializeField] private VerdictDraggableCard reportBCard;

    [Header("Behaviour")]
    [Tooltip("Show the Final Verdict panel only when StoryProgressionController enters Night.")]
    [SerializeField] private bool showPanelOnlyAtNight = true;

    private bool hasSubmittedVerdict;

    public event Action<FinalVerdict> OnVerdictAccepted;

    public bool HasSubmittedVerdict => hasSubmittedVerdict;

    private void OnEnable()
    {
        if (storyProgression == null)
        {
            Debug.LogError(
                "FinalVerdictController: StoryProgressionController belum dihubungkan.",
                this
            );
            return;
        }

        storyProgression.OnSectionChanged -= HandleSectionChanged;
        storyProgression.OnProgressReset -= HandleProgressReset;
        storyProgression.OnSectionChanged += HandleSectionChanged;
        storyProgression.OnProgressReset += HandleProgressReset;

        RefreshPanelForCurrentSection();
    }

    private void OnDisable()
    {
        if (storyProgression == null)
            return;

        storyProgression.OnSectionChanged -= HandleSectionChanged;
        storyProgression.OnProgressReset -= HandleProgressReset;
    }

    private void Awake()
    {
        if (verdictFeedbackPanel != null)
            verdictFeedbackPanel.SetActive(false);
    }

    private void OnValidate()
    {
        if (storyProgression == null)
        {
            Debug.LogWarning(
                "FinalVerdictController: Assign StoryProgressionController in the Inspector.",
                this
            );
        }
    }

    /// <summary>
    /// Called by VerdictDraggableCard before a drag starts.
    /// The final report can only be submitted during Night, after all required clues.
    /// </summary>
    public bool CanBeginDrag()
    {
        if (storyProgression == null)
        {
            SetInteractionStatus("StoryProgressionController belum dihubungkan.");
            return false;
        }

        if (hasSubmittedVerdict || storyProgression.CurrentVerdict != FinalVerdict.NotSubmitted)
        {
            SetInteractionStatus("Final Verdict sudah dikirim.");
            return false;
        }

        if (storyProgression.CurrentSection != StorySection.Night)
        {
            SetInteractionStatus("Final Verdict hanya tersedia pada Night Section.");
            return false;
        }

        if (storyProgression.FoundClueCount < storyProgression.RequiredClueCount)
        {
            SetInteractionStatus(
                "Selesaikan seluruh petunjuk investigasi terlebih dahulu (" +
                storyProgression.FoundClueCount + "/" + storyProgression.RequiredClueCount + ")."
            );
            return false;
        }

        return true;
    }

    /// <summary>
    /// Called by VerdictDropZone when a report card is dropped onto Daendels.
    /// Returns true only if StoryProgressionController accepts the submission.
    /// </summary>
    public bool TrySubmitVerdict(FinalVerdict verdict)
    {
        if (storyProgression == null)
        {
            SetInteractionStatus("StoryProgressionController belum dihubungkan.");
            Debug.LogError("FinalVerdictController: StoryProgressionController reference is missing.", this);
            return false;
        }

        if (verdict != FinalVerdict.ReportA && verdict != FinalVerdict.ReportB)
        {
            SetInteractionStatus("Laporan yang dijatuhkan tidak dikenali.");
            Debug.LogWarning("FinalVerdictController: Invalid report selection: " + verdict, this);
            return false;
        }

        if (!CanBeginDrag())
            return false;

        bool accepted = storyProgression.SubmitFinalVerdict(verdict);
        if (!accepted)
        {
            // StoryProgressionController is the final authority for section,
            // duplicate-submission, and required-clue validation.
            SetInteractionStatus("Keputusan belum dapat diterima. Periksa section dan progress investigasi.");
            return false;
        }

        hasSubmittedVerdict = true;
        ShowVerdictFeedback(verdict);
        OnVerdictAccepted?.Invoke(verdict);

        Debug.Log("FinalVerdictController: Final Verdict accepted: " + verdict + ".", this);
        return true;
    }

    /// <summary>Called by a draggable card after its pointer drag has ended.</summary>
    public void HandleCardDragEnded(bool wasAccepted)
    {
        if (wasAccepted)
            SetReportCardsLocked(true);
    }

    private void ShowVerdictFeedback(FinalVerdict verdict)
    {
        if (reportSelectionArea != null)
            reportSelectionArea.SetActive(true);

        if (verdictFeedbackPanel != null)
            verdictFeedbackPanel.SetActive(true);

        if (verdict == FinalVerdict.ReportB)
        {
            if (verdictFeedbackTitleText != null)
                verdictFeedbackTitleText.text = "INVESTIGATION COMPLETED";

            if (verdictFeedbackDescriptionText != null)
            {
                verdictFeedbackDescriptionText.text =
                    "Laporan B sesuai dengan bukti pendukung yang telah diperiksa.";
            }

            SetInteractionStatus("Laporan B berhasil diserahkan kepada Daendels.");
        }
        else
        {
            if (verdictFeedbackTitleText != null)
                verdictFeedbackTitleText.text = "VERDICT INCORRECT";

            if (verdictFeedbackDescriptionText != null)
            {
                verdictFeedbackDescriptionText.text =
                    "Laporan A tidak sesuai dengan bukti pendukung. Cerita tetap berlanjut, " +
                    "tetapi ending terbaik terkunci.";
            }

            SetInteractionStatus("Laporan A telah diserahkan. Keputusan akhir tercatat sebagai salah.");
        }
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        if (newSection == StorySection.Night)
        {
            HideInvestigationUI();
            ResetReportCardsToHome();

            if (finalVerdictPanel != null)
                finalVerdictPanel.SetActive(true);

            if (reportSelectionArea != null)
                reportSelectionArea.SetActive(true);

            if (verdictFeedbackPanel != null)
                verdictFeedbackPanel.SetActive(false);

            SetInteractionStatus("Seret laporan yang paling valid ke arah Daendels.");
        }
        else if (newSection == StorySection.Completed)
        {
            HideInvestigationUI();
        }
        else
        {
            if (showPanelOnlyAtNight && finalVerdictPanel != null)
            {
                // Keep the panel visible after a verdict is accepted so its result
                // feedback remains visible while StoryProgression moves to Completed.
                finalVerdictPanel.SetActive(false);
            }

            RestoreInvestigationUI(false);
        }
    }

    private void HandleProgressReset()
    {
        hasSubmittedVerdict = false;
        ResetReportCardsToHome();

        if (verdictFeedbackPanel != null)
            verdictFeedbackPanel.SetActive(false);

        if (reportSelectionArea != null)
            reportSelectionArea.SetActive(true);

        if (finalVerdictPanel != null)
        {
            finalVerdictPanel.SetActive(
                !showPanelOnlyAtNight && storyProgression != null &&
                storyProgression.CurrentSection == StorySection.Night
            );
        }

        RestoreInvestigationUI(true);
        SetInteractionStatus("Final Verdict akan tersedia pada Night Section.");
    }

    private void RefreshPanelForCurrentSection()
    {
        if (storyProgression == null)
            return;

        bool isNight = storyProgression.CurrentSection == StorySection.Night;
        bool isCompleted = storyProgression.CurrentSection == StorySection.Completed;

        if (showPanelOnlyAtNight && finalVerdictPanel != null)
            finalVerdictPanel.SetActive(isNight);

        if (isNight || isCompleted)
            HideInvestigationUI();
        else
            RestoreInvestigationUI(false);
    }

    private void HideInvestigationUI()
    {
        if (documentController != null)
            documentController.CloseDocument();

        if (documentInspectionPanel != null)
            documentInspectionPanel.SetActive(false);

        if (documentInvestigationPanel != null)
            documentInvestigationPanel.SetActive(false);
    }

    private void RestoreInvestigationUI(bool closeOpenDocument)
    {
        if (closeOpenDocument)
        {
            if (documentController != null)
                documentController.CloseDocument();

            if (documentInspectionPanel != null)
                documentInspectionPanel.SetActive(false);
        }

        if (documentInvestigationPanel != null)
            documentInvestigationPanel.SetActive(true);
    }

    private void ResetReportCardsToHome()
    {
        if (reportACard != null)
            reportACard.ResetToHome();

        if (reportBCard != null)
            reportBCard.ResetToHome();
    }

    private void SetReportCardsLocked(bool locked)
    {
        if (reportACard != null)
            reportACard.SetLocked(locked);

        if (reportBCard != null)
            reportBCard.SetLocked(locked);
    }

    private void SetInteractionStatus(string message)
    {
        if (interactionStatusText != null)
            interactionStatusText.text = message ?? string.Empty;
    }
}
