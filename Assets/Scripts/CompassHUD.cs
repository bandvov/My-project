// CompassHUD.cs - HUD overlay compass driven by device heading
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RectTransform))]
public class CompassHUD : MonoBehaviour
{
    [Header("Compass Display")]
    [Tooltip("UI Image to rotate (compass rose). North points up when heading=0.")]
    public Image compassImage;
    
    [Tooltip("Optional: TextMeshPro for heading readout (e.g. \"N 45°\")")]
    public TMPro.TextMeshProUGUI headingText;
    
    [Header("Settings")]
    [Tooltip("Smoothing factor for heading (higher = snappier)")]
    [Range(1f, 20f)]
    public float smoothFactor = 8f;
    
    float filteredHeading;

    void Start()
    {
        if (AttitudeSensor.current != null)
            InputSystem.EnableDevice(AttitudeSensor.current);
            
        if (compassImage != null && compassImage.material != null && compassImage.material.shader.name.Contains("Compass"))
        {
            // Use material instance so we don't modify the shared asset
            compassImage.material = new Material(compassImage.material);
        }
    }

    void Update()
    {
        if (AttitudeSensor.current == null) return;

        Quaternion attitude = AttitudeSensor.current.attitude.ReadValue();
        float heading = CalculateHeading(attitude);

        filteredHeading = Mathf.LerpAngle(filteredHeading, heading, Time.deltaTime * smoothFactor);

        // Rotate compass: when facing North (0°), rose shows N up. Device heading increases CW, so we negate.
        if (compassImage != null)
        {
            RectTransform rt = compassImage.rectTransform;
            rt.localRotation = Quaternion.Euler(0, 0, filteredHeading);
        }

        if (headingText != null)
        {
            headingText.text = FormatHeading(filteredHeading);
        }
    }

    private float CalculateHeading(Quaternion q)
    {
        float siny_cosp = 2 * (q.w * q.z + q.x * q.y);
        float cosy_cosp = 1 - 2 * (q.y * q.y + q.z * q.z);
        float yaw = Mathf.Atan2(siny_cosp, cosy_cosp) * Mathf.Rad2Deg;
        if (yaw < 0) yaw += 360f;
        return yaw;
    }

    private string FormatHeading(float h)
    {
        if (h >= 337.5f || h < 22.5f) return "N " + Mathf.RoundToInt(h) + "°";
        if (h >= 22.5f && h < 67.5f) return "NE " + Mathf.RoundToInt(h) + "°";
        if (h >= 67.5f && h < 112.5f) return "E " + Mathf.RoundToInt(h) + "°";
        if (h >= 112.5f && h < 157.5f) return "SE " + Mathf.RoundToInt(h) + "°";
        if (h >= 157.5f && h < 202.5f) return "S " + Mathf.RoundToInt(h) + "°";
        if (h >= 202.5f && h < 247.5f) return "SW " + Mathf.RoundToInt(h) + "°";
        if (h >= 247.5f && h < 292.5f) return "W " + Mathf.RoundToInt(h) + "°";
        return "NW " + Mathf.RoundToInt(h) + "°";
    }
}
