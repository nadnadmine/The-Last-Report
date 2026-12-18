using UnityEngine;

/// <summary>
/// Manages section-based gameplay BGM (Morning, Midday, Afternoon, Night)
/// and interaction SFX (document open/close, Trust increase, Final Verdict stamp, UI clicks).
/// Stops gameplay BGM automatically when StorySection.Completed begins so ending music plays cleanly.
/// </summary>
[DisallowMultipleComponent]
public class GameplayAudioController : MonoBehaviour
{
    [Header("Core References")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private DocumentController documentController;
    [SerializeField] private FinalVerdictController finalVerdictController;
    [SerializeField] private TrustManager trustManager;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Section BGM Clips")]
    [SerializeField] private AudioClip morningBgm;
    [SerializeField] private AudioClip middayBgm;
    [SerializeField] private AudioClip afternoonBgm;
    [SerializeField] private AudioClip nightBgm;

    [Header("Interaction SFX Clips")]
    [SerializeField] private AudioClip documentPageSfx;
    [SerializeField] private AudioClip verdictStampSfx;
    [SerializeField] private AudioClip trustUpSfx;
    [SerializeField] private AudioClip uiClickSfx;

    private void OnEnable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnProgressReset -= HandleProgressReset;
            storyProgression.OnSectionChanged += HandleSectionChanged;
            storyProgression.OnProgressReset += HandleProgressReset;
        }

        if (documentController != null)
        {
            documentController.OnDocumentOpened -= HandleDocumentOpened;
            documentController.OnDocumentClosed -= HandleDocumentClosed;
            documentController.OnDocumentOpened += HandleDocumentOpened;
            documentController.OnDocumentClosed += HandleDocumentClosed;
        }

        if (finalVerdictController != null)
        {
            finalVerdictController.OnVerdictAccepted -= HandleVerdictAccepted;
            finalVerdictController.OnVerdictAccepted += HandleVerdictAccepted;
        }

        if (trustManager != null)
        {
            trustManager.OnTrustChanged -= HandleTrustChanged;
            trustManager.OnTrustChanged += HandleTrustChanged;
        }
    }

    private void OnDisable()
    {
        if (storyProgression != null)
        {
            storyProgression.OnSectionChanged -= HandleSectionChanged;
            storyProgression.OnProgressReset -= HandleProgressReset;
        }

        if (documentController != null)
        {
            documentController.OnDocumentOpened -= HandleDocumentOpened;
            documentController.OnDocumentClosed -= HandleDocumentClosed;
        }

        if (finalVerdictController != null)
        {
            finalVerdictController.OnVerdictAccepted -= HandleVerdictAccepted;
        }

        if (trustManager != null)
        {
            trustManager.OnTrustChanged -= HandleTrustChanged;
        }
    }

    private void Start()
    {
        if (storyProgression != null)
            PlayBgmForSection(storyProgression.CurrentSection);
    }

    public void PlayUiClick()
    {
        PlaySfx(uiClickSfx);
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        PlayBgmForSection(newSection);
    }

    private void HandleProgressReset()
    {
        PlayBgmForSection(StorySection.Morning);
    }

    private void HandleDocumentOpened(string documentId)
    {
        PlaySfx(documentPageSfx);
    }

    private void HandleDocumentClosed(string documentId)
    {
        PlaySfx(documentPageSfx);
    }

    private void HandleVerdictAccepted(FinalVerdict verdict)
    {
        PlaySfx(verdictStampSfx);
    }

    private void HandleTrustChanged(int previousValue, int newValue)
    {
        if (newValue > previousValue)
            PlaySfx(trustUpSfx);
    }

    private void PlayBgmForSection(StorySection section)
    {
        if (bgmSource == null)
            return;

        if (section == StorySection.Completed)
        {
            bgmSource.Stop();
            return;
        }

        AudioClip targetClip = null;
        switch (section)
        {
            case StorySection.Morning:
                targetClip = morningBgm;
                break;
            case StorySection.Midday:
                targetClip = middayBgm;
                break;
            case StorySection.Afternoon:
                targetClip = afternoonBgm;
                break;
            case StorySection.Night:
                targetClip = nightBgm;
                break;
        }

        if (targetClip == null)
            return;

        if (bgmSource.clip == targetClip && bgmSource.isPlaying)
            return;

        bgmSource.Stop();
        bgmSource.clip = targetClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }
}
