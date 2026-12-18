using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class EvidenceComparisonRule
{
    public string firstDocumentId;
    public string secondDocumentId;
    public string clueId;
    public string findingTitle;

    [TextArea(2, 5)]
    public string findingDescription;
}

/// <summary>
/// Lets the player compare two selected documents. Only explicitly configured
/// document pairs can register a clue. Incorrect pairs never change Trust or progress.
/// </summary>
[DisallowMultipleComponent]
public class EvidenceController : MonoBehaviour
{
    [Header("Required References")]
    [SerializeField] private DocumentController documentController;
    [SerializeField] private ClueTracker clueTracker;

    [Header("Comparison Selection")]
    [SerializeField] private TMP_Text firstSelectedDocumentText;
    [SerializeField] private TMP_Text secondSelectedDocumentText;
    [SerializeField] private TMP_Text comparisonFeedbackText;
    [SerializeField] private Button addCurrentDocumentButton;
    [SerializeField] private Button compareButton;
    [SerializeField] private Button clearSelectionButton;

    [Header("Clue Feedback")]
    [SerializeField] private GameObject clueFoundPanel;
    [SerializeField] private TMP_Text clueFoundTitleText;
    [SerializeField] private TMP_Text clueFoundDescriptionText;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clueFoundSfx;

    [Header("Evidence Comparison Rules")]
    [SerializeField] private EvidenceComparisonRule[] comparisonRules;

    private string firstSelectedDocumentId = string.Empty;
    private string secondSelectedDocumentId = string.Empty;

    public event Action<EvidenceComparisonRule, bool> OnEvidenceCompared;

    public string FirstSelectedDocumentId => firstSelectedDocumentId;
    public string SecondSelectedDocumentId => secondSelectedDocumentId;
    public bool HasTwoDocumentsSelected =>
        !string.IsNullOrEmpty(firstSelectedDocumentId) &&
        !string.IsNullOrEmpty(secondSelectedDocumentId);

    private void Awake()
    {
        BindButtons();

        if (clueFoundPanel != null)
            clueFoundPanel.SetActive(false);

        RefreshSelectionUI();
    }

    private void OnEnable()
    {
        if (clueTracker != null)
        {
            clueTracker.OnCluesReset -= HandleCluesReset;
            clueTracker.OnCluesReset += HandleCluesReset;
        }
    }

    private void OnDisable()
    {
        if (clueTracker != null)
            clueTracker.OnCluesReset -= HandleCluesReset;
    }

    private void HandleCluesReset()
    {
        CancelInvoke(nameof(HideClueFeedback));
        HideClueFeedback();
        ClearSelection(true);
    }

    private void OnValidate()
    {
        if (comparisonRules == null || comparisonRules.Length == 0)
            Debug.LogWarning("EvidenceController: Configure the four evidence comparison rules.", this);
    }

