using TMPro;
using UnityEngine;

/// <summary>
/// Displays the active story section, current objective, clue count (0-4),
/// Daendels' Trust (0-4), and a brief toast whenever Trust increases.
/// </summary>
[DisallowMultipleComponent]
public class GameplayHudController : MonoBehaviour
{
    [Header("Core References")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private TrustManager trustManager;

    [Header("HUD Elements")]
    [SerializeField] private GameObject hudRoot;
    [SerializeField] private TMP_Text sectionTitleText;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text clueProgressText;
    [SerializeField] private TMP_Text trustProgressText;

    [Header("Trust Toast - Optional")]
    [SerializeField] private GameObject trustToastPanel;
    [SerializeField] private TMP_Text trustToastText;
    [Min(0.5f)] [SerializeField] private float trustToastDuration = 2.2f;

    private void OnEnable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnClueFound -= HandleClueFound;
            storyProgression.OnProgressReset -= HandleProgressReset;
            storyProgression.OnSectionChanged += HandleSectionChanged;
            storyProgression.OnClueFound += HandleClueFound;
            storyProgression.OnProgressReset += HandleProgressReset;
        }

        if (trustManager != null)
        {
            trustManager.OnTrustChanged -= HandleTrustChanged;
            trustManager.OnTrustChanged += HandleTrustChanged;
        }
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(HideTrustToast));

        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnClueFound -= HandleClueFound;
            storyProgression.OnProgressReset -= HandleProgressReset;
        }

        if (trustManager != null)
        {
            trustManager.OnTrustChanged -= HandleTrustChanged;
        }
    }

    private void Start()
    {
        if (trustToastPanel != null)
            trustToastPanel.SetActive(false);

        RefreshAll();
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        RefreshAll();
    }

    private void HandleClueFound(string clueId)
    {
        RefreshAll();
    }

    private void HandleProgressReset()
    {
        CancelInvoke(nameof(HideTrustToast));
        HideTrustToast();
        RefreshAll();
    }

    private void HandleTrustChanged(int previousValue, int newValue)
    {
        RefreshTrust();

        if (newValue > previousValue)
        {
            ShowTrustToast("Trust Daendels +" + (newValue - previousValue));
        }
    }

    private void RefreshAll()
    {
        if (storyProgression == null)
            return;

        StorySection section = storyProgression.CurrentSection;

        if (hudRoot != null)
            hudRoot.SetActive(section != StorySection.Completed);

        if (sectionTitleText != null)
            sectionTitleText.text = GetSectionLabel(section);

        if (objectiveText != null)
            objectiveText.text = GetObjectiveLabel(section);

        if (clueProgressText != null)
        {
            clueProgressText.text =
                "Petunjuk: " + storyProgression.FoundClueCount + " / " + storyProgression.RequiredClueCount;
        }

        RefreshTrust();
    }

    private void RefreshTrust()
    {
        if (trustProgressText == null || trustManager == null)
            return;

        trustProgressText.text = "Trust: " + trustManager.GetTrust() + " / " + trustManager.maxTrust;
    }

    private void ShowTrustToast(string message)
    {
        if (trustToastPanel == null)
            return;

        if (trustToastText != null)
            trustToastText.text = message;

        trustToastPanel.SetActive(true);
        CancelInvoke(nameof(HideTrustToast));
        Invoke(nameof(HideTrustToast), trustToastDuration);
    }

    private void HideTrustToast()
    {
        if (trustToastPanel != null)
            trustToastPanel.SetActive(false);
    }

    private static string GetSectionLabel(StorySection section)
    {
        switch (section)
        {
            case StorySection.Morning:
                return "PAGI · Investigasi Awal";
            case StorySection.Midday:
                return "SIANG · Verifikasi Arsip";
            case StorySection.Afternoon:
                return "SORE · Konfrontasi";
            case StorySection.Night:
                return "MALAM · Keputusan Akhir";
            default:
                return "SELESAI";
        }
    }

    private static string GetObjectiveLabel(StorySection section)
    {
        switch (section)
        {
            case StorySection.Morning:
                return "Bandingkan Laporan A dengan Surat Referensi Logistik";
            case StorySection.Midday:
                return "Temukan 3 ketidaksesuaian pada berkas arsip pendukung";
            case StorySection.Afternoon:
                return "Hadapi konfrontasi bersama Gubernur Jenderal Daendels";
            case StorySection.Night:
                return "Seret laporan paling valid kepada Daendels";
            default:
                return string.Empty;
        }
    }
}
