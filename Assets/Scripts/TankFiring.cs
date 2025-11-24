using UnityEngine;

public class TankFiring : MonoBehaviour
{
    [Header("Firing Settings")]
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform missileSpawnPoint;

    public void Fire(float launchPower)
    {
        if (missilePrefab == null || missileSpawnPoint == null)
        {
            Debug.LogError("Missile Prefab or Spawn Point not assigned in the Inspector!");
            return;
        }

        GameObject missileInstance = Instantiate(missilePrefab, missileSpawnPoint.position, missileSpawnPoint.rotation);

        if (missileInstance.TryGetComponent<Rigidbody2D>(out var rb2d))
        {
            rb2d.linearVelocity = missileSpawnPoint.up * launchPower;
        }
        else
        {
            Debug.LogError("Missile Rigidbody2D component!");
            return;
        }
    }
}
