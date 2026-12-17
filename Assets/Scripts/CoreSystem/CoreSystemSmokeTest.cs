using UnityEngine;

public class CoreSystemSmokeTest : MonoBehaviour
{
    [Header("Target Systems (Kosongkan untuk auto-ambil Instance)")]
    public TrustManager trustManager;
    public ProgressionManager progressionManager;
    public DialogueManager dialogueManager;

    [Header("Shortcut Uji di Play Mode")]
    public KeyCode testProfessionalEndingKey = KeyCode.F1;
    public KeyCode testCompanionEndingKey = KeyCode.F2;
    public KeyCode testBelovedEndingKey = KeyCode.F3;
    public KeyCode advanceSectionKey = KeyCode.F4;
    public KeyCode resetAllKey = KeyCode.F5;

    void Awake()
    {
        ResolveReferences();
    }

    void Start()
    {
        ResolveReferences();
        Debug.Log("[SmokeTest] Siap! F1=ProfessionalOne, F2=CompanionOne, F3=BelovedOne, F4=AdvanceSection, F5=ResetAll");
    }

    void Update()
    {
        if (Input.GetKeyDown(testProfessionalEndingKey))
        {
            RunProfessionalEndingScenario();
        }
        else if (Input.GetKeyDown(testCompanionEndingKey))
        {
            RunCompanionEndingScenario();
        }
        else if (Input.GetKeyDown(testBelovedEndingKey))
        {
            RunBelovedEndingScenario();
        }
        else if (Input.GetKeyDown(advanceSectionKey))
        {
            AdvanceOneSection();
        }
        else if (Input.GetKeyDown(resetAllKey))
        {
            ResetAllSystems();
        }
    }

    private void ResolveReferences()
    {
        if (trustManager == null)
            trustManager = TrustManager.Instance;

        if (progressionManager == null)
            progressionManager = ProgressionManager.Instance;

        if (dialogueManager == null)
            dialogueManager = FindObjectOfType<DialogueManager>();
    }

    public void AdvanceOneSection()
    {
        ResolveReferences();
        if (progressionManager == null) return;

        progressionManager.SetObjectiveCompleted(true);
        progressionManager.CompleteCurrentSection();
    }

    [ContextMenu("Test Scenario 1: ProfessionalOne Ending")]
    public void RunProfessionalEndingScenario()
    {
        ResolveReferences();
        if (trustManager == null || progressionManager == null) return;

        ResetAllSystems(10);
        progressionManager.RegisterClueFound("clue_01");
        progressionManager.SubmitFinalVerdict(false, "verdict_test_wrong");
        ForceJumpToNightAndEvaluate();
    }

    [ContextMenu("Test Scenario 2: CompanionOne Ending")]
    public void RunCompanionEndingScenario()
    {
        ResolveReferences();
        if (trustManager == null || progressionManager == null) return;

        int targetTrust = progressionManager.companionMinTrust;
        ResetAllSystems(targetTrust);
        progressionManager.RegisterClueFound("clue_01");
        progressionManager.SubmitFinalVerdict(false, "verdict_test_partial");
        ForceJumpToNightAndEvaluate();
    }

    [ContextMenu("Test Scenario 3: BelovedOne Ending")]
    public void RunBelovedEndingScenario()
    {
        ResolveReferences();
        if (trustManager == null || progressionManager == null) return;

        int targetTrust = progressionManager.belovedMinTrust;
        ResetAllSystems(targetTrust);
        progressionManager.RegisterClueFound("clue_01");
        progressionManager.SubmitFinalVerdict(true, "verdict_test_correct");
        ForceJumpToNightAndEvaluate();
    }

    [ContextMenu("Reset All Systems")]
    public void ResetAllSystems()
    {
        ResetAllSystems(0);
    }

    private void ResetAllSystems(int startingTrust)
    {
        ResolveReferences();

        if (trustManager != null)
            trustManager.ResetTrustData(startingTrust);

        if (progressionManager != null)
            progressionManager.ResetProgress();

        if (dialogueManager != null && !string.IsNullOrEmpty(dialogueManager.startDialogueID))
            dialogueManager.ShowDialogue(dialogueManager.startDialogueID);

        Debug.Log($"[SmokeTest] Sistem di-reset. Trust awal: {startingTrust}");
    }

    private void ForceJumpToNightAndEvaluate()
    {
        while (progressionManager.currentSection != StorySection.Night &&
               progressionManager.currentSection != StorySection.Completed)
        {
            progressionManager.SetObjectiveCompleted(true);
            progressionManager.CompleteCurrentSection();
        }

        if (progressionManager.currentSection == StorySection.Night)
        {
            progressionManager.SetObjectiveCompleted(true);
            progressionManager.CompleteCurrentSection();
        }
    }
}