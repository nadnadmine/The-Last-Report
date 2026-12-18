using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Plays the narrative dialogue and ending presentation after EndingResolver
/// has selected an ending. This controller does not calculate Trust, submit a
/// verdict, or change StoryProgressionController state.
///
/// The dialogue wording follows the supplied The Last Report narrative script.
/// It is intentionally separate from DialogueManager for the test-scene E6
/// integration, so the already-tested core dialogue implementation is not
/// modified. The main DialogueManager/DialogueCanvas can be hidden temporarily
/// while this ending-only presentation is playing.
/// </summary>
[DisallowMultipleComponent]
public class EndingPresentationController : MonoBehaviour
{
    [Serializable]
    private class DialogueLine
    {
        public string speaker;
        [TextArea(2, 5)] public string text;

        public DialogueLine(string speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }

    [Header("Required Reference")]
    [SerializeField] private EndingResolver endingResolver;

    [Header("Existing Gameplay Dialogue - Optional")]
    [Tooltip("Optional existing DialogueManager. It is temporarily disabled while the ending-only dialogue panel is active, to prevent two systems reading the same input.")]
    [SerializeField] private DialogueManager dialogueManager;
    [Tooltip("Optional existing DialogueCanvas. It is hidden while the ending-only dialogue panel is active and restored on new game reset.")]
    [SerializeField] private GameObject existingDialogueCanvas;

    [Header("Ending Dialogue UI")]
    [SerializeField] private GameObject endingDialoguePanel;
    [SerializeField] private TMP_Text endingSpeakerText;
    [SerializeField] private TMP_Text endingDialogueText;
    [SerializeField] private Button nextLineButton;
    [SerializeField] private TMP_Text nextLineButtonText;

    [Header("Ending Visuals - Optional")]
    [SerializeField] private Image endingBackgroundImage;
    [SerializeField] private Image endingResultBackgroundImage;
    [SerializeField] private Image daendelsEndingImage;
    [SerializeField] private Sprite reportEndingBackground;
    [SerializeField] private Sprite confidantEndingBackground;
    [SerializeField] private Sprite stayEndingBackground;
    [SerializeField] private Sprite daendelsFormalSprite;
    [SerializeField] private Sprite daendelsConfidantSprite;
    [SerializeField] private Sprite daendelsStaySprite;

    [Header("Ending Music - Optional")]
    [SerializeField] private AudioSource endingMusicSource;
    [SerializeField] private AudioClip reportEndingBgm;
    [SerializeField] private AudioClip confidantEndingBgm;
    [SerializeField] private AudioClip stayEndingBgm;

    [Header("Final Ending Screen")]
    [SerializeField] private GameObject endingResultPanel;
    [SerializeField] private GameObject finalVerdictPanel;
    [SerializeField] private TMP_Text outcomeTitleText;
    [SerializeField] private TMP_Text outcomeDescriptionText;
    [SerializeField] private TMP_Text resolvedEndingTitleText;
    [SerializeField] private TMP_Text resolvedEndingSubtitleText;
    [SerializeField] private TMP_Text verdictSummaryText;
    [SerializeField] private TMP_Text trustSummaryText;
    [Min(0)] [SerializeField] private int maximumDisplayTrust = 4;

