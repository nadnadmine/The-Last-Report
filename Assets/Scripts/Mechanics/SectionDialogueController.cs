using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Orchestrates section-based visual novel dialogues (Morning, Midday, Afternoon, Night)
/// using the existing DialogueManager, giving the player four organic +0/+1 Trust choices
/// (total 0-4) and driving the Afternoon confrontation into Night and Final Verdict.
/// </summary>
[DisallowMultipleComponent]
public class SectionDialogueController : MonoBehaviour
{
    [Header("Core References")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private GameObject dialogueCanvas;

    [Header("Daendels Dialogue Portrait - Optional")]
    [SerializeField] private Image daendelsPortraitImage;
    [SerializeField] private Sprite daendelsDefaultSprite;
    [SerializeField] private Sprite daendelsAnalyticalSprite;
    [SerializeField] private Sprite daendelsSternSprite;
    [SerializeField] private Sprite daendelsPleasedSprite;
    [SerializeField] private Sprite daendelsHappySprite;

    [Header("Coordinated Gameplay Panels")]
    [SerializeField] private GameObject documentInvestigationPanel;
    [SerializeField] private GameObject documentInspectionPanel;
    [SerializeField] private DocumentController documentController;
    [SerializeField] private GameObject finalVerdictPanel;

    [Header("Audio - Optional")]
    [SerializeField] private GameplayAudioController gameplayAudioController;

    [Header("Timing")]
    [Tooltip("Delay after finding a section-completing clue so ClueFoundPanel remains readable before the next dialogue starts.")]
    [Min(0f)] [SerializeField] private float postClueTransitionDelay = 2.2f;

    private Coroutine pendingDialogueCoroutine;
    private StorySection activeDialogueSection = StorySection.Morning;
    private bool isPlayingSectionDialogue;
    private bool hasPendingImmediateSection;
    private StorySection pendingImmediateSection = StorySection.Morning;

    private void OnEnable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnProgressReset -= HandleProgressReset;
            storyProgression.OnSectionChanged += HandleSectionChanged;
            storyProgression.OnProgressReset += HandleProgressReset;
        }

