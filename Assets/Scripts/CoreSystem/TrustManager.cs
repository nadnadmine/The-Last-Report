
using UnityEngine;

public class TrustManager : MonoBehaviour
{
    [Header("Trust Settings")]
    public int trustValue = 0;
    public int minTrust = 0;
    public int maxTrust = 100;

    void Start()
    {
        trustValue = Mathf.Clamp(
            trustValue,
            minTrust,
            maxTrust
        );

        Debug.Log("Hubungan Daendels: " + GetRelationshipStatus());
    }

    public void AddTrust(int amount)
    {
        trustValue += amount;

        trustValue = Mathf.Clamp(
            trustValue,
            minTrust,
            maxTrust
        );

        Debug.Log("Trust Daendels: " + trustValue);
        Debug.Log("Hubungan Daendels: " + GetRelationshipStatus());
    }

    public void RemoveTrust(int amount)
    {
        trustValue -= amount;

        trustValue = Mathf.Clamp(
            trustValue,
            minTrust,
            maxTrust
        );

        Debug.Log("Trust Daendels: " + trustValue);
        Debug.Log("Hubungan Daendels: " + GetRelationshipStatus());
    }

    public int GetTrust()
    {
        return trustValue;
    }

    public string GetRelationshipStatus()
    {
        if (trustValue <= 30)
        {
            return "Tidak Percaya";
        }
        else if (trustValue <= 70)
        {
            return "Netral";
        }
        else
        {
            return "Percaya";
        }
    }
}