    [Header("Scene Navigation - Optional")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private readonly List<DialogueLine> currentLines = new List<DialogueLine>();
    private int currentLineIndex;
    private bool presentationStarted;
    private bool previousDialogueManagerEnabled;
    private bool previousDialogueCanvasActive;
    private bool capturedOriginalDialogueState;

    private void Awake()
    {
        if (endingDialoguePanel != null)
            endingDialoguePanel.SetActive(false);

        if (endingResultPanel != null)
            endingResultPanel.SetActive(false);

        if (nextLineButton != null)
        {
            nextLineButton.onClick.RemoveListener(AdvanceDialogue);
            nextLineButton.onClick.AddListener(AdvanceDialogue);
        }
    }

    private void OnEnable()
    {
        if (endingResolver == null)
        {
            Debug.LogError("EndingPresentationController: EndingResolver reference belum dihubungkan.", this);
            return;
        }

        endingResolver.OnEndingResolved -= HandleEndingResolved;
        endingResolver.OnEndingResolutionReset -= HandleEndingResolutionReset;
        endingResolver.OnEndingResolved += HandleEndingResolved;
        endingResolver.OnEndingResolutionReset += HandleEndingResolutionReset;

        // If this component is enabled after the ending was already resolved,
        // show the corresponding presentation once.
        if (endingResolver.HasResolved)
            HandleEndingResolved(endingResolver.CurrentEnding);
    }

    private void OnDisable()
    {
        if (endingResolver != null)
        {
            endingResolver.OnEndingResolved -= HandleEndingResolved;
            endingResolver.OnEndingResolutionReset -= HandleEndingResolutionReset;
        }
    }

    private void OnDestroy()
    {
        if (nextLineButton != null)
            nextLineButton.onClick.RemoveListener(AdvanceDialogue);
    }

    private void OnValidate()
    {
        if (maximumDisplayTrust < 0)
            maximumDisplayTrust = 0;
    }

    private void HandleEndingResolved(GameEnding ending)
    {
        if (presentationStarted || endingResolver == null)
            return;

        presentationStarted = true;
        CaptureAndHideExistingDialogue();

        if (finalVerdictPanel != null)
            finalVerdictPanel.SetActive(false);

        if (endingResultPanel != null)
            endingResultPanel.SetActive(false);

        ApplyEndingVisuals(ending);
        PlayEndingMusic(ending);
        BuildDialogueSequence(ending, endingResolver.SubmittedVerdict);

        currentLineIndex = 0;
        if (endingDialoguePanel != null)
            endingDialoguePanel.SetActive(true);

        if (currentLines.Count > 0)
            DisplayCurrentLine();
        else
            ShowFinalEndingScreen(ending);

        Debug.Log(
            "EndingPresentationController: Starting " + ending +
            " dialogue for verdict " + endingResolver.SubmittedVerdict + ".",
            this
        );
    }

    private void CaptureAndHideExistingDialogue()
    {
        if (capturedOriginalDialogueState)
            return;

        if (dialogueManager != null)
        {
            previousDialogueManagerEnabled = dialogueManager.enabled;
            dialogueManager.enabled = false;
        }

        if (existingDialogueCanvas != null)
        {
            previousDialogueCanvasActive = existingDialogueCanvas.activeSelf;
            existingDialogueCanvas.SetActive(false);
        }

        capturedOriginalDialogueState = true;
    }

    private void RestoreExistingDialogue()
    {
        if (!capturedOriginalDialogueState)
            return;

        if (existingDialogueCanvas != null)
            existingDialogueCanvas.SetActive(previousDialogueCanvasActive);

        if (dialogueManager != null)
            dialogueManager.enabled = previousDialogueManagerEnabled;

        capturedOriginalDialogueState = false;
    }

    private void ApplyEndingVisuals(GameEnding ending)
    {
        Sprite background = null;
        Sprite daendels = null;

        switch (ending)
        {
            case GameEnding.TheReport:
                background = reportEndingBackground;
                daendels = daendelsFormalSprite;
                break;
            case GameEnding.TheConfidant:
                background = confidantEndingBackground;
                daendels = daendelsConfidantSprite;
                break;
            case GameEnding.Stay:
                background = stayEndingBackground;
                daendels = daendelsStaySprite;
                break;
        }

        if (endingBackgroundImage != null && background != null)
        {
            endingBackgroundImage.sprite = background;
            endingBackgroundImage.enabled = true;
        }

        if (endingResultBackgroundImage != null && background != null)
        {
            endingResultBackgroundImage.sprite = background;
            endingResultBackgroundImage.enabled = true;
        }

        if (daendelsEndingImage != null && daendels != null)
        {
            daendelsEndingImage.sprite = daendels;
            daendelsEndingImage.enabled = true;
        }
    }

    private void PlayEndingMusic(GameEnding ending)
    {
        if (endingMusicSource == null)
            return;

        AudioClip clip = null;
        switch (ending)
        {
            case GameEnding.TheReport:
                clip = reportEndingBgm;
                break;
            case GameEnding.TheConfidant:
                clip = confidantEndingBgm;
                break;
            case GameEnding.Stay:
                clip = stayEndingBgm;
                break;
        }

        if (clip == null)
            return;

        endingMusicSource.Stop();
        endingMusicSource.clip = clip;
        endingMusicSource.loop = true;
        endingMusicSource.Play();
    }

    private void BuildDialogueSequence(GameEnding ending, FinalVerdict verdict)
    {
        currentLines.Clear();

        // Section 15: dialogue immediately following the Final Verdict choice.
        if (verdict == FinalVerdict.ReportA)
        {
            AddLine("Daendels", "Laporan A? Apakah kau yakin dengan keputusanmu?");
            AddLine("Protagonis", "Saya telah mempertimbangkan seluruh informasi yang tersedia, Tuan.");
            AddLine("Daendels", "Namun, beberapa bukti yang kita temukan justru menunjukkan hal sebaliknya.");
            AddLine("Daendels", "Aku tidak dapat menerima keputusan ini tanpa dasar yang benar-benar kuat.");
            AddLine("System Notification", "VERDICT INCORRECT");
        }
        else if (verdict == FinalVerdict.ReportB)
        {
            AddLine("Daendels", "Laporan B...");
            AddLine("Daendels", "Jadi, seluruh ketidaksesuaian itu memang mengarah pada laporan yang satunya.");
            AddLine("Protagonis", "Benar, Tuan. Informasi dalam Laporan B sesuai dengan dokumen pendukung yang telah diperiksa.");
            AddLine("Daendels", "Kau telah melakukan pekerjaan dengan baik. Tanpa pemeriksaanmu, laporan yang salah mungkin saja telah disahkan.");
            AddLine("System Notification", "INVESTIGATION COMPLETED");
        }

        switch (ending)
        {
            case GameEnding.TheReport:
                BuildTheReportEnding();
                break;
            case GameEnding.TheConfidant:
                BuildTheConfidantEnding();
                break;
            case GameEnding.Stay:
                BuildStayEnding();
                break;
        }
    }

    private void BuildTheReportEnding()
    {
        AddLine("Narasi", "Kasus proyek jalan pos akhirnya diselesaikan. Laporan yang telah diperiksa diserahkan untuk proses administrasi lebih lanjut.");
        AddLine("Narasi", "Pekerjaan telah selesai, dan tidak ada lagi alasan untuk memperpanjang urusan tersebut.");
        AddLine("Daendels", "Kerjamu cukup memuaskan. Aku menghargai ketelitianmu selama pemeriksaan ini.");
        AddLine("Protagonis", "Terima kasih, Tuan. Saya hanya menjalankan tanggung jawab saya.");
        AddLine("Daendels", "Semoga kau dapat mempertahankan kinerja seperti ini.");
        AddLine("Protagonis", "Saya mengerti, Tuan.");
        AddLine("Narasi Penutup", "Hubungan mereka tetap berada dalam batas profesional. Tidak ada janji atau perasaan yang diungkapkan. Namun, nama protagonis akan selalu tercatat sebagai salah satu staf yang dapat diandalkan.");
    }

    private void BuildTheConfidantEnding()
    {
        AddLine("Narasi", "Malam itu, pekerjaan yang semula dipenuhi ketegangan akhirnya selesai. Daendels menatap kembali dokumen yang telah disusun dengan rapi.");
        AddLine("Daendels", "Aku harus mengakui sesuatu. Pemeriksaan ini tidak akan berjalan semudah ini tanpa bantuanmu.");
        AddLine("Protagonis", "Saya senang dapat membantu, Tuan.");
        AddLine("Daendels", "Selama ini aku terbiasa mengambil keputusan sendiri. Namun, bekerja bersamamu membuatku menyadari bahwa aku tidak harus selalu melakukannya.");
        AddLine("Protagonis", "Kalau begitu, saya akan tetap membantu selama Tuan membutuhkannya.");
        AddLine("Daendels", "Aku harap demikian. Bukan hanya untuk pekerjaan ini.");
        AddLine("Narasi Penutup", "Di antara tumpukan dokumen dan pekerjaan yang belum selesai, sebuah kepercayaan telah terbentuk. Mereka tidak lagi sekadar atasan dan asisten, melainkan dua orang yang dapat saling mengandalkan.");
    }

    private void BuildStayEnding()
    {
        AddLine("Narasi", "Malam semakin larut. Seluruh dokumen telah diperiksa, dan keputusan akhir akhirnya dapat dibuat.");
        AddLine("Narasi", "Namun, Daendels belum beranjak dari ruang kerjanya.");
        AddLine("Daendels", "Sepertinya pekerjaan kita sudah selesai.");
        AddLine("Protagonis", "Ya, Tuan. Setidaknya untuk malam ini.");
        AddLine("Daendels", "Selama ini aku selalu menganggap kehadiranmu sebagai bagian dari pekerjaanku. Namun, belakangan ini aku mulai menyadari bahwa ada sesuatu yang berbeda.");
        AddLine("Protagonis", "Apa maksud Tuan?");
        AddLine("Daendels", "Aku terbiasa mengandalkanmu. Tetapi sekarang, aku mendapati diriku ingin kau tetap berada di sini, bahkan ketika tidak ada lagi pekerjaan yang harus diselesaikan.");
        AddLine("Protagonis", "Kalau begitu, mungkin bukan hanya pekerjaan yang membuat saya ingin tetap berada di sisi Tuan.");
        AddLine("Daendels", "Kalau begitu, jangan pergi dulu.");
        AddLine("Daendels", "Untuk sekali ini, biarkan malam ini menjadi milik kita, bukan milik laporan dan pekerjaan.");
        AddLine("Narasi Penutup", "Di luar jendela, malam Batavia terus berjalan. Tidak ada lagi laporan yang harus diperiksa ataupun keputusan yang harus diambil.");
        AddLine("Narasi Penutup", "Untuk pertama kalinya, keduanya membiarkan hubungan mereka melampaui batas pekerjaan.");
    }

    private void AddLine(string speaker, string text)
    {
        currentLines.Add(new DialogueLine(speaker, text));
    }

    private void DisplayCurrentLine()
    {
        if (currentLineIndex < 0 || currentLineIndex >= currentLines.Count)
        {
            ShowFinalEndingScreen(endingResolver != null ? endingResolver.CurrentEnding : GameEnding.TheReport);
            return;
        }

        DialogueLine line = currentLines[currentLineIndex];

        if (endingSpeakerText != null)
            endingSpeakerText.text = line.speaker;

        if (endingDialogueText != null)
            endingDialogueText.text = line.text;

        if (nextLineButtonText != null)
            nextLineButtonText.text = currentLineIndex == currentLines.Count - 1 ? "LIHAT ENDING" : "LANJUT";

        if (nextLineButton != null)
            nextLineButton.interactable = true;
    }

    /// <summary>Called by the ending dialogue Continue button.</summary>
    public void AdvanceDialogue()
    {
        if (!presentationStarted || endingDialoguePanel == null || !endingDialoguePanel.activeSelf)
            return;

        currentLineIndex++;

        if (currentLineIndex < currentLines.Count)
        {
            DisplayCurrentLine();
        }
        else
        {
            ShowFinalEndingScreen(endingResolver != null ? endingResolver.CurrentEnding : GameEnding.TheReport);
        }
    }

    private void ShowFinalEndingScreen(GameEnding ending)
    {
        if (endingDialoguePanel != null)
            endingDialoguePanel.SetActive(false);

        if (endingResolver == null)
            return;

        FinalVerdict verdict = endingResolver.SubmittedVerdict;
        InvestigationOutcome outcome = endingResolver.CurrentOutcome;
        int trust = endingResolver.TrustAtResolution;

        if (outcomeTitleText != null)
        {
            outcomeTitleText.text = outcome == InvestigationOutcome.Success
                ? "INVESTIGATION COMPLETED"
                : outcome == InvestigationOutcome.Failed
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

        if (endingResultPanel != null)
            endingResultPanel.SetActive(true);

        if (nextLineButton != null)
            nextLineButton.interactable = false;

        Debug.Log(
            "EndingPresentationController: Finished ending dialogue. Final screen = " +
            EndingResolver.GetEndingTitle(ending) + ".",
            this
        );
    }

    private void HandleEndingResolutionReset()
    {
        presentationStarted = false;
        currentLineIndex = 0;
        currentLines.Clear();

        if (endingDialoguePanel != null)
            endingDialoguePanel.SetActive(false);

        if (endingResultPanel != null)
            endingResultPanel.SetActive(false);

        if (finalVerdictPanel != null)
            finalVerdictPanel.SetActive(false);

        if (endingSpeakerText != null)
            endingSpeakerText.text = string.Empty;

        if (endingDialogueText != null)
            endingDialogueText.text = string.Empty;

        if (nextLineButton != null)
            nextLineButton.interactable = false;

        if (endingMusicSource != null)
            endingMusicSource.Stop();

        RestoreExistingDialogue();

        Debug.Log("EndingPresentationController: Ending presentation reset for a new playthrough.", this);
    }

    /// <summary>Loads the Main Menu scene when invoked from the ending screen.</summary>
    public void ReturnToMainMenu()
    {
        if (endingMusicSource != null)
            endingMusicSource.Stop();

        if (string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            Debug.LogWarning("EndingPresentationController: Main Menu scene name is empty.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogError(
                "EndingPresentationController: Scene '" + mainMenuSceneName +
                "' is not in Build Settings.",
                this
            );
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