        if (dialogueManager != null)
        {
            dialogueManager.OnDialogueStarted -= HandleDialogueNodeStarted;
            dialogueManager.OnChoiceSelected -= HandleDialogueChoiceSelected;
            dialogueManager.OnDialogueFinished -= HandleDialogueSequenceFinished;
            dialogueManager.OnDialogueStarted += HandleDialogueNodeStarted;
            dialogueManager.OnChoiceSelected += HandleDialogueChoiceSelected;
            dialogueManager.OnDialogueFinished += HandleDialogueSequenceFinished;
        }
    }

    private void OnDisable()
    {
        CancelPendingDialogue();

        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnProgressReset -= HandleProgressReset;
        }

        if (dialogueManager != null)
        {
            dialogueManager.OnDialogueStarted -= HandleDialogueNodeStarted;
            dialogueManager.OnChoiceSelected -= HandleDialogueChoiceSelected;
            dialogueManager.OnDialogueFinished -= HandleDialogueSequenceFinished;
        }
    }

    private void Start()
    {
        if (storyProgression == null || dialogueManager == null)
        {
            Debug.LogError(
                "SectionDialogueController: StoryProgressionController atau DialogueManager belum dihubungkan.",
                this
            );
            return;
        }

        if (storyProgression.CurrentSection == StorySection.Morning)
        {
            BeginSectionDialogue(StorySection.Morning);
        }
    }

    private void LateUpdate()
    {
        if (!hasPendingImmediateSection)
            return;

        hasPendingImmediateSection = false;
        StorySection targetSection = pendingImmediateSection;

        if (storyProgression != null && storyProgression.CurrentSection == targetSection)
        {
            BeginSectionDialogue(targetSection);
        }
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        if (newSection == StorySection.Completed)
        {
            hasPendingImmediateSection = false;
            CancelPendingDialogue();
            StopActiveDialogue();
            return;
        }

        if (newSection == StorySection.Morning)
        {
            // Handled cleanly in HandleProgressReset via LateUpdate so reset handlers complete first.
            return;
        }

        if (newSection == StorySection.Midday || newSection == StorySection.Afternoon)
        {
            ScheduleSectionDialogue(newSection, postClueTransitionDelay);
            return;
        }

        if (newSection == StorySection.Night)
        {
            // Defer to LateUpdate (same frame, before render) so FinalVerdictController finishes first with zero flicker.
            pendingImmediateSection = StorySection.Night;
            hasPendingImmediateSection = true;
        }
    }

    private void HandleProgressReset()
    {
        CancelPendingDialogue();
        StopActiveDialogue();
        pendingImmediateSection = StorySection.Morning;
        hasPendingImmediateSection = true;
    }

    private void ScheduleSectionDialogue(StorySection section, float delaySeconds)
    {
        CancelPendingDialogue();
        pendingDialogueCoroutine = StartCoroutine(DelayedStartSectionDialogue(section, delaySeconds));
    }

    private IEnumerator DelayedStartSectionDialogue(StorySection section, float delaySeconds)
    {
        if (delaySeconds > 0f)
            yield return new WaitForSeconds(delaySeconds);

        pendingDialogueCoroutine = null;

        if (storyProgression != null && storyProgression.CurrentSection == section)
        {
            BeginSectionDialogue(section);
        }
    }

    private void BeginSectionDialogue(StorySection section)
    {
        if (dialogueManager == null)
            return;

        CancelPendingDialogue();

        if (documentController != null)
            documentController.CloseDocument();

        if (documentInspectionPanel != null)
            documentInspectionPanel.SetActive(false);

        if (documentInvestigationPanel != null)
            documentInvestigationPanel.SetActive(false);

        if (finalVerdictPanel != null)
            finalVerdictPanel.SetActive(false);

        DialogueNode[] nodes = BuildNodesForSection(section, out string entryId);
        if (nodes == null || nodes.Length == 0)
            return;

        activeDialogueSection = section;
        isPlayingSectionDialogue = true;

        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(true);

        dialogueManager.enabled = true;
        dialogueManager.StartDialogueSequence(nodes, entryId);
    }

    private void HandleDialogueNodeStarted(string dialogueId)
    {
        if (!isPlayingSectionDialogue)
            return;

        ApplyPortraitForDialogueId(dialogueId);
    }

    private void HandleDialogueChoiceSelected(DialogueChoice choice)
    {
        if (!isPlayingSectionDialogue)
            return;

        if (gameplayAudioController != null)
            gameplayAudioController.PlayUiClick();
    }

    private void HandleDialogueSequenceFinished(string finalDialogueId)
    {
        if (!isPlayingSectionDialogue)
            return;

        isPlayingSectionDialogue = false;

        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(false);

        if (storyProgression == null)
            return;

        switch (activeDialogueSection)
        {
            case StorySection.Morning:
            case StorySection.Midday:
                if (documentInvestigationPanel != null)
                    documentInvestigationPanel.SetActive(true);
                break;

            case StorySection.Afternoon:
                if (storyProgression.CurrentSection == StorySection.Afternoon)
                    storyProgression.CompleteAfternoonConfrontation();
                break;

            case StorySection.Night:
                if (storyProgression.CurrentSection == StorySection.Night && finalVerdictPanel != null)
                    finalVerdictPanel.SetActive(true);
                break;
        }
    }

    private void StopActiveDialogue()
    {
        isPlayingSectionDialogue = false;

        if (dialogueManager != null)
            dialogueManager.StopDialogue();

        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(false);
    }

    private void CancelPendingDialogue()
    {
        if (pendingDialogueCoroutine != null)
        {
            StopCoroutine(pendingDialogueCoroutine);
            pendingDialogueCoroutine = null;
        }
    }

    private void ApplyPortraitForDialogueId(string dialogueId)
    {
        if (daendelsPortraitImage == null)
            return;

        Sprite chosen = daendelsDefaultSprite;

        if (!string.IsNullOrEmpty(dialogueId))
        {
            if (dialogueId.Contains("_trust"))
            {
                chosen = activeDialogueSection == StorySection.Night && daendelsHappySprite != null
                    ? daendelsHappySprite
                    : (daendelsPleasedSprite != null ? daendelsPleasedSprite : daendelsDefaultSprite);
            }
            else if (dialogueId.Contains("afternoon_001") || dialogueId.Contains("afternoon_002") || dialogueId.Contains("_formal"))
            {
                chosen = daendelsSternSprite != null ? daendelsSternSprite : daendelsDefaultSprite;
            }
            else if (dialogueId.Contains("morning_002") || dialogueId.Contains("midday_001") || dialogueId.Contains("midday_002"))
            {
                chosen = daendelsAnalyticalSprite != null ? daendelsAnalyticalSprite : daendelsDefaultSprite;
            }
            else if (dialogueId.Contains("night_001") || dialogueId.Contains("night_002"))
            {
                chosen = daendelsDefaultSprite;
            }
        }

        if (chosen != null)
        {
            daendelsPortraitImage.sprite = chosen;
            daendelsPortraitImage.enabled = true;
        }
    }

    private static DialogueNode[] BuildNodesForSection(StorySection section, out string entryId)
    {
        switch (section)
        {
            case StorySection.Morning:
                entryId = "morning_001";
                return BuildMorningNodes();

            case StorySection.Midday:
                entryId = "midday_001";
                return BuildMiddayNodes();

            case StorySection.Afternoon:
                entryId = "afternoon_001";
                return BuildAfternoonNodes();

            case StorySection.Night:
                entryId = "night_001";
                return BuildNightNodes();

            default:
                entryId = string.Empty;
                return null;
        }
    }

    private static DialogueNode[] BuildMorningNodes()
    {
        return new DialogueNode[]
        {
            new DialogueNode
            {
                dialogueID = "morning_001",
                speaker = "Daendels",
                dialogueText = "Pagi ini dua laporan proyek jalan pos Semarang tiba di mejaku — Laporan Proyek A dan Laporan Proyek B. Keduanya mencantumkan angka yang saling bertentangan.",
                nextDialogueID = "morning_002"
            },
            new DialogueNode
            {
                dialogueID = "morning_002",
                speaker = "Daendels",
                dialogueText = "Aku baru saja menerima Surat Referensi Pengiriman Logistik. Sebelum arsip lain tiba siang nanti, periksa dulu apakah ada kejanggalan pada tanggal penyelesaiannya. Bagaimana pendekatanmu?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceText = "Saya akan memeriksa bukti dengan teliti bersama Tuan sebelum menarik kesimpulan.",
                        nextDialogueID = "morning_trust",
                        trustChange = 1
                    },
                    new DialogueChoice
                    {
                        choiceText = "Saya akan mencatat angka sesuai prosedur kantor tanpa ikut campur lebih jauh.",
                        nextDialogueID = "morning_formal",
                        trustChange = 0
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "morning_trust",
                speaker = "Daendels",
                dialogueText = "Bagus. Ketelitian dan kesediaanmu memeriksa fakta bersamaku adalah alasan aku mempercayakan berkas ini padamu.",
                nextDialogueID = "morning_end"
            },
            new DialogueNode
            {
                dialogueID = "morning_formal",
                speaker = "Daendels",
                dialogueText = "Baiklah. Jalankan tugasmu sesuai prosedur, dan laporkan begitu kau menemukan kejanggalan pertamanya.",
                nextDialogueID = "morning_end"
            },
            new DialogueNode
            {
                dialogueID = "morning_end",
                speaker = "Protagonis",
                dialogueText = "Saya akan membandingkan Laporan Proyek A dengan Surat Referensi Pengiriman Logistik sekarang."
            }
        };
    }

    private static DialogueNode[] BuildMiddayNodes()
    {
        return new DialogueNode[]
        {
            new DialogueNode
            {
                dialogueID = "midday_001",
                speaker = "Daendels",
                dialogueText = "Jadi tanggal pengiriman pada Laporan A memang tidak cocok dengan arsip logistik — 15 Agustus berbanding 20 Agustus 1808.",
                nextDialogueID = "midday_002"
            },
            new DialogueNode
            {
                dialogueID = "midday_002",
                speaker = "Daendels",
                dialogueText = "Siang ini tiga berkas arsip pendukung lainnya baru saja tiba: Catatan Pengeluaran, Daftar Petugas, dan Verifikasi Segel. Pemeriksaan ini mulai menyentuh pejabat tinggi Semarang.",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceText = "Tuan tidak perlu menanggung tekanan pemeriksaan ini sendirian; kita verifikasi semuanya satu per satu.",
                        nextDialogueID = "midday_trust",
                        trustChange = 1
                    },
                    new DialogueChoice
                    {
                        choiceText = "Serahkan saja ketiga berkas arsip itu agar saya bisa segera menyelesaikan daftar pemeriksaan.",
                        nextDialogueID = "midday_formal",
                        trustChange = 0
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "midday_trust",
                speaker = "Daendels",
                dialogueText = "...Jarang ada staf yang berbicara setenang itu di hadapan tekanan politik. Terima kasih. Periksa ketiga dokumen pendukung itu dengan cermat.",
                nextDialogueID = "midday_end"
            },
            new DialogueNode
            {
                dialogueID = "midday_formal",
                speaker = "Daendels",
                dialogueText = "Efisien. Semua enam dokumen kini ada di mejamu. Temukan seluruh ketidaksesuaian yang tersisa sebelum sore.",
                nextDialogueID = "midday_end"
            },
            new DialogueNode
            {
                dialogueID = "midday_end",
                speaker = "Protagonis",
                dialogueText = "Seluruh berkas pendukung telah terbuka. Saya harus memeriksa pengeluaran, jumlah pekerja, dan segel resmi."
            }
        };
    }

    private static DialogueNode[] BuildAfternoonNodes()
    {
        return new DialogueNode[]
        {
            new DialogueNode
            {
                dialogueID = "afternoon_001",
                speaker = "Daendels",
                dialogueText = "Keempat bukti telah terkumpul: tanggal logistik, selisih 5.000 gulden pengeluaran, 30 pekerja yang tidak terdaftar, dan nomor registrasi segel yang tidak ditemukan dalam buku arsip.",
                nextDialogueID = "afternoon_002"
            },
            new DialogueNode
            {
                dialogueID = "afternoon_002",
                speaker = "Daendels",
                dialogueText = "Jika kita menolak laporan yang diajukan Residen Semarang, konfrontasi dengan kalangan pejabat kolonial tidak akan terhindarkan. Menurutmu, apakah keputusan ini sepadan?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceText = "Kebenaran bukti jauh lebih penting daripada tekanan politik. Saya tetap berada di pihak Tuan.",
                        nextDialogueID = "afternoon_trust",
                        trustChange = 1
                    },
                    new DialogueChoice
                    {
                        choiceText = "Saya hanya menyampaikan hasil pemeriksaan; konsekuensi politik sepenuhnya menjadi tanggung jawab Tuan.",
                        nextDialogueID = "afternoon_formal",
                        trustChange = 0
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "afternoon_trust",
                speaker = "Daendels",
                dialogueText = "Kau tidak goyah sedikit pun. Mengetahui kau berdiri bersamaku membuat langkah malam ini jauh lebih jelas.",
                nextDialogueID = "afternoon_end"
            },
            new DialogueNode
            {
                dialogueID = "afternoon_formal",
                speaker = "Daendels",
                dialogueText = "Kau memang selalu tahu di mana batas tugasmu. Baiklah, aku akan menanggung keputusan akhirnya sendiri.",
                nextDialogueID = "afternoon_end"
            },
            new DialogueNode
            {
                dialogueID = "afternoon_end",
                speaker = "Narasi",
                dialogueText = "Matahari sore perlahan turun di atas Batavia. Saat malam tiba, hanya tersisa satu keputusan: laporan mana yang akan diserahkan kepada Gubernur Jenderal Daendels."
            }
        };
    }

    private static DialogueNode[] BuildNightNodes()
    {
        return new DialogueNode[]
        {
            new DialogueNode
            {
                dialogueID = "night_001",
                speaker = "Narasi",
                dialogueText = "Malam telah larut di ruang kerja Daendels. Cahaya lilin menerangi dua laporan terakhir yang tergeletak di atas meja kayu.",
                nextDialogueID = "night_002"
            },
            new DialogueNode
            {
                dialogueID = "night_002",
                speaker = "Daendels",
                dialogueText = "Sebelum kau menyerahkan laporan final untuk disahkan malam ini... aku ingin tahu satu hal. Bagi dirimu sendiri, arti hari panjang ini apa?",
                choices = new DialogueChoice[]
                {
                    new DialogueChoice
                    {
                        choiceText = "Apa pun keputusannya malam ini, saya bersyukur dapat bekerja sedekat ini dan dipercaya oleh Tuan.",
                        nextDialogueID = "night_trust",
                        trustChange = 1
                    },
                    new DialogueChoice
                    {
                        choiceText = "Hari ini adalah pekerjaan berat yang harus segera diselesaikan agar laporan bisa diarsipkan.",
                        nextDialogueID = "night_formal",
                        trustChange = 0
                    }
                }
            },
            new DialogueNode
            {
                dialogueID = "night_trust",
                speaker = "Daendels",
                dialogueText = "...Aku pun merasakan hal yang sama. Sekarang, serahkan laporan yang menurutmu benar-benar layak disahkan.",
                nextDialogueID = "night_end"
            },
            new DialogueNode
            {
                dialogueID = "night_formal",
                speaker = "Daendels",
                dialogueText = "Cukup jelas. Kalau begitu, serahkan laporan pilihanmu sekarang agar kita bisa menutup kasus ini.",
                nextDialogueID = "night_end"
            },
            new DialogueNode
            {
                dialogueID = "night_end",
                speaker = "Narasi",
                dialogueText = "Seret kartu Laporan Proyek A atau Laporan Proyek B ke arah Daendels untuk menentukan keputusan akhir."
            }
        };
    }
}