    /// <summary>
    /// Adds the currently open document to the two-document comparison selection.
    /// Connect this method to an "Add to Comparison" UI button.
    /// </summary>
    public void AddCurrentDocumentToComparison()
    {
        if (documentController == null)
        {
            SetFeedback("DocumentController belum dihubungkan.");
            Debug.LogError("EvidenceController: DocumentController reference is missing.", this);
            return;
        }

        string currentId = documentController.CurrentDocumentId;
        if (string.IsNullOrEmpty(currentId))
        {
            SetFeedback("Buka dokumen terlebih dahulu sebelum menambahkannya ke perbandingan.");
            return;
        }

        if (string.Equals(firstSelectedDocumentId, currentId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(secondSelectedDocumentId, currentId, StringComparison.OrdinalIgnoreCase))
        {
            SetFeedback("Dokumen ini sudah dipilih.");
            return;
        }

        if (string.IsNullOrEmpty(firstSelectedDocumentId))
        {
            firstSelectedDocumentId = currentId;
            SetFeedback("Dokumen pertama ditambahkan: " + currentId + ". Pilih dokumen pembanding.");
        }
        else if (string.IsNullOrEmpty(secondSelectedDocumentId))
        {
            secondSelectedDocumentId = currentId;
            SetFeedback("Dua dokumen siap dibandingkan.");
        }
        else
        {
            SetFeedback("Dua dokumen sudah dipilih. Bandingkan atau bersihkan pilihan terlebih dahulu.");
        }

        RefreshSelectionUI();
    }

    /// <summary>Compares the two selected documents against the configured answer rules.</summary>
    public void CompareSelectedDocuments()
    {
        if (!HasTwoDocumentsSelected)
        {
            SetFeedback("Pilih dua dokumen sebelum melakukan perbandingan.");
            return;
        }

        EvidenceComparisonRule matchedRule = FindMatchingRule(
            firstSelectedDocumentId,
            secondSelectedDocumentId
        );

        if (matchedRule == null)
        {
            SetFeedback(GetUnmatchedComparisonFeedback(firstSelectedDocumentId, secondSelectedDocumentId));
            Debug.Log(
                "EvidenceController: No clue rule matched '" + firstSelectedDocumentId +
                "' and '" + secondSelectedDocumentId + "'.",
                this
            );
            OnEvidenceCompared?.Invoke(null, false);
            ClearSelection(false);
            return;
        }

        if (clueTracker == null)
        {
            SetFeedback("ClueTracker belum dihubungkan. Clue tidak dicatat.");
            Debug.LogError("EvidenceController: ClueTracker reference is missing.", this);
            return;
        }

        bool newlyRegistered = clueTracker.TryRegisterClue(matchedRule.clueId);
        if (newlyRegistered)
        {
            string feedbackTitle = string.IsNullOrWhiteSpace(matchedRule.findingTitle)
                ? "CLUE FOUND!"
                : matchedRule.findingTitle.IndexOf("CLUE FOUND", StringComparison.OrdinalIgnoreCase) >= 0
                    ? matchedRule.findingTitle
                    : matchedRule.findingTitle + " — CLUE FOUND!";
            SetFeedback(feedbackTitle);
            ShowClueFeedback(matchedRule);
            Debug.Log(
                "EvidenceController: Valid clue found: " + matchedRule.clueId + ".",
                this
            );
        }
        else if (clueTracker.HasFoundClue(matchedRule.clueId))
        {
            SetFeedback("Petunjuk ini sudah ditemukan sebelumnya: " + matchedRule.clueId + ".");
        }
        else
        {
            SetFeedback("Perbandingan dikenali, tetapi clue tidak dapat dicatat pada section saat ini.");
        }

        OnEvidenceCompared?.Invoke(matchedRule, newlyRegistered);
        ClearSelection(false);
    }

    /// <summary>Clears both selected documents and the current comparison feedback.</summary>
    public void ClearComparisonSelection()
    {
        ClearSelection(true);
    }

    private void ClearSelection(bool clearFeedback)
    {
        firstSelectedDocumentId = string.Empty;
        secondSelectedDocumentId = string.Empty;
        RefreshSelectionUI();

        if (clearFeedback)
            SetFeedback(string.Empty);
    }

    private EvidenceComparisonRule FindMatchingRule(string firstId, string secondId)
    {
        if (comparisonRules == null)
            return null;

        foreach (EvidenceComparisonRule rule in comparisonRules)
        {
            if (rule == null)
                continue;

            bool sameOrder = IdEquals(rule.firstDocumentId, firstId) &&
                             IdEquals(rule.secondDocumentId, secondId);
            bool reverseOrder = IdEquals(rule.firstDocumentId, secondId) &&
                                IdEquals(rule.secondDocumentId, firstId);

            if (sameOrder || reverseOrder)
                return rule;
        }

        return null;
    }

    private void ShowClueFeedback(EvidenceComparisonRule rule)
    {
        if (clueFoundTitleText != null)
            clueFoundTitleText.text = rule.findingTitle ?? "CLUE FOUND";

        if (clueFoundDescriptionText != null)
            clueFoundDescriptionText.text = rule.findingDescription ?? string.Empty;

        if (clueFoundPanel != null)
        {
            clueFoundPanel.SetActive(true);
            CancelInvoke(nameof(HideClueFeedback));
            Invoke(nameof(HideClueFeedback), 3.0f);
        }

        if (audioSource != null && clueFoundSfx != null)
            audioSource.PlayOneShot(clueFoundSfx);
    }

    private void HideClueFeedback()
    {
        if (clueFoundPanel != null)
            clueFoundPanel.SetActive(false);
    }

    private void RefreshSelectionUI()
    {
        if (firstSelectedDocumentText != null)
        {
            firstSelectedDocumentText.text = string.IsNullOrEmpty(firstSelectedDocumentId)
                ? "Dokumen 1: —"
                : "Dokumen 1: " + firstSelectedDocumentId;
        }

        if (secondSelectedDocumentText != null)
        {
            secondSelectedDocumentText.text = string.IsNullOrEmpty(secondSelectedDocumentId)
                ? "Dokumen 2: —"
                : "Dokumen 2: " + secondSelectedDocumentId;
        }

        if (compareButton != null)
            compareButton.interactable = HasTwoDocumentsSelected;
    }

    private void SetFeedback(string message)
    {
        if (comparisonFeedbackText != null)
            comparisonFeedbackText.text = message ?? string.Empty;
    }

    private void BindButtons()
    {
        if (addCurrentDocumentButton != null)
        {
            addCurrentDocumentButton.onClick.RemoveListener(AddCurrentDocumentToComparison);
            addCurrentDocumentButton.onClick.AddListener(AddCurrentDocumentToComparison);
        }

        if (compareButton != null)
        {
            compareButton.onClick.RemoveListener(CompareSelectedDocuments);
            compareButton.onClick.AddListener(CompareSelectedDocuments);
        }

        if (clearSelectionButton != null)
        {
            clearSelectionButton.onClick.RemoveListener(ClearComparisonSelection);
            clearSelectionButton.onClick.AddListener(ClearComparisonSelection);
        }
    }

    private static string GetUnmatchedComparisonFeedback(string firstId, string secondId)
    {
        bool isReportPair =
            (IdEquals(firstId, InvestigationDocumentIds.ReportA) && IdEquals(secondId, InvestigationDocumentIds.ReportB)) ||
            (IdEquals(firstId, InvestigationDocumentIds.ReportB) && IdEquals(secondId, InvestigationDocumentIds.ReportA));

        if (isReportPair)
        {
            return "Laporan A dan Laporan B saling bertentangan. Bandingkan dengan dokumen arsip pendukung untuk membuktikan mana yang benar.";
        }

        bool isReportBWithSupporting =
            (IdEquals(firstId, InvestigationDocumentIds.ReportB) && IsSupportingDocument(secondId)) ||
            (IdEquals(secondId, InvestigationDocumentIds.ReportB) && IsSupportingDocument(firstId));

        if (isReportBWithSupporting)
        {
            return "Data pada Laporan B sesuai dengan dokumen pendukung ini. Bandingkan dokumen pendukung dengan Laporan A untuk mencatat ketidaksesuaian.";
        }

        return "Belum ditemukan ketidaksesuaian yang tercantum dalam petunjuk investigasi.";
    }

    private static bool IsSupportingDocument(string documentId)
    {
        return IdEquals(documentId, InvestigationDocumentIds.ReferenceLetter) ||
               IdEquals(documentId, InvestigationDocumentIds.ExpenseRecord) ||
               IdEquals(documentId, InvestigationDocumentIds.WorkerList) ||
               IdEquals(documentId, InvestigationDocumentIds.SealVerification);
    }

    private static bool IdEquals(string left, string right)
    {
        return string.Equals(
            NormalizeId(left),
            NormalizeId(right),
            StringComparison.OrdinalIgnoreCase
        );
    }

    private static string NormalizeId(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
    }

    private void Reset()
    {
        comparisonRules = new EvidenceComparisonRule[]
        {
            new EvidenceComparisonRule
            {
                firstDocumentId = InvestigationDocumentIds.ReportA,
                secondDocumentId = InvestigationDocumentIds.ReferenceLetter,
                clueId = InvestigationClueIds.Date,
                findingTitle = "CLUE FOUND: Ketidaksesuaian Tanggal Logistik!",
                findingDescription = "Laporan A mencatat 15 Agustus 1808, sedangkan Surat Referensi membuktikan pengiriman selesai pada 20 Agustus 1808."
            },
            new EvidenceComparisonRule
            {
                firstDocumentId = InvestigationDocumentIds.ReportA,
                secondDocumentId = InvestigationDocumentIds.ExpenseRecord,
                clueId = InvestigationClueIds.Expense,
                findingTitle = "CLUE FOUND: Ketidaksesuaian Pengeluaran!",
                findingDescription = "Laporan A mencatat 25.000 gulden, sedangkan bukti pengeluaran hanya memverifikasi 20.000 gulden."
            },
            new EvidenceComparisonRule
            {
                firstDocumentId = InvestigationDocumentIds.ReportA,
                secondDocumentId = InvestigationDocumentIds.WorkerList,
                clueId = InvestigationClueIds.Workers,
                findingTitle = "CLUE FOUND: Ketidaksesuaian Jumlah Pekerja!",
                findingDescription = "Laporan A mencatat 150 pekerja, sedangkan daftar administrasi memverifikasi 120 pekerja."
            },
            new EvidenceComparisonRule
            {
                firstDocumentId = InvestigationDocumentIds.ReportA,
                secondDocumentId = InvestigationDocumentIds.SealVerification,
                clueId = InvestigationClueIds.Seal,
                findingTitle = "CLUE FOUND: Ketidaksesuaian Segel Resmi!",
                findingDescription = "Registrasi Laporan A tidak ditemukan, sedangkan registrasi Laporan B sesuai dengan arsip resmi."
            }
        };
    }
}
