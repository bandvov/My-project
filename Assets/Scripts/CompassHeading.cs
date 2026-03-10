// StableARCompass.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class StableARCompass : MonoBehaviour
{
    public float smoothFactor = 5f;
    float filteredHeading;

    void Start()
    {
        if (AttitudeSensor.current != null)
            InputSystem.EnableDevice(AttitudeSensor.current);
    }

    void Update()
    {
        if (AttitudeSensor.current == null) return;

        Quaternion attitude = AttitudeSensor.current.attitude.ReadValue();
        float heading = CalculateHeading(attitude);

        filteredHeading = Mathf.LerpAngle(filteredHeading, heading, Time.deltaTime * smoothFactor);

        transform.rotation = Quaternion.Euler(0, -filteredHeading, 0);
    }

    private float CalculateHeading(Quaternion q)
    {
        float siny_cosp = 2 * (q.w * q.z + q.x * q.y);
        float cosy_cosp = 1 - 2 * (q.y * q.y + q.z * q.z);
        float yaw = Mathf.Atan2(siny_cosp, cosy_cosp) * Mathf.Rad2Deg;
        if (yaw < 0) yaw += 360f;
        return yaw;
    }
}