using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ARCompassDebug : MonoBehaviour
{
    public TextMeshProUGUI debugText;

    void Start()
    {
        InputSystem.EnableDevice(AttitudeSensor.current);
        InputSystem.EnableDevice(MagneticFieldSensor.current);
        InputSystem.EnableDevice(UnityEngine.InputSystem.Gyroscope.current);   // ← fixed here
    }

    void Update()
    {
        if (AttitudeSensor.current == null)
        {
            debugText.text = "Attitude sensor not available";
            return;
        }

        Quaternion attitude = AttitudeSensor.current.attitude.ReadValue();
        float heading = CalculateHeading(attitude);

        float fieldStrength = MagneticFieldSensor.current?.magneticField.ReadValue().magnitude ?? 0f;

        debugText.text =
            "Heading: " + heading.ToString("F1") + "°\n" +
            "Accuracy proxy: " + fieldStrength.ToString("F1") + " µT\n" +
            "(ideal 25-65 µT)\n" +
            "Gyro: " + UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue();   // ← fixed here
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