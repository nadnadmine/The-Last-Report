
using UnityEngine;
using System;

public enum StorySection
{
    Morning,
    Midday,
    Afternoon,
    Night,
    Completed
}

public class ProgressionManager : MonoBehaviour
{
    [Header("Story Progress")]
    public StorySection currentSection = StorySection.Morning;

    public event Action<StorySection> OnSectionChanged;

    public StorySection GetCurrentSection()
    {
        return currentSection;
    }

    public void CompleteCurrentSection()
    {
        if (currentSection == StorySection.Completed)
        {
            Debug.Log("Semua bagian cerita sudah selesai.");
            return;
        }

        switch (currentSection)
        {
            case StorySection.Morning:
                currentSection = StorySection.Midday;
                break;

            case StorySection.Midday:
                currentSection = StorySection.Afternoon;
                break;

            case StorySection.Afternoon:
                currentSection = StorySection.Night;
                break;

            case StorySection.Night:
                currentSection = StorySection.Completed;
                break;
        }

        Debug.Log("Bagian cerita sekarang: " + currentSection);

        OnSectionChanged?.Invoke(currentSection);
    }
}
