using UnityEngine;

public class TrustManager : MonoBehaviour
{
    [Header("Trust Settings")]
    public int trustValue = 0;
    public int minTrust = 0;
    public int maxTrust = 100;

    public void AddTrust(int amount)
    {
        trustValue += amount;

        trustValue = Mathf.Clamp(
            trustValue,
            minTrust,
            maxTrust
        );

        Debug.Log("Trust Daendels: " + trustValue);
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
    }

    public int GetTrust()
    {
        return trustValue;
    }
}