using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum ChoiceTone
{
    Neutral,
    Critical,
    Personal
}

[Serializable]
public class DialogueChoice
{
    public string choiceID;
    public string choiceText;
    public string nextDialogueID;
    public int trustChange;
    public ChoiceTone tone = ChoiceTone.Neutral;
}

[Serializable]
public class DialogueNode
{
    public string dialogueID;
    public string speaker;
    public string expressionKey = "default";

    [TextArea(2, 5)]
    public string dialogueText;

    public string nextDialogueID;
    public bool completeSectionOnFinish = false;
    public DialogueChoice[] choices;
}

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public TMP_Text speakerNameText;
    public TMP_Text dialogueText;
    public TMP_Text trustText;

    [Header("Trust Notification")]
    public TMP_Text trustNotificationText;
    public float notificationDuration = 1.5f;

    [Header("Branching Dialogue UI")]
    public Transform choicesContainer;
    public Button choiceButtonPrefab;

    [Header("System References")]
    public TrustManager trustManager;
    public ProgressionManager progressionManager;

    [Header("Dialogue Data")]
    public string startDialogueID = "morning_001";
    public DialogueNode[] dialogueNodes;

    public event Action<string, string> OnSpeakerExpressionChanged; // (speaker, expressionKey)
    public event Action<string> OnDialogueFinished;

    private readonly Dictionary<string, DialogueNode> dialogueLookup =
        new Dictionary<string, DialogueNode>();

    private readonly List<GameObject> activeButtons =
        new List<GameObject>();

    private bool waitingForChoice;
    private bool dialogueFinished;
    private bool skipNextFrameClick;
    private string currentDialogueID;
    private string nextDialogueID;
    private bool completeSectionAfterCurrentNode;

    private Coroutine notificationCoroutine;

    void Awake()
    {
        if (trustManager == null)
            trustManager = TrustManager.Instance;

        if (progressionManager == null)
            progressionManager = ProgressionManager.Instance;
    }

    void Start()
    {
        if (dialogueNodes == null || dialogueNodes.Length == 0)
        {
            CreateTestDialogue();
        }

        BuildLookup();

        if (trustNotificationText != null)
        {
            trustNotificationText.gameObject.SetActive(false);
        }

        UpdateTrustUI();
        ShowDialogue(startDialogueID);
    }

    void BuildLookup()
    {
        dialogueLookup.Clear();

        if (dialogueNodes == null)
            return;

        foreach (DialogueNode node in dialogueNodes)
        {
            if (node == null || string.IsNullOrEmpty(node.dialogueID))
                continue;

            if (!dialogueLookup.ContainsKey(node.dialogueID))
                dialogueLookup.Add(node.dialogueID, node);
            else
                Debug.LogWarning("Duplikat dialogueID terdeteksi: " + node.dialogueID);
        }
    }

    void Update()
    {
        if (skipNextFrameClick)
        {
            skipNextFrameClick = false;
            return;
        }

        if (waitingForChoice || dialogueFinished)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            NextDialogue();
        }
    }

    void UpdateTrustUI()
    {
        if (trustManager == null)
            trustManager = TrustManager.Instance;

        if (trustManager == null || trustText == null)
            return;

        trustText.text =
            "Trust Daendels: " +
            trustManager.GetTrust() +
            " / 100\n" +
            "Hubungan: " +
            trustManager.GetRelationshipStatus();
    }

    void ShowTrustNotification(int amount)
    {
        if (trustNotificationText == null || amount == 0)
            return;

        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationCoroutine = StartCoroutine(DisplayTrustNotification(amount));
    }

    IEnumerator DisplayTrustNotification(int amount)
    {
        trustNotificationText.gameObject.SetActive(true);

        if (amount > 0)
        {
            trustNotificationText.text = "Trust +" + amount;
            trustNotificationText.color = Color.green;
        }
        else
        {
            trustNotificationText.text = "Trust " + amount;
            trustNotificationText.color = Color.red;
        }

        yield return new WaitForSeconds(notificationDuration);

        trustNotificationText.gameObject.SetActive(false);
        notificationCoroutine = null;
    }

    public void ShowDialogue(string dialogueID)
    {
        ClearChoices();
        currentDialogueID = dialogueID;

        if (string.IsNullOrEmpty(dialogueID) || !dialogueLookup.TryGetValue(dialogueID, out DialogueNode node))
        {
            FinishDialogue();
            return;
        }

        dialogueFinished = false;

        if (speakerNameText != null)
            speakerNameText.text = node.speaker;

        if (dialogueText != null)
            dialogueText.text = node.dialogueText;

        nextDialogueID = node.nextDialogueID;
        completeSectionAfterCurrentNode = node.completeSectionOnFinish;

        OnSpeakerExpressionChanged?.Invoke(node.speaker, node.expressionKey);
        UpdateTrustUI();

        if (node.choices != null && node.choices.Length > 0)
        {
            ShowChoices(node.choices);
        }
    }

    void ShowChoices(DialogueChoice[] choices)
    {
        waitingForChoice = true;

        if (choicesContainer == null || choiceButtonPrefab == null)
        {
            Debug.LogError("ChoicesContainer atau ChoiceButtonPrefab belum dihubungkan!");
            return;
        }

        for (int i = 0; i < choices.Length; i++)
        {
            DialogueChoice choice = choices[i];
            if (choice == null)
                continue;

            Button newButton = Instantiate(choiceButtonPrefab, choicesContainer);
            newButton.gameObject.SetActive(true);

            TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>(true);
            if (buttonText != null)
                buttonText.text = choice.choiceText;

            string uniqueChoiceId = string.IsNullOrEmpty(choice.choiceID)
                ? $"{currentDialogueID}_choice_{i}"
                : choice.choiceID;

            string targetID = choice.nextDialogueID;
            int trustAmount = choice.trustChange;

            newButton.onClick.RemoveAllListeners();
            newButton.onClick.AddListener(() =>
            {
                if (trustManager == null)
                    trustManager = TrustManager.Instance;

                if (trustManager != null)
                {
                    int beforeTrust = trustManager.GetTrust();
                    trustManager.TryApplyTrustOnce(uniqueChoiceId, trustAmount);
                    int actualDelta = trustManager.GetTrust() - beforeTrust;

                    if (actualDelta != 0)
                    {
                        ShowTrustNotification(actualDelta);
                    }

                    UpdateTrustUI();
                }
                else
                {
                    Debug.LogWarning("TrustManager belum dihubungkan!");
                }

                waitingForChoice = false;
                skipNextFrameClick = true;
                ShowDialogue(targetID);
            });

            activeButtons.Add(newButton.gameObject);
        }
    }

    void ClearChoices()
    {
        foreach (GameObject button in activeButtons)
        {
            if (button != null)
            {
                Destroy(button);
            }
        }

        activeButtons.Clear();
        waitingForChoice = false;
    }

    public void NextDialogue()
    {
        if (waitingForChoice || dialogueFinished)
            return;

        if (!string.IsNullOrEmpty(nextDialogueID))
        {
            ShowDialogue(nextDialogueID);
        }
        else
        {
            if (completeSectionAfterCurrentNode)
            {
                if (progressionManager == null)
                    progressionManager = ProgressionManager.Instance;

                if (progressionManager != null)
                {
                    progressionManager.SetObjectiveCompleted(true);
                    progressionManager.CompleteCurrentSection();
                }
            }

            FinishDialogue();
        }
    }

    void FinishDialogue()
    {
        ClearChoices();
        dialogueFinished = true;

        if (speakerNameText != null)
            speakerNameText.text = "";

        if (dialogueText != null)
            dialogueText.text = "Dialog selesai.";

        UpdateTrustUI();
        OnDialogueFinished?.Invoke(currentDialogueID);

        if (trustManager != null)
        {
            Debug.Log("Total Trust Daendels: " + trustManager.GetTrust());
            Debug.Log("Hubungan Daendels: " + trustManager.GetRelationshipStatus());
        }
    }

    void CreateTestDialogue()
    {
        dialogueNodes = new DialogueNode[]
        {
            new DialogueNode
            {
                dialogueID = "morning_001",
                speaker = "Daendels",
                expressionKey = "stern",
                dialogueText = "Ada ketidaksesuaian dalam laporan ini.",
                nextDialogueID = "morning_002"
            },
            new DialogueNode
            {
                dialogueID = "morning_002",
                speaker = "Daendels",
                expressionKey = "critical",
                dialogueText = "Menurutmu, apakah laporan ini dapat dipercaya?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceID = "morning_002_a",
                        choiceText = "Periksa bukti terlebih dahulu.",
                        nextDialogueID = "morning_003a",
                        trustChange = 10,
                        tone = ChoiceTone.Neutral
                    },
                    new DialogueChoice
                    {
                        choiceID = "morning_002_b",
                        choiceText = "Saya mempercayai keputusan Anda.",
                        nextDialogueID = "morning_003b",
                        trustChange = 5,
                        tone = ChoiceTone.Neutral
                    },
                    new DialogueChoice
                    {
                        choiceID = "morning_002_c",
                        choiceText = "Saya akan membantu menyelidikinya.",
                        nextDialogueID = "morning_003c",
                        trustChange = 15,
                        tone = ChoiceTone.Critical
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "morning_003a",
                speaker = "Daendels",
                expressionKey = "pleased",
                dialogueText = "Baik. Ketelitian sangat penting dalam penyelidikan ini.",
                nextDialogueID = "morning_004"
            },
            new DialogueNode
            {
                dialogueID = "morning_003b",
                speaker = "Daendels",
                expressionKey = "default",
                dialogueText = "Aku menghargai kepercayaanmu, tetapi kita tetap membutuhkan bukti.",
                nextDialogueID = "morning_004"
            },
            new DialogueNode
            {
                dialogueID = "morning_003c",
                speaker = "Daendels",
                expressionKey = "pleased",
                dialogueText = "Kalau begitu, mari kita selesaikan bersama.",
                nextDialogueID = "morning_004"
            },
            new DialogueNode
            {
                dialogueID = "morning_004",
                speaker = "Player",
                expressionKey = "default",
                dialogueText = "Saya akan mulai memeriksa laporan tersebut.",
                completeSectionOnFinish = true
            }
        };
    }
}