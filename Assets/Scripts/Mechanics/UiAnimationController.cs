using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Plays smooth animated section transition overlays (fade in -> section title -> fade out)
/// whenever StoryProgressionController advances across Morning, Midday, Afternoon, and Night.
/// </summary>
[DisallowMultipleComponent]
public class UiAnimationController : MonoBehaviour
{
    [Header("Core Reference")]
    [SerializeField] private StoryProgressionController storyProgression;

    [Header("Section Transition Overlay")]
    [SerializeField] private CanvasGroup transitionCanvasGroup;
    [SerializeField] private TMP_Text transitionTitleText;
    [SerializeField] private TMP_Text transitionSubtitleText;

    [Header("Animation Timings")]
    [Min(0.05f)] [SerializeField] private float fadeInDuration = 0.35f;
    [Min(0.1f)] [SerializeField] private float holdDuration = 0.95f;
    [Min(0.05f)] [SerializeField] private float fadeOutDuration = 0.45f;

    private Coroutine activeTransitionCoroutine;

    private void Awake()
    {
        HideOverlayImmediate();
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

        if (activeTransitionCoroutine != null)
        {
            StopCoroutine(activeTransitionCoroutine);
            activeTransitionCoroutine = null;
        }

        HideOverlayImmediate();
    }

    private void Start()
    {
        if (storyProgression != null && storyProgression.CurrentSection == StorySection.Morning)
            PlaySectionTransition(StorySection.Morning);
    }

    private void HandleSectionChanged(StorySection previousSection, StorySection newSection)
    {
        if (newSection == StorySection.Completed)
        {
            HideOverlayImmediate();
            return;
        }

        if (newSection == StorySection.Morning)
            return;

        PlaySectionTransition(newSection);
    }

    private void HandleProgressReset()
    {
        PlaySectionTransition(StorySection.Morning);
    }

    public void PlaySectionTransition(StorySection section)
    {
        if (transitionCanvasGroup == null)
            return;

        if (activeTransitionCoroutine != null)
            StopCoroutine(activeTransitionCoroutine);

        activeTransitionCoroutine = StartCoroutine(AnimateSectionBanner(section));
    }

    private IEnumerator AnimateSectionBanner(StorySection section)
    {
        if (transitionTitleText != null)
            transitionTitleText.text = GetSectionTitle(section);

        if (transitionSubtitleText != null)
            transitionSubtitleText.text = GetSectionSubtitle(section);

        transitionCanvasGroup.gameObject.SetActive(true);
        transitionCanvasGroup.blocksRaycasts = false;
        transitionCanvasGroup.interactable = false;

        yield return FadeAlpha(0f, 1f, fadeInDuration);
        yield return new WaitForSeconds(holdDuration);
        yield return FadeAlpha(1f, 0f, fadeOutDuration);

        HideOverlayImmediate();
        activeTransitionCoroutine = null;
    }

    private IEnumerator FadeAlpha(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
            float smooth = t * t * (3f - 2f * t);
            transitionCanvasGroup.alpha = Mathf.Lerp(from, to, smooth);
            yield return null;
        }

        transitionCanvasGroup.alpha = to;
    }

    private void HideOverlayImmediate()
    {
        if (transitionCanvasGroup == null)
            return;

        transitionCanvasGroup.alpha = 0f;
        transitionCanvasGroup.blocksRaycasts = false;
        transitionCanvasGroup.interactable = false;
        transitionCanvasGroup.gameObject.SetActive(false);
    }

    private static string GetSectionTitle(StorySection section)
    {
        switch (section)
        {
            case StorySection.Morning:
                return "PAGI — BATAVIA, 1808";
            case StorySection.Midday:
                return "SIANG — ARSIP SEMARANG";
            case StorySection.Afternoon:
                return "SORE — KONFRONTASI";
            case StorySection.Night:
                return "MALAM — KEPUTUSAN AKHIR";
            default:
                return string.Empty;
        }
    }

    private static string GetSectionSubtitle(StorySection section)
    {
        switch (section)
        {
            case StorySection.Morning:
                return "Investigasi Awal";
            case StorySection.Midday:
                return "Verifikasi Bukti Pendukung";
            case StorySection.Afternoon:
                return "Tekanan Politik & Kebenaran";
            case StorySection.Night:
                return "Laporan Terakhir untuk Daendels";
            default:
                return string.Empty;
        }
    }
}
