using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private GameManager.Player playerID;
    [SerializeField] private TankAiming tankAiming;
    [SerializeField] private TankPower tankPower;
    [SerializeField] private TankFiring tankFiring;

    private bool isCharging = false;

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentPlayer != playerID)
        {
            if (isCharging)
            {
                isCharging = false;
                tankPower.ResetPower();
            }
            return;
        }

        // Firing input
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            isCharging = true;
            tankPower.StartCharging();
        }

        if (isCharging && Input.GetKey(KeyCode.Mouse0))
        {
            tankPower.UpdateCharge();
        }

        if (isCharging && Input.GetKeyUp(KeyCode.Mouse0))
        {
            isCharging = false;
            float firePower = tankPower.GetCurrentPower();
            tankFiring.Fire(firePower);
            tankPower.ResetPower();
            GameManager.Instance.SwitchTurn();
        }

        // Aim only when not charging
        if (!isCharging)
        {
            tankAiming.Aim();
        }
    }
}
