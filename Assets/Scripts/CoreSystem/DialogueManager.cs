using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class DialogueChoice
{
    public string choiceText;
    public string nextDialogueID;
    public int trustChange;
}

[Serializable]
public class DialogueNode
{
    public string dialogueID;
    public string speaker;

    [TextArea(2, 5)]
    public string dialogueText;

    public string nextDialogueID;
    public DialogueChoice[] choices;
}

/// <summary>
/// Runs linear and branching dialogue for The Last Report.
/// The original Gina fields and public methods are retained so existing
/// Inspector references and scene setup remain compatible.
/// </summary>
public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public TMP_Text speakerNameText;
    public TMP_Text dialogueText;

    [Header("Branching Dialogue UI")]
    public Transform choicesContainer;
    public Button choiceButtonPrefab;

    [Header("Trust System")]
    public TrustManager trustManager;

    [Header("Dialogue Data")]
    public string startDialogueID = "morning_001";
    public DialogueNode[] dialogueNodes;

    [Header("Development Settings")]
    [Tooltip("Automatically begin startDialogueID in Start(). Disable when SectionDialogueController drives dialogue.")]
    [SerializeField] private bool autoStartOnStart = true;

    [Tooltip("Keep enabled only for Gina_CoreSystem_Test. Disable this on production gameplay scenes.")]
    [SerializeField] private bool useTestDialogueFallback = true;

    [Tooltip("Reveal dialogue text progressively. Choices appear after the line is fully revealed.")]
    [SerializeField] private bool useTypewriterEffect = true;

    [Min(0.001f)]
    [SerializeField] private float secondsPerCharacter = 0.025f;

    private readonly Dictionary<string, DialogueNode> dialogueLookup =
        new Dictionary<string, DialogueNode>();

    private readonly List<GameObject> activeButtons =
        new List<GameObject>();

    private bool waitingForChoice;
    private bool dialogueFinished;
    private bool isTyping;
    private string nextDialogueID;
    private string currentDialogueID;
    private DialogueChoice[] pendingChoices;
    private Coroutine typingCoroutine;

    /// <summary>Raised when a dialogue node is displayed. Argument: dialogue ID.</summary>
    public event Action<string> OnDialogueStarted;

    /// <summary>Raised after a valid choice is selected and its Trust change is applied.</summary>
    public event Action<DialogueChoice> OnChoiceSelected;

    /// <summary>Raised when a dialogue chain reaches a node without a next dialogue or choices. Argument: final dialogue ID.</summary>
    public event Action<string> OnDialogueFinished;

    public bool IsWaitingForChoice => waitingForChoice;
    public bool IsDialogueFinished => dialogueFinished;
    public bool IsTyping => isTyping;
    public string CurrentDialogueID => currentDialogueID;

    private void Start()
    {
        if (!autoStartOnStart)
            return;

        if ((dialogueNodes == null || dialogueNodes.Length == 0) && useTestDialogueFallback)
        {
            CreateTestDialogue();
        }

        if (!BuildDialogueLookup())
        {
            enabled = false;
            return;
        }

        if (speakerNameText == null || dialogueText == null)
        {
            Debug.LogError(
                "DialogueManager: SpeakerNameText atau DialogueText belum dihubungkan.",
                this
            );
            enabled = false;
            return;
        }

        if (!dialogueLookup.ContainsKey(startDialogueID))
        {
            Debug.LogError(
                "DialogueManager: Start Dialogue ID '" + startDialogueID + "' tidak ditemukan.",
                this
            );
            enabled = false;
            return;
        }

        ShowDialogue(startDialogueID);
    }

    /// <summary>
    /// Loads and starts a dialogue sequence at runtime (used by SectionDialogueController).
    /// </summary>
    public bool StartDialogueSequence(DialogueNode[] nodes, string entryDialogueId)
    {
        if (nodes == null || nodes.Length == 0)
        {
            Debug.LogError("DialogueManager: StartDialogueSequence received empty nodes.", this);
            return false;
        }

        if (speakerNameText == null || dialogueText == null)
        {
            Debug.LogError(
                "DialogueManager: SpeakerNameText atau DialogueText belum dihubungkan.",
                this
            );
            return false;
        }

        dialogueNodes = nodes;
        startDialogueID = entryDialogueId;

        if (!BuildDialogueLookup())
            return false;

        if (!dialogueLookup.ContainsKey(entryDialogueId))
        {
            Debug.LogError(
                "DialogueManager: Entry Dialogue ID '" + entryDialogueId + "' tidak ditemukan.",
                this
            );
            return false;
        }

        enabled = true;
        ShowDialogue(entryDialogueId);
        return true;
    }

    /// <summary>Cancels any active typing or choice buttons without raising OnDialogueFinished.</summary>
    public void StopDialogue()
    {
        ClearChoices();
        StopTyping();
        dialogueFinished = true;
        currentDialogueID = string.Empty;
        nextDialogueID = string.Empty;
    }

    private void Update()
    {
        if (PauseMenuController.IsGamePaused)
            return;

        if (!Input.GetMouseButtonDown(0) && !Input.GetKeyDown(KeyCode.Space) && !Input.GetKeyDown(KeyCode.Return))
            return;

        // Clicking a generated choice button must not also advance the dialogue.
        if (Input.GetMouseButtonDown(0) && IsPointerOverButton())
            return;

        if (waitingForChoice || dialogueFinished)
            return;

        if (isTyping)
        {
            CompleteCurrentLine();
            return;
        }

        NextDialogue();
    }

    /// <summary>
    /// Builds the ID lookup and reports invalid or duplicate dialogue IDs/links.
    /// </summary>
    private bool BuildDialogueLookup()
    {
        dialogueLookup.Clear();
        bool isValid = true;

        if (dialogueNodes == null || dialogueNodes.Length == 0)
        {
            Debug.LogError(
                "DialogueManager: Tidak ada Dialogue Nodes. Isi data dialog atau aktifkan fallback khusus testing.",
                this
            );
            return false;
        }

        foreach (DialogueNode node in dialogueNodes)
        {
            if (node == null)
            {
                Debug.LogError("DialogueManager: Terdapat Dialogue Node kosong (null).", this);
                isValid = false;
                continue;
            }

            if (string.IsNullOrWhiteSpace(node.dialogueID))
            {
                Debug.LogError("DialogueManager: Ditemukan Dialogue Node tanpa Dialogue ID.", this);
                isValid = false;
                continue;
            }

            if (dialogueLookup.ContainsKey(node.dialogueID))
            {
                Debug.LogError(
                    "DialogueManager: Dialogue ID duplikat '" + node.dialogueID + "'. Setiap ID harus unik.",
                    this
                );
                isValid = false;
                continue;
            }

            dialogueLookup.Add(node.dialogueID, node);
        }

        // Validate all links after every valid ID has been registered.
        foreach (KeyValuePair<string, DialogueNode> entry in dialogueLookup)
        {
            DialogueNode node = entry.Value;

            if (!string.IsNullOrWhiteSpace(node.nextDialogueID) &&
                !dialogueLookup.ContainsKey(node.nextDialogueID))
            {
                Debug.LogError(
                    "DialogueManager: Node '" + node.dialogueID +
                    "' mengarah ke nextDialogueID yang tidak ditemukan: '" + node.nextDialogueID + "'.",
                    this
                );
                isValid = false;
            }

            if (node.choices == null)
                continue;

            foreach (DialogueChoice choice in node.choices)
            {
                if (choice == null)
                {
                    Debug.LogWarning(
                        "DialogueManager: Node '" + node.dialogueID + "' memiliki pilihan kosong (null).",
                        this
                    );
                    continue;
                }

                if (string.IsNullOrWhiteSpace(choice.nextDialogueID) ||
                    !dialogueLookup.ContainsKey(choice.nextDialogueID))
                {
                    Debug.LogError(
                        "DialogueManager: Pilihan '" + choice.choiceText + "' pada node '" +
                        node.dialogueID + "' memiliki target yang tidak ditemukan: '" +
                        choice.nextDialogueID + "'.",
                        this
                    );
                    isValid = false;
                }
            }
        }

        return isValid;
    }

    /// <summary>
    /// Displays a dialogue node. This public method is retained for compatibility.
    /// </summary>
    public void ShowDialogue(string dialogueID)
    {
        ClearChoices();
        StopTyping();

        if (!dialogueLookup.TryGetValue(dialogueID, out DialogueNode node))
        {
            Debug.LogError(
                "DialogueManager: Tidak dapat menampilkan Dialogue ID '" + dialogueID + "'.",
                this
            );
            AbortDialogueDisplay();
            return;
        }

        currentDialogueID = node.dialogueID;
        nextDialogueID = node.nextDialogueID;
        pendingChoices = node.choices;
        dialogueFinished = false;
        waitingForChoice = false;

        speakerNameText.text = node.speaker ?? string.Empty;
        dialogueText.text = node.dialogueText ?? string.Empty;
        dialogueText.maxVisibleCharacters = int.MaxValue;

        OnDialogueStarted?.Invoke(node.dialogueID);

        if (useTypewriterEffect && !string.IsNullOrEmpty(dialogueText.text))
        {
            dialogueText.ForceMeshUpdate();
            typingCoroutine = StartCoroutine(TypeCurrentLine());
        }
        else
        {
            isTyping = false;
            PresentPendingChoices();
        }
    }

    private IEnumerator TypeCurrentLine()
    {
        isTyping = true;
        dialogueText.maxVisibleCharacters = 0;

        int characterCount = dialogueText.textInfo.characterCount;

        for (int visibleCount = 1; visibleCount <= characterCount; visibleCount++)
        {
            dialogueText.maxVisibleCharacters = visibleCount;
            yield return new WaitForSeconds(secondsPerCharacter);
        }

        dialogueText.maxVisibleCharacters = int.MaxValue;
        typingCoroutine = null;
        isTyping = false;
        PresentPendingChoices();
    }

    /// <summary>
    /// Completes the current typewriter line immediately when the player clicks.
    /// The next click advances to the following node.
    /// </summary>
    private void CompleteCurrentLine()
    {
        if (!isTyping)
            return;

        StopTyping();
        dialogueText.maxVisibleCharacters = int.MaxValue;
        PresentPendingChoices();
    }

    private void StopTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;
    }

    private void PresentPendingChoices()
    {
        DialogueChoice[] choices = pendingChoices;
        pendingChoices = null;

        if (choices == null || choices.Length == 0)
        {
            waitingForChoice = false;
            return;
        }

        ShowChoices(choices);
    }

    /// <summary>
    /// Instantiates the configured choice prefab for each valid choice.
    /// </summary>
    private void ShowChoices(DialogueChoice[] choices)
    {
        if (choicesContainer == null || choiceButtonPrefab == null)
        {
            Debug.LogError(
                "DialogueManager: ChoicesContainer atau ChoiceButtonPrefab belum dihubungkan.",
                this
            );
            waitingForChoice = false;
            return;
        }

        int createdChoiceCount = 0;

        foreach (DialogueChoice choice in choices)
        {
            if (choice == null || string.IsNullOrWhiteSpace(choice.choiceText))
                continue;

            if (string.IsNullOrWhiteSpace(choice.nextDialogueID) ||
                !dialogueLookup.ContainsKey(choice.nextDialogueID))
            {
                Debug.LogError(
                    "DialogueManager: Target pilihan '" + choice.choiceText + "' tidak valid.",
                    this
                );
                continue;
            }

            Button newButton = Instantiate(choiceButtonPrefab, choicesContainer);
            newButton.gameObject.SetActive(true);

            TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>(true);
            if (buttonText != null)
            {
                buttonText.text = choice.choiceText;
            }
            else
            {
                Debug.LogWarning(
                    "DialogueManager: ChoiceButtonPrefab tidak memiliki komponen TMP_Text.",
                    newButton
                );
            }

            DialogueChoice selectedChoice = choice;
            newButton.onClick.RemoveAllListeners();
            newButton.onClick.AddListener(() => SelectChoice(selectedChoice));

            activeButtons.Add(newButton.gameObject);
            createdChoiceCount++;
        }

        waitingForChoice = createdChoiceCount > 0;

        if (!waitingForChoice)
        {
            Debug.LogWarning(
                "DialogueManager: Tidak ada pilihan valid yang dapat ditampilkan pada node '" +
                currentDialogueID + "'.",
                this
            );
        }
    }

    private void SelectChoice(DialogueChoice choice)
    {
        // Guard against duplicate selection or a stale button callback.
        if (!waitingForChoice || choice == null)
            return;

        if (string.IsNullOrWhiteSpace(choice.nextDialogueID) ||
            !dialogueLookup.ContainsKey(choice.nextDialogueID))
        {
            Debug.LogError(
                "DialogueManager: Pilihan tidak dapat dijalankan karena target dialog tidak valid.",
                this
            );
            return;
        }

        waitingForChoice = false;
        ClearChoiceButtons();

        if (trustManager != null)
        {
            if (choice.trustChange != 0)
                trustManager.AddTrust(choice.trustChange);
        }
        else if (choice.trustChange != 0)
        {
            Debug.LogWarning(
                "DialogueManager: TrustManager belum dihubungkan; perubahan Trust tidak diterapkan.",
                this
            );
        }

        OnChoiceSelected?.Invoke(choice);
        ShowDialogue(choice.nextDialogueID);
    }

    /// <summary>
    /// Destroys generated choice buttons and resets the choice waiting state.
    /// </summary>
    private void ClearChoices()
    {
        ClearChoiceButtons();
        waitingForChoice = false;
        pendingChoices = null;
    }

    private void ClearChoiceButtons()
    {
        foreach (GameObject button in activeButtons)
        {
            if (button != null)
                Destroy(button);
        }

        activeButtons.Clear();
    }

    /// <summary>
    /// Advances the current dialogue. Retained as a public method for compatibility.
    /// If text is still typing, the first call reveals the full line.
    /// </summary>
    public void NextDialogue()
    {
        if (waitingForChoice || dialogueFinished)
            return;

        if (isTyping)
        {
            CompleteCurrentLine();
            return;
        }

        if (!string.IsNullOrWhiteSpace(nextDialogueID))
        {
            ShowDialogue(nextDialogueID);
        }
        else
        {
            FinishDialogue();
        }
    }

    private void FinishDialogue()
    {
        if (dialogueFinished)
            return;

        ClearChoices();
        StopTyping();
        dialogueFinished = true;

        speakerNameText.text = string.Empty;
        dialogueText.text = "Dialog selesai.";
        dialogueText.maxVisibleCharacters = int.MaxValue;

        if (trustManager != null)
        {
            Debug.Log("Total Trust Daendels: " + trustManager.GetTrust());
        }

        OnDialogueFinished?.Invoke(currentDialogueID);
    }

    private void AbortDialogueDisplay()
    {
        ClearChoices();
        StopTyping();
        dialogueFinished = true;

        if (speakerNameText != null)
            speakerNameText.text = string.Empty;

        if (dialogueText != null)
        {
            dialogueText.text = "Dialog tidak dapat ditampilkan. Periksa konfigurasi Dialogue Manager.";
            dialogueText.maxVisibleCharacters = int.MaxValue;
        }
    }

    /// <summary>
    /// Prevents a mouse click on a UI Button (especially a choice button)
    /// from also advancing the dialogue during the same frame.
    /// </summary>
    private bool IsPointerOverButton()
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> raycastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, raycastResults);

        foreach (RaycastResult result in raycastResults)
        {
            if (result.gameObject.GetComponentInParent<Button>() != null)
                return true;
        }

        return false;
    }

    private void OnDisable()
    {
        StopTyping();
    }

    /// <summary>
    /// Temporary data used only by Gina_CoreSystem_Test. Keep the original
    /// sample dialogue and Trust values so the existing test scene remains usable.
    /// </summary>
    private void CreateTestDialogue()
    {
        dialogueNodes = new DialogueNode[]
        {
            new DialogueNode
            {
                dialogueID = "morning_001",
                speaker = "Daendels",
                dialogueText = "Ada ketidaksesuaian dalam laporan ini.",
                nextDialogueID = "morning_002"
            },

            new DialogueNode
            {
                dialogueID = "morning_002",
                speaker = "Daendels",
                dialogueText = "Menurutmu, apakah laporan ini dapat dipercaya?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceText = "Periksa bukti terlebih dahulu.",
                        nextDialogueID = "morning_003a",
                        trustChange = 1
                    },

                    new DialogueChoice
                    {
                        choiceText = "Saya mempercayai keputusan Anda.",
                        nextDialogueID = "morning_003b",
                        trustChange = 0
                    },

                    new DialogueChoice
                    {
                        choiceText = "Saya akan membantu menyelidikinya.",
                        nextDialogueID = "morning_003c",
                        trustChange = 1
                    }
                }
            },

            new DialogueNode
            {
                dialogueID = "morning_003a",
                speaker = "Daendels",
                dialogueText = "Baik. Ketelitian sangat penting dalam penyelidikan ini.",
                nextDialogueID = "morning_004"
            },

            new DialogueNode
            {
                dialogueID = "morning_003b",
                speaker = "Daendels",
                dialogueText = "Aku menghargai kepercayaanmu, tetapi kita tetap membutuhkan bukti.",
                nextDialogueID = "morning_004"
            },

            new DialogueNode
            {
                dialogueID = "morning_003c",
                speaker = "Daendels",
                dialogueText = "Kalau begitu, mari kita selesaikan bersama.",
                nextDialogueID = "morning_004"
            },

            new DialogueNode
            {
                dialogueID = "morning_004",
                speaker = "Player",
                dialogueText = "Saya akan mulai memeriksa laporan tersebut."
            }
        };
    }
}
