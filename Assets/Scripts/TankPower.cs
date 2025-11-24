using UnityEngine;
using TMPro;

public class TankPower : MonoBehaviour
{
    [SerializeField] private float minMissileSpeed = 10f;
    [SerializeField] private float maxMissileSpeed = 40f;
    [SerializeField] private float chargeRate = 1.5f;
    [SerializeField] private TextMeshProUGUI powerText;

    private float currentMissileSpeed;
    private float chargeStartTime;

    private void Awake()
    {
        ResetPower();
        if (powerText != null)
        {
            powerText.gameObject.SetActive(false);
        }
    }

    public void StartCharging()
    {
        chargeStartTime = Time.time;
        if (powerText != null)
        {
            powerText.gameObject.SetActive(true);
        }
    }

    public void UpdateCharge()
    {
        float chargeDuration = Time.time - chargeStartTime;
        float t = Mathf.PingPong(chargeDuration * chargeRate, 1f);
        currentMissileSpeed = Mathf.Lerp(minMissileSpeed, maxMissileSpeed, t);

        if (powerText != null)
        {
            powerText.text = $"{currentMissileSpeed:F1}";
        }
    }

    public void ResetPower()
    {
        currentMissileSpeed = minMissileSpeed;
        if (powerText != null && powerText.gameObject.activeSelf)
        {
            powerText.gameObject.SetActive(false);
        }
    }

    public float GetCurrentPower()
    {
        return currentMissileSpeed;
    }
}
