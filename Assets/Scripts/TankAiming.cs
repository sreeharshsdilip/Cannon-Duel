using UnityEngine;

public class TankAiming : MonoBehaviour
{
    [SerializeField] private float turnSpeed = 60f;
    [SerializeField] private float minAngle = -90f;
    [SerializeField] private float maxAngle = 30f;

    public void Aim()
    {
        float range = maxAngle - minAngle;
        float t = Mathf.PingPong(Time.time * (turnSpeed / range), 1f);
        float turn = Mathf.Lerp(minAngle, maxAngle, t);

        transform.localEulerAngles = new Vector3(0, 0, turn);
    }
}
