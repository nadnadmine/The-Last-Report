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
            "\n" +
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
            // MORNING: The Discrepancy
            new DialogueNode
            {
                dialogueID = "morning_001",
                speaker = "Narasi",
                expressionKey = "default",
                dialogueText = "Pagi itu, pekerjaan di kantor pemerintahan Batavia berjalan seperti biasanya. Tumpukan laporan memenuhi meja kerja, menunggu untuk diperiksa dan disahkan.",
                nextDialogueID = "morning_002"
            },
            new DialogueNode
            {
                dialogueID = "morning_002",
                speaker = "Daendels",
                expressionKey = "default",
                dialogueText = "Selamat pagi. Kau datang tepat waktu.",
                nextDialogueID = "morning_003"
            },
            new DialogueNode
            {
                dialogueID = "morning_003",
                speaker = "Protagonis",
                expressionKey = "default",
                dialogueText = "Selamat pagi, Tuan. Apakah ada sesuatu yang perlu saya kerjakan?",
                nextDialogueID = "morning_004"
            },
            new DialogueNode
            {
                dialogueID = "morning_004",
                speaker = "Daendels",
                expressionKey = "critical",
                dialogueText = "Jumlah pengeluaran dan catatan pengiriman tidak sepenuhnya cocok. Tolong periksa dan bandingkan seluruh dokumen ini sebelum semuanya disahkan.",
                nextDialogueID = "morning_005"
            },
            new DialogueNode
            {
                dialogueID = "morning_005",
                speaker = "Daendels",
                expressionKey = "stern",
                dialogueText = "Jangan terburu-buru. Aku lebih membutuhkan ketelitian daripada jawaban yang cepat.",
                completeSectionOnFinish = true,
                nextDialogueID = "midday_001"
            },

            // MIDDAY: The Deep Investigation & Keputusan Dialog 1 (Interaksi Personal)
            new DialogueNode
            {
                dialogueID = "midday_001",
                speaker = "Daendels",
                expressionKey = "default",
                dialogueText = "Bagaimana perkembangan pemeriksaanmu? Periksa semuanya dan jangan sampai ada satu detail pun yang terlewat.",
                nextDialogueID = "midday_002"
            },
            new DialogueNode
            {
                dialogueID = "midday_002",
                speaker = "Daendels",
                expressionKey = "critical",
                dialogueText = "Kau sudah bekerja sejak pagi. Apakah kau masih sanggup melanjutkan pemeriksaan ini?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceID = "midday_choice_1_a",
                        choiceText = "Saya masih mampu melanjutkannya, Tuan. Pekerjaan ini harus diselesaikan dengan benar.",
                        nextDialogueID = "midday_reply_a",
                        trustChange = 1,
                        tone = ChoiceTone.Neutral
                    },
                    new DialogueChoice
                    {
                        choiceID = "midday_choice_1_b",
                        choiceText = "Saya tidak keberatan. Saya justru senang dapat membantu Tuan menyelesaikan persoalan ini.",
                        nextDialogueID = "midday_reply_b",
                        trustChange = 2,
                        tone = ChoiceTone.Personal
                    },
                    new DialogueChoice
                    {
                        choiceID = "midday_choice_1_c",
                        choiceText = "Tuan juga belum beristirahat. Sebaiknya kita tidak memaksakan diri sebelum pemeriksaan selesai.",
                        nextDialogueID = "midday_reply_c",
                        trustChange = 2,
                        tone = ChoiceTone.Personal
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "midday_reply_a",
                speaker = "Daendels",
                expressionKey = "default",
                dialogueText = "Selalu mengutamakan pekerjaan. Aku menghargai sikap itu.",
                completeSectionOnFinish = true,
                nextDialogueID = "afternoon_001"
            },
            new DialogueNode
            {
                dialogueID = "midday_reply_b",
                speaker = "Daendels",
                expressionKey = "pleased",
                dialogueText = "Aku tidak menyangka kau akan mengatakan itu. Kehadiranmu memang sangat membantu.",
                completeSectionOnFinish = true,
                nextDialogueID = "afternoon_001"
            },
            new DialogueNode
            {
                dialogueID = "midday_reply_c",
                speaker = "Daendels",
                expressionKey = "pleased",
                dialogueText = "Kau masih sempat memikirkan keadaanku di tengah pekerjaan sebanyak ini? Terima kasih. Aku akan mengingatnya.",
                completeSectionOnFinish = true,
                nextDialogueID = "afternoon_001"
            },

            // AFTERNOON: The Confrontation & Proof & Keputusan Dialog 2 (Keputusan Utama)
            new DialogueNode
            {
                dialogueID = "afternoon_001",
                speaker = "Daendels",
                expressionKey = "critical",
                dialogueText = "Aku sudah membaca sebagian temuanmu. Ada beberapa hal yang semakin mencurigakan. Jadi, apa kesimpulan sementaramu?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceID = "afternoon_choice_2_a",
                        choiceText = "Datanya saling bertentangan, Tuan. Kita membutuhkan bukti tambahan sebelum menetapkan pihak yang bertanggung jawab.",
                        nextDialogueID = "afternoon_reply_a",
                        trustChange = 1,
                        tone = ChoiceTone.Neutral
                    },
                    new DialogueChoice
                    {
                        choiceID = "afternoon_choice_2_b",
                        choiceText = "Laporan ini jelas telah dimanipulasi. Perbedaan jumlah pengeluaran dan daftar petugas tidak mungkin diabaikan.",
                        nextDialogueID = "afternoon_reply_b",
                        trustChange = 2,
                        tone = ChoiceTone.Critical
                    },
                    new DialogueChoice
                    {
                        choiceID = "afternoon_choice_2_c",
                        choiceText = "Tuan telah menanggung banyak tekanan. Izinkan saya menyelesaikan pemeriksaan ini agar Tuan dapat mengambil keputusan dengan tenang.",
                        nextDialogueID = "afternoon_reply_c",
                        trustChange = 2,
                        tone = ChoiceTone.Personal
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "afternoon_reply_a",
                speaker = "Daendels",
                expressionKey = "default",
                dialogueText = "Pendapat yang masuk akal. Kita tidak boleh menjatuhkan keputusan tanpa dasar yang kuat.",
                nextDialogueID = "afternoon_end"
            },
            new DialogueNode
            {
                dialogueID = "afternoon_reply_b",
                speaker = "Daendels",
                expressionKey = "stern",
                dialogueText = "Keberanianmu menyampaikan kesimpulan itu patut dihargai. Namun, aku ingin melihat bukti akhirnya.",
                nextDialogueID = "afternoon_end"
            },
            new DialogueNode
            {
                dialogueID = "afternoon_reply_c",
                speaker = "Daendels",
                expressionKey = "pleased",
                dialogueText = "Kau selalu menemukan cara untuk meringankan pekerjaanku. Baiklah. Aku akan menunggu hasil pemeriksaan terakhirmu.",
                nextDialogueID = "afternoon_end"
            },
            new DialogueNode
            {
                dialogueID = "afternoon_end",
                speaker = "Daendels",
                expressionKey = "default",
                dialogueText = "Kalau begitu, kita selesaikan malam ini.",
                completeSectionOnFinish = true,
                nextDialogueID = "night_001"
            },

            // NIGHT: The Final Verdict
            new DialogueNode
            {
                dialogueID = "night_001",
                speaker = "Daendels",
                expressionKey = "stern",
                dialogueText = "Sudah malam. Aku ingin kau menentukan laporan mana yang benar-benar dapat dipercaya sebelum pekerjaan ini berakhir.",
                completeSectionOnFinish = true
            }
        };
    }
}