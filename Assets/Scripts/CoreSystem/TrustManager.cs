using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores and updates Daendels' Trust value for the current playthrough.
/// Keeps the original public API (AddTrust, RemoveTrust, GetTrust)
/// so existing DialogueManager references continue to work.
/// </summary>
public class TrustManager : MonoBehaviour
{
    public static TrustManager Instance { get; private set; }
    [Header("Trust Settings")]
    [Tooltip("Current Trust value. This is serialized so it can be inspected in Unity.")]
    public int trustValue = 0;

    [Tooltip("Lowest allowed Trust value.")]
    public int minTrust = 0;

    [Tooltip("Highest allowed Trust value. Keep this configurable until the final narrative rules are confirmed.")]
    public int maxTrust = 100;

    /// <summary>
    /// Raised only when Trust actually changes.
    /// Arguments: previous value, new value.
    /// UI systems can subscribe to this event to show Trust notifications.
    /// </summary>
    public event Action<int, int> OnTrustChanged;

    private readonly HashSet<string> appliedActionIds =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public int CurrentTrust => trustValue;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("TrustManager: Terdapat lebih dari satu instance.", this);
            return;
        }

        Instance = this;
        ValidateSettings();
        trustValue = ClampToRange(trustValue);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnValidate()
    {
        ValidateSettings();
        trustValue = ClampToRange(trustValue);
    }

    /// <summary>
    /// Adds a signed Trust amount. Positive values increase Trust;
    /// negative values decrease it.
    /// </summary>
    public void AddTrust(int amount)
    {
        ApplyChange(amount);
    }

    /// <summary>
    /// Removes a non-negative Trust amount.
    /// Negative removal amounts are rejected to avoid accidental increases.
    /// </summary>
    public void RemoveTrust(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning(
                "TrustManager.RemoveTrust expects a non-negative amount. " +
                "Use AddTrust with a negative value to decrease Trust."
            );
            return;
        }

        ApplyChange(-(long)amount);
    }

    /// <summary>
    /// Sets Trust to an absolute value, respecting the configured limits.
    /// </summary>
    public void SetTrust(int value)
    {
        int previousValue = trustValue;
        int newValue = ClampToRange(value);

        if (newValue == previousValue)
            return;

        trustValue = newValue;
        NotifyTrustChanged(previousValue, newValue);
    }

    /// <summary>
    /// Resets Trust to the configured minimum for a new playthrough.
    /// </summary>
    public void ResetTrust()
    {
        appliedActionIds.Clear();
        SetTrust(minTrust);
    }

    /// <summary>
    /// Applies a Trust change only once for each unique action ID.
    /// </summary>
    public bool TryApplyTrustOnce(string actionId, int amount)
    {
        if (string.IsNullOrWhiteSpace(actionId))
        {
            Debug.LogWarning("TrustManager: Action ID tidak boleh kosong.");
            return false;
        }

        string normalizedId = actionId.Trim();

        if (!appliedActionIds.Add(normalizedId))
        {
            Debug.Log("TrustManager: Action sudah pernah diterapkan: " + normalizedId);
            return false;
        }

        AddTrust(amount);
        return true;
    }

    /// <summary>
    /// Returns the current Trust value.
    /// Preserved for compatibility with the original Gina implementation.
    /// </summary>
    public int GetTrust()
    {
        return trustValue;
    }

    private void ApplyChange(long amount)
    {
        int previousValue = trustValue;
        long requestedValue = (long)trustValue + amount;
        int newValue = ClampToRange(requestedValue);

        if (newValue == previousValue)
        {
            Debug.Log("Trust Daendels remains at boundary: " + trustValue);
            return;
        }

        trustValue = newValue;
        NotifyTrustChanged(previousValue, newValue);
    }

    private void NotifyTrustChanged(int previousValue, int newValue)
    {
        Debug.Log("Trust Daendels: " + newValue);
        OnTrustChanged?.Invoke(previousValue, newValue);
    }

    private int ClampToRange(long value)
    {
        if (value < minTrust)
            return minTrust;

        if (value > maxTrust)
            return maxTrust;

        return (int)value;
    }

    private void ValidateSettings()
    {
        if (maxTrust < minTrust)
        {
            Debug.LogWarning(
                "TrustManager: maxTrust was lower than minTrust. " +
                "maxTrust has been adjusted to minTrust."
            );

            maxTrust = minTrust;
        }
    }
}
