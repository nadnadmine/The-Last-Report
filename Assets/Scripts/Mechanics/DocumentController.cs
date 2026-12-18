using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Stable document IDs used by the investigation UI and evidence rules.</summary>
public static class InvestigationDocumentIds
{
    public const string ReportA = "REPORT_A";
    public const string ReportB = "REPORT_B";
    public const string ReferenceLetter = "REFERENCE_LETTER";
    public const string ExpenseRecord = "EXPENSE_RECORD";
    public const string WorkerList = "WORKER_LIST";
    public const string SealVerification = "SEAL_VERIFICATION";
}

[Serializable]
public class InvestigationDocumentData
{
    [Tooltip("Stable ID. Do not change after connecting evidence rules.")]
    public string documentId;

    public string title;
    public string documentNumber;

    [TextArea(8, 24)]
    public string documentBody;

    public Sprite documentPreview;
}

/// <summary>
/// Opens and displays the six investigation documents. Opening a document
/// never awards a clue; clue registration is handled only by EvidenceController.
/// </summary>
[DisallowMultipleComponent]
public class DocumentController : MonoBehaviour
{
    [Header("Document Data")]
    [SerializeField] private InvestigationDocumentData[] documents;

    [Header("Section Progression - Optional")]
    [Tooltip("Optional reference used to unlock the three additional archive documents when Midday begins.")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private bool unlockSupportingDocumentsInMidday = true;

    [Header("Document Inventory")]
    [SerializeField] private Transform documentListContainer;
    [SerializeField] private Button documentButtonPrefab;
    [SerializeField] private bool buildDocumentListOnStart = true;

    [Header("Inspection UI")]
    [SerializeField] private GameObject inspectionPanel;
    [SerializeField] private TMP_Text documentTitleText;
    [SerializeField] private TMP_Text documentNumberText;
    [SerializeField] private TMP_Text documentBodyText;
    [SerializeField] private Image documentPreviewImage;
    [SerializeField] private Button closeButton;

    private readonly Dictionary<string, InvestigationDocumentData> documentLookup =
        new Dictionary<string, InvestigationDocumentData>(StringComparer.OrdinalIgnoreCase);

    private string currentDocumentId = string.Empty;

    public event Action<string> OnDocumentOpened;
    public event Action<string> OnDocumentClosed;

    public string CurrentDocumentId => currentDocumentId;
    public bool IsDocumentOpen => !string.IsNullOrEmpty(currentDocumentId);
    public int DocumentCount => documentLookup.Count;

    private void Awake()
    {
        BuildDocumentLookup();

        if (inspectionPanel != null)
            inspectionPanel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(CloseDocument);
            closeButton.onClick.AddListener(CloseDocument);
        }
    }

