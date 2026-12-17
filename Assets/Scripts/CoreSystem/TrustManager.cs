using System;
using System.Collections.Generic;
using UnityEngine;

public class TrustManager : MonoBehaviour
{
    public static TrustManager Instance { get; private set; }

    [Header("Trust Settings")]
    public int trustValue = 0;
    public int minTrust = 0;
    public int maxTrust = 100;

    [Header("Relationship Thresholds")]
    public int neutralThreshold = 30;
    public int trustedThreshold = 70;

    // Mencatat ID pilihan/aksi agar tidak diproses berulang dalam satu playthrough
    private readonly HashSet<string> appliedActionIds = new HashSet<string>();

    // Mengirim (nilaiTrustTerbaru, selisihPerubahan) saat nilai Trust berubah
    public event Action<int, int> OnTrustChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        trustValue = Mathf.Clamp(trustValue, minTrust, maxTrust);
    }

    void Start()
    {
        Debug.Log("Hubungan Daendels: " + GetRelationshipStatus());
    }

    public void AddTrust(int amount)
    {
        ApplyTrustDelta(amount);
    }

    public void RemoveTrust(int amount)
    {
        ApplyTrustDelta(-Mathf.Abs(amount));
    }

    // Dipanggil dari DialogueManager / sistem lain agar satu ID aksi tidak menambah/mengurangi Trust berulang
    public bool TryApplyTrustOnce(string actionId, int delta)
    {
        if (!string.IsNullOrEmpty(actionId) && appliedActionIds.Contains(actionId))
        {
            return false;
        }

        if (!string.IsNullOrEmpty(actionId))
        {
            appliedActionIds.Add(actionId);
        }

        ApplyTrustDelta(delta);
        return true;
    }

    private void ApplyTrustDelta(int delta)
    {
        int previousTrust = trustValue;
        trustValue = Mathf.Clamp(trustValue + delta, minTrust, maxTrust);
        int actualDelta = trustValue - previousTrust;

        Debug.Log($"Trust Daendels: {trustValue} (Perubahan: {actualDelta:+0;-0;0})");
        Debug.Log("Hubungan Daendels: " + GetRelationshipStatus());

        if (actualDelta != 0)
        {
            OnTrustChanged?.Invoke(trustValue, actualDelta);
        }
    }

    public int GetTrust()
    {
        return trustValue;
    }

    public string GetRelationshipStatus()
    {
        if (trustValue <= neutralThreshold)
        {
            return "Tidak Percaya";
        }
        else if (trustValue <= trustedThreshold)
        {
            return "Netral";
        }
        else
        {
            return "Percaya";
        }
    }

    public void ResetTrustData(int startingValue = 0)
    {
        appliedActionIds.Clear();
        trustValue = Mathf.Clamp(startingValue, minTrust, maxTrust);
        OnTrustChanged?.Invoke(trustValue, 0);
    }
}