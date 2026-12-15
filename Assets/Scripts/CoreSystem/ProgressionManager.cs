using System;
using System.Collections.Generic;
using UnityEngine;

public enum StorySection
{
    Morning,
    Midday,
    Afternoon,
    Night,
    Completed
}

public enum EndingType
{
    None,
    ProfessionalOne, // The Report
    CompanionOne,    // The Confidant
    BelovedOne       // Stay
}

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    [Header("System References")]
    public TrustManager trustManager;

    [Header("Story Progress")]
    public StorySection currentSection = StorySection.Morning;
    public bool isCurrentObjectiveCompleted = false;

    [Header("Investigation & Final Verdict State")]
    public int requiredCluesToProceed = 1;
    public bool isInvestigationSuccess = false;
    public bool hasSubmittedFinalVerdict = false;
    public bool isFinalVerdictCorrect = false;
    // Naskah mengunci ending terbaik ke arah The Report bila verdict salah tanpa menghentikan cerita
    public int wrongVerdictTrustPenalty = 0;

    [Header("Ending Thresholds (Skala naskah: maks. 4 poin dari 2 pilihan dialog)")]
    public int companionMinTrust = 2;
    public int belovedMinTrust = 4;

    private readonly HashSet<string> foundClueIds = new HashSet<string>();

    public int CluesFoundCount => foundClueIds.Count;
    public EndingType CurrentEnding { get; private set; } = EndingType.None;

    public event Action<StorySection> OnSectionChanged;
    public event Action<int, int> OnClueCountChanged; // (foundCount, requiredCount)
    public event Action<bool> OnFinalVerdictEvaluated; // (isCorrect)
    public event Action<EndingType> OnEndingTriggered;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (trustManager == null)
            trustManager = TrustManager.Instance;
    }

    public StorySection GetCurrentSection()
    {
        return currentSection;
    }

    public void SetObjectiveCompleted(bool completed = true)
    {
        isCurrentObjectiveCompleted = completed;
    }

    // Dipanggil oleh sistem investigasi (Rakha) setiap kali petunjuk valid ditemukan
    public bool RegisterClueFound(string clueId)
    {
        if (string.IsNullOrEmpty(clueId))
        {
            Debug.LogWarning("RegisterClueFound dipanggil dengan clueId kosong.");
            return false;
        }

        if (foundClueIds.Contains(clueId))
        {
            return false;
        }

        foundClueIds.Add(clueId);
        OnClueCountChanged?.Invoke(foundClueIds.Count, requiredCluesToProceed);

        if (foundClueIds.Count >= requiredCluesToProceed)
        {
            isInvestigationSuccess = true;
            isCurrentObjectiveCompleted = true;
        }

        Debug.Log($"Clue tercatat: {clueId} ({foundClueIds.Count}/{requiredCluesToProceed})");
        return true;
    }

    // Dipanggil oleh sistem Final Verdict (Rakha) saat pemain menyerahkan laporan
    public void SubmitFinalVerdict(bool isCorrectReport, string verdictActionId = "final_verdict")
    {
        hasSubmittedFinalVerdict = true;
        isFinalVerdictCorrect = isCorrectReport;

        if (!isCorrectReport)
        {
            if (trustManager == null)
                trustManager = TrustManager.Instance;

            if (trustManager != null && wrongVerdictTrustPenalty > 0)
            {
                trustManager.TryApplyTrustOnce(verdictActionId, -wrongVerdictTrustPenalty);
            }
        }

        isCurrentObjectiveCompleted = true;
        OnFinalVerdictEvaluated?.Invoke(isFinalVerdictCorrect);

        Debug.Log($"Final Verdict diserahkan -> Benar: {isFinalVerdictCorrect}");
    }

    public bool CompleteCurrentSection(bool forceAdvance = false)
    {
        if (currentSection == StorySection.Completed)
        {
            Debug.Log("Semua bagian cerita sudah selesai.");
            return false;
        }

        if (!forceAdvance && !isCurrentObjectiveCompleted)
        {
            Debug.LogWarning($"Objektif pada section {currentSection} belum terpenuhi.");
            return false;
        }

        switch (currentSection)
        {
            case StorySection.Morning:
                currentSection = StorySection.Midday;
                break;

            case StorySection.Midday:
                currentSection = StorySection.Afternoon;
                break;

            case StorySection.Afternoon:
                currentSection = StorySection.Night;
                break;

            case StorySection.Night:
                currentSection = StorySection.Completed;
                EvaluateAndTriggerEnding();
                break;
        }

        isCurrentObjectiveCompleted = false;
        Debug.Log("Bagian cerita sekarang: " + currentSection);
        OnSectionChanged?.Invoke(currentSection);
        return true;
    }

    public EndingType EvaluateAndTriggerEnding()
    {
        if (trustManager == null)
            trustManager = TrustManager.Instance;

        int trust = trustManager != null ? trustManager.GetTrust() : 0;
        bool fullCaseSuccess = isInvestigationSuccess && isFinalVerdictCorrect;

        if (fullCaseSuccess && trust >= belovedMinTrust)
        {
            CurrentEnding = EndingType.BelovedOne;
        }
        else if (isInvestigationSuccess && trust >= companionMinTrust)
        {
            CurrentEnding = EndingType.CompanionOne;
        }
        else
        {
            CurrentEnding = EndingType.ProfessionalOne;
        }

        Debug.Log($"Ending terpilih: {CurrentEnding} | Trust: {trust} | InvestigationSuccess: {isInvestigationSuccess} | VerdictCorrect: {isFinalVerdictCorrect}");
        OnEndingTriggered?.Invoke(CurrentEnding);
        return CurrentEnding;
    }

    public void ResetProgress()
    {
        foundClueIds.Clear();
        currentSection = StorySection.Morning;
        isCurrentObjectiveCompleted = false;
        isInvestigationSuccess = false;
        hasSubmittedFinalVerdict = false;
        isFinalVerdictCorrect = false;
        CurrentEnding = EndingType.None;

        OnClueCountChanged?.Invoke(0, requiredCluesToProceed);
        OnSectionChanged?.Invoke(currentSection);
    }
}