    private void OnEnable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnProgressReset -= HandleProgressReset;
            storyProgression.OnSectionChanged += HandleSectionChanged;
            storyProgression.OnProgressReset += HandleProgressReset;
        }
    }

    private void OnDisable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnProgressReset -= HandleProgressReset;
        }
    }

    private void Start()
    {
        if (buildDocumentListOnStart)
            BuildDocumentList();
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        if (unlockSupportingDocumentsInMidday &&
            (newSection == StorySection.Morning || newSection == StorySection.Midday))
        {
            BuildDocumentList();
        }
    }

    private void HandleProgressReset()
    {
        CloseDocument();

        if (unlockSupportingDocumentsInMidday)
            BuildDocumentList();
    }

    private void OnValidate()
    {
        if (documents == null || documents.Length == 0)
        {
            Debug.LogWarning("DocumentController: Add the six document entries in the Inspector.", this);
        }
    }

    /// <summary>
    /// Rebuilds the ID lookup from the serialized document entries.
    /// </summary>
    public void BuildDocumentLookup()
    {
        documentLookup.Clear();

        if (documents == null)
        {
            Debug.LogError("DocumentController: Documents array is not configured.", this);
            return;
        }

        foreach (InvestigationDocumentData document in documents)
        {
            if (document == null || string.IsNullOrWhiteSpace(document.documentId))
            {
                Debug.LogWarning("DocumentController: An empty document entry was ignored.", this);
                continue;
            }

            string id = NormalizeId(document.documentId);
            if (documentLookup.ContainsKey(id))
            {
                Debug.LogError("DocumentController: Duplicate document ID '" + id + "'.", this);
                continue;
            }

            documentLookup.Add(id, document);
        }

        ValidateRequiredDocuments();
    }

    /// <summary>
    /// Creates one inventory button per configured document. The container must
    /// be reserved for generated document buttons only.
    /// </summary>
    public void BuildDocumentList()
    {
        if (documentListContainer == null || documentButtonPrefab == null)
        {
            Debug.LogWarning(
                "DocumentController: Assign Document List Container and Document Button Prefab.",
                this
            );
            return;
        }

        for (int i = documentListContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(documentListContainer.GetChild(i).gameObject);
        }

        foreach (KeyValuePair<string, InvestigationDocumentData> entry in documentLookup)
        {
            InvestigationDocumentData document = entry.Value;
            if (!IsDocumentAvailableForCurrentSection(document.documentId))
                continue;

            Button button = Instantiate(documentButtonPrefab, documentListContainer);
            button.gameObject.SetActive(true);

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = string.IsNullOrWhiteSpace(document.title)
                    ? document.documentId
                    : document.title;
            }
            else
            {
                Debug.LogWarning("DocumentController: Document Button Prefab has no TMP_Text child.", button);
            }

            string capturedId = document.documentId;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OpenDocument(capturedId));
        }
    }

    /// <summary>Opens a document by its stable ID and displays its contents.</summary>
    public bool OpenDocument(string documentId)
    {
        string id = NormalizeId(documentId);
        if (!documentLookup.TryGetValue(id, out InvestigationDocumentData document))
        {
            Debug.LogWarning("DocumentController: Document ID not found: '" + id + "'.", this);
            return false;
        }

        currentDocumentId = id;

        if (documentTitleText != null)
            documentTitleText.text = document.title ?? string.Empty;

        if (documentNumberText != null)
            documentNumberText.text = document.documentNumber ?? string.Empty;

        if (documentBodyText != null)
            documentBodyText.text = document.documentBody ?? string.Empty;

        if (documentPreviewImage != null)
        {
            bool hasPreview = document.documentPreview != null;
            documentPreviewImage.sprite = document.documentPreview;
            documentPreviewImage.enabled = hasPreview;
        }

        if (inspectionPanel != null)
            inspectionPanel.SetActive(true);

        Debug.Log("DocumentController: Opened document '" + id + "'.", this);
        OnDocumentOpened?.Invoke(id);
        return true;
    }

    /// <summary>Closes the inspection panel without changing story progress.</summary>
    public void CloseDocument()
    {
        if (!IsDocumentOpen)
        {
            if (inspectionPanel != null)
                inspectionPanel.SetActive(false);
            return;
        }

        string closedId = currentDocumentId;
        currentDocumentId = string.Empty;

        if (inspectionPanel != null)
            inspectionPanel.SetActive(false);

        Debug.Log("DocumentController: Closed document '" + closedId + "'.", this);
        OnDocumentClosed?.Invoke(closedId);
    }

    public bool HasDocument(string documentId)
    {
        return documentLookup.ContainsKey(NormalizeId(documentId));
    }

    public InvestigationDocumentData GetDocument(string documentId)
    {
        documentLookup.TryGetValue(NormalizeId(documentId), out InvestigationDocumentData document);
        return document;
    }

    private bool IsDocumentAvailableForCurrentSection(string documentId)
    {
        if (!unlockSupportingDocumentsInMidday || storyProgression == null)
            return true;

        if (storyProgression.CurrentSection != StorySection.Morning)
            return true;

        string id = NormalizeId(documentId);
        return id == InvestigationDocumentIds.ReportA ||
               id == InvestigationDocumentIds.ReportB ||
               id == InvestigationDocumentIds.ReferenceLetter;
    }

    private void ValidateRequiredDocuments()
    {
        string[] requiredIds =
        {
            InvestigationDocumentIds.ReportA,
            InvestigationDocumentIds.ReportB,
            InvestigationDocumentIds.ReferenceLetter,
            InvestigationDocumentIds.ExpenseRecord,
            InvestigationDocumentIds.WorkerList,
            InvestigationDocumentIds.SealVerification
        };

        foreach (string requiredId in requiredIds)
        {
            if (!documentLookup.ContainsKey(requiredId))
            {
                Debug.LogWarning(
                    "DocumentController: Required document entry is missing: " + requiredId + ".",
                    this
                );
            }
        }
    }


    /// <summary>
    /// Supplies source-based starter text when this component is first added.
    /// Preview sprites are intentionally left empty until the archival document
    /// artwork is imported and assigned in the Inspector.
    /// </summary>
    private void Reset()
    {
        if (documents != null && documents.Length > 0)
            return;

        documents = new InvestigationDocumentData[]
        {
            new InvestigationDocumentData
            {
                documentId = InvestigationDocumentIds.ReportA,
                title = "Laporan Proyek A",
                documentNumber = "LP-A/1808 · 15 Agustus 1808",
                documentBody =
                    "Kepada: Gubernur Jenderal H.W. Daendels\n" +
                    "Dari: Residen Semarang\n\n" +
                    "Laporan kemajuan pembangunan jalan pos wilayah Semarang.\n\n" +
                    "Jumlah pekerja yang tercatat: 150 orang.\n" +
                    "Total dana yang dilaporkan digunakan: 25.000 gulden.\n" +
                    "Pengiriman material dinyatakan selesai: 15 Agustus 1808.\n\n" +
                    "Ditandatangani oleh Residen Semarang untuk pengesahan administrasi."
            },
            new InvestigationDocumentData
            {
                documentId = InvestigationDocumentIds.ReportB,
                title = "Laporan Proyek B",
                documentNumber = "LP-B/1808 · 20 Agustus 1808",
                documentBody =
                    "Kepada: Gubernur Jenderal H.W. Daendels\n" +
                    "Dari: Bagian Administrasi Proyek Semarang\n\n" +
                    "Jumlah pekerja yang tercatat dan telah diverifikasi: 120 orang.\n" +
                    "Total pengeluaran berdasarkan bukti pembayaran: 20.000 gulden.\n" +
                    "Pengiriman material diselesaikan: 20 Agustus 1808.\n" +
                    "Registrasi dokumen: REG-1808-024.\n\n" +
                    "Disusun oleh Bagian Administrasi Proyek Semarang untuk verifikasi arsip."
            },
            new InvestigationDocumentData
            {
                documentId = InvestigationDocumentIds.ReferenceLetter,
                title = "Surat Referensi Pengiriman Logistik",
                documentNumber = "SR-LOG/1808",
                documentBody =
                    "Kepada: Bagian Administrasi Proyek Semarang\n\n" +
                    "Pengiriman material pembangunan jalan pos telah diselesaikan pada tanggal 20 Agustus 1808.\n" +
                    "Pengiriman tercatat dalam arsip logistik dan diterima oleh petugas di wilayah Semarang.\n\n" +
                    "Dokumen ini menjadi referensi untuk memverifikasi tanggal penyelesaian pengiriman material."
            },
            new InvestigationDocumentData
            {
                documentId = InvestigationDocumentIds.ExpenseRecord,
                title = "Catatan Pengeluaran Proyek Jalan Pos",
                documentNumber = "CP-1808",
                documentBody =
                    "Pembelian material: 8.000 gulden\n" +
                    "Transportasi: 5.000 gulden\n" +
                    "Upah pekerja: 7.000 gulden\n" +
                    "TOTAL: 20.000 gulden\n\n" +
                    "Seluruh pengeluaran dicatat berdasarkan bukti pembayaran yang diterima.\n" +
                    "Tidak ditemukan bukti pembayaran tambahan untuk pengeluaran sebesar 5.000 gulden."
            },
            new InvestigationDocumentData
            {
                documentId = InvestigationDocumentIds.WorkerList,
                title = "Daftar Petugas Proyek Jalan Pos",
                documentNumber = "DP-1808",
                documentBody =
                    "Daftar nama petugas yang telah diverifikasi oleh bagian administrasi:\n\n" +
                    "1. Pieter van Dijk — Terdaftar\n" +
                    "2. Willem de Vries — Terdaftar\n" +
                    "3. Johan Hendrik — Terdaftar\n" +
                    "4. Arman Wijaya — Terdaftar\n" +
                    "5. Samuel Jansen — Terdaftar\n\n" +
                    "Jumlah keseluruhan pekerja yang terdaftar dalam arsip: 120 orang."
            },
            new InvestigationDocumentData
            {
                documentId = InvestigationDocumentIds.SealVerification,
                title = "Catatan Verifikasi Segel Administrasi",
                documentNumber = "VS-1808",
                documentBody =
                    "Berdasarkan pemeriksaan buku registrasi administrasi proyek:\n\n" +
                    "- Nomor registrasi REG-1808-024 tercatat sebagai dokumen resmi dan sesuai dengan Laporan B.\n" +
                    "- Nomor registrasi yang digunakan pada Laporan A tidak ditemukan dalam daftar penerbitan dokumen resmi.\n" +
                    "- Segel administrasi pada Laporan B sesuai dengan catatan verifikasi yang tersedia."
            }
        };
    }

    private static string NormalizeId(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToUpperInvariant();
    }
}
