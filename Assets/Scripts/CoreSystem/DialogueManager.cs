using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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

    [Header("Trust System")]
    public TrustManager trustManager;

    [Header("Dialogue Data")]
    public string startDialogueID = "morning_001";
    public DialogueNode[] dialogueNodes;

    private Dictionary<string, DialogueNode> dialogueLookup =
        new Dictionary<string, DialogueNode>();

    private List<GameObject> activeButtons =
        new List<GameObject>();

    private bool waitingForChoice;
    private bool dialogueFinished;
    private string nextDialogueID;

    private Coroutine notificationCoroutine;

    void Start()
    {
        if (dialogueNodes == null || dialogueNodes.Length == 0)
        {
            CreateTestDialogue();
        }

        dialogueLookup.Clear();

        foreach (DialogueNode node in dialogueNodes)
        {
            if (node == null || string.IsNullOrEmpty(node.dialogueID))
                continue;

            if (!dialogueLookup.ContainsKey(node.dialogueID))
                dialogueLookup.Add(node.dialogueID, node);
        }

        if (trustNotificationText != null)
        {
            trustNotificationText.gameObject.SetActive(false);
        }

        UpdateTrustUI();
        ShowDialogue(startDialogueID);
    }

    void Update()
    {
        if (waitingForChoice || dialogueFinished)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            NextDialogue();
        }
    }

    void UpdateTrustUI()
    {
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

        notificationCoroutine =
            StartCoroutine(DisplayTrustNotification(amount));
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

        if (!dialogueLookup.TryGetValue(
            dialogueID, out DialogueNode node))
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
            Debug.LogError(
                "ChoicesContainer atau ChoiceButtonPrefab belum dihubungkan!"
            );
            return;
        }

        foreach (DialogueChoice choice in choices)
        {
            if (choice == null)
                continue;

            Button newButton = Instantiate(
                choiceButtonPrefab,
                choicesContainer
            );

            newButton.gameObject.SetActive(true);

            TMP_Text buttonText =
                newButton.GetComponentInChildren<TMP_Text>(true);

            if (buttonText != null)
                buttonText.text = choice.choiceText;

            string targetID = choice.nextDialogueID;
            int trustAmount = choice.trustChange;

            newButton.onClick.RemoveAllListeners();

            newButton.onClick.AddListener(() =>
            {
                if (trustManager != null)
                {
                    if (trustAmount > 0)
                    {
                        trustManager.AddTrust(trustAmount);
                    }
                    else if (trustAmount < 0)
                    {
                        trustManager.RemoveTrust(-trustAmount);
                    }

                    if (trustAmount != 0)
                    {
                        ShowTrustNotification(trustAmount);
                    }

                    UpdateTrustUI();
                }
                else
                {
                    Debug.LogWarning(
                        "TrustManager belum dihubungkan!"
                    );
                }

                waitingForChoice = false;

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

        if (trustManager != null)
        {
            Debug.Log(
                "Total Trust Daendels: " +
                trustManager.GetTrust()
            );

            Debug.Log(
                "Hubungan Daendels: " +
                trustManager.GetRelationshipStatus()
            );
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
                        trustChange = 10
                    },

                    new DialogueChoice
                    {
                        choiceText = "Saya mempercayai keputusan Anda.",
                        nextDialogueID = "morning_003b",
                        trustChange = 5
                    },

                    new DialogueChoice
                    {
                        choiceText = "Saya akan membantu menyelidikinya.",
                        nextDialogueID = "morning_003c",
                        trustChange = 15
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